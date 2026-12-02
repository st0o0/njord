using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using Akka.Actor;
using Akka.Cluster.Sharding;
using Akka.Event;
using Akka.Hosting;
using Akka.Persistence;
using Akka.TestKit;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Njord.Core;
using Njord.Core.Configuration;
using Njord.Messages.Fetch;
using Njord.Messages.Polling;
using Njord.Persistence.Events.Polling;
using Njord.Tests.Shared;

namespace Njord.Polling.Tests;

public sealed class PollWorkerPersistenceTests : Akka.Hosting.TestKit.TestKit
{
    private const string TargetId = "lucerne";
    private const string PersistenceId = "poll-worker-" + TargetId;
    private const int SnapshotInterval = 50;
    private static readonly TimeSpan _forecastInterval = TimeSpan.FromMinutes(60);
    private static readonly Location _lucerne = new("lucerne", 47.05, 8.31);
    private static readonly PollTarget _target = new(_lucerne);
    private static readonly IReadOnlyList<DomainKind> _enabledDomains = [DomainKind.Forecast, DomainKind.AirQuality];

    private static readonly Dictionary<DomainKind, TimeSpan> _intervals = new()
    {
        [DomainKind.Forecast] = _forecastInterval,
        [DomainKind.AirQuality] = _forecastInterval,
    };

    private readonly FakeTimeProvider _time = new(TestTimeConstants.PipelineEpoch);
    private TestProbe _gateway = null!;
    private TestProbe _manager = null!;

    public static TheoryData<object> PersistenceProtocolMessages =>
    [
        new SaveSnapshotFailure(new SnapshotMetadata(PersistenceId, 1, TestTimeConstants.PipelineEpoch.UtcDateTime), new InvalidOperationException("save")),
        new DeleteMessagesFailure(new InvalidOperationException("delete"), 1),
        new DeleteSnapshotsFailure(new SnapshotSelectionCriteria(1), new InvalidOperationException("delete")),
        new DeleteMessagesSuccess(1),
        new DeleteSnapshotsSuccess(new SnapshotSelectionCriteria(1)),
    ];

    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider)
    {
        builder.AddTestPersistence();
        builder.WithActors((_, registry) =>
        {
            _gateway = CreateTestProbe("gateway");
            _manager = CreateTestProbe("manager");
            registry.Register<IForecastGateway>(_gateway.Ref);
            registry.Register<IPollManager>(_manager.Ref);
        });
    }

    private IActorRef CreateWorker(IReadOnlyList<DomainKind>? domains = null) =>
        Sys.ActorOf(Props.Create(() => new PollWorker(
            TargetId, _time,
            Options.Create(TestRequirements.For(domains ?? _enabledDomains)))), $"worker-{Guid.NewGuid():N}");

    private IActorRef CreateShardedWorker() =>
        ChildActorOf(Props.Create(() => new PollWorker(
            TargetId, _time,
            Options.Create(TestRequirements.For(_enabledDomains)))), $"worker-{Guid.NewGuid():N}");

    private async Task ExpectReportAsync(PollWorkerOutcome outcome, CancellationToken ct)
    {
        var report = await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        Assert.Equal(outcome, report.Outcome);
    }

    private async Task<PollWorkerReport> ExpectPlannedAsync(CancellationToken ct) =>
        await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);

    private async Task AnswerAllAsync(FetchDomainResponse reply, CancellationToken ct)
    {
        foreach (var _ in _enabledDomains)
        {
            var request = await _gateway.ExpectMsgAsync<FetchDomain>(TimeSpan.FromSeconds(5), cancellationToken: ct);
            _gateway.LastSender.Tell(ForDomain(reply, request.Domain));
        }

        for (var i = 0; i < _enabledDomains.Count; i++)
        {
            await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        }
    }

    private static FetchDomainResponse ForDomain(FetchDomainResponse reply, DomainKind domain) => reply switch
    {
        FetchDomainCompleted completed => completed with { Domain = domain },
        FetchDomainFailed failed => failed with { Domain = domain },
        FetchDomainRejected rejected => rejected with { Domain = domain },
        _ => reply,
    };

    private static FetchDomainCompleted Completed(int hash) => new(_lucerne, DomainKind.Forecast, hash);

    /// <summary>Starts a worker and drives it until the journal holds exactly <paramref name="events"/> events (odd count).</summary>
    private async Task<IActorRef> WorkerWithEventsAsync(int events, CancellationToken ct, bool sharded = false)
    {
        var worker = sharded ? CreateShardedWorker() : CreateWorker();
        worker.Tell(new StartPolling(_target, _intervals));
        await ExpectReportAsync(PollWorkerOutcome.Planned, ct);
        await AnswerAllAsync(Completed(1), ct);
        for (var written = 1 + _enabledDomains.Count; written < events; written += _enabledDomains.Count)
        {
            _time.Advance(TimeSpan.FromHours(1));
            worker.Tell(new TriggerLocationPoll(TargetId));
            await AnswerAllAsync(Completed(written), ct);
        }

        return worker;
    }

    private async Task<long?> LoadSnapshotAsync(long maxSequenceNr, CancellationToken ct)
    {
        var store = Akka.Persistence.Persistence.Instance.Apply(Sys).SnapshotStoreFor(null);
        var loaded = await store.Ask<LoadSnapshotResult>(
            new LoadSnapshot(PersistenceId, new SnapshotSelectionCriteria(maxSequenceNr), long.MaxValue),
            TimeSpan.FromSeconds(15), ct);
        return loaded.Snapshot?.Metadata.SequenceNr;
    }

    private async Task<List<(long SequenceNr, object Payload)>> JournalAsync(CancellationToken ct)
    {
        var journal = Akka.Persistence.Persistence.Instance.Apply(Sys).JournalFor(null);
        var probe = CreateTestProbe();
        journal.Tell(new ReplayMessages(0, long.MaxValue, long.MaxValue, PersistenceId, probe.Ref));
        var events = new List<(long, object)>();
        while (true)
        {
            var msg = await probe.ExpectMsgAsync<object>(TimeSpan.FromSeconds(5), cancellationToken: ct);
            if (msg is ReplayedMessage replayed)
            {
                events.Add((replayed.Persistent.SequenceNr, replayed.Persistent.Payload));
            }
            else
            {
                return events;
            }
        }
    }

    private async Task AwaitSnapshotAsync(long sequenceNr, CancellationToken ct) =>
        await AwaitAssertAsync(async () =>
            Assert.Equal((long?)sequenceNr, await LoadSnapshotAsync(long.MaxValue, ct)),
            TimeSpan.FromSeconds(10), cancellationToken: ct);

    // --- Snapshots ---

    [Fact(Timeout = 60_000)]
    public async Task A_snapshot_is_saved_exactly_when_the_fiftieth_event_is_written_and_trims_the_journal()
    {
        var ct = TestContext.Current.CancellationToken;
        var worker = await WorkerWithEventsAsync(SnapshotInterval - 1, ct);
        Assert.Null(await LoadSnapshotAsync(long.MaxValue, ct));

        _time.Advance(TimeSpan.FromHours(1));
        worker.Tell(new TriggerLocationPoll(TargetId));
        await AnswerAllAsync(Completed(5000), ct);

        await AwaitSnapshotAsync(SnapshotInterval, ct);
        await AwaitAssertAsync(async () =>
        {
            var journal = await JournalAsync(ct);
            Assert.Equal(new[] { SnapshotInterval + 1L }, journal.Select(e => e.SequenceNr).ToArray());
        }, TimeSpan.FromSeconds(10), cancellationToken: ct);
    }

    [Fact(Timeout = 60_000)]
    public async Task A_new_snapshot_deletes_the_previous_one()
    {
        var ct = TestContext.Current.CancellationToken;
        await WorkerWithEventsAsync(2 * SnapshotInterval + 1, ct);

        await AwaitSnapshotAsync(2 * SnapshotInterval, ct);
        await AwaitAssertAsync(async () =>
            Assert.Null(await LoadSnapshotAsync(2 * SnapshotInterval - 1, ct)),
            TimeSpan.FromSeconds(10), cancellationToken: ct);
    }

    [Fact(Timeout = 60_000)]
    public async Task A_restart_that_writes_the_fiftieth_event_saves_a_snapshot()
    {
        var ct = TestContext.Current.CancellationToken;
        var worker = await WorkerWithEventsAsync(SnapshotInterval - 1, ct);

        worker.Tell(new StartPolling(new PollTarget(new Location("lucerne", 47.10, 8.40)), _intervals));
        await ExpectReportAsync(PollWorkerOutcome.Planned, ct);

        await AwaitSnapshotAsync(SnapshotInterval, ct);
    }

    [Fact(Timeout = 60_000)]
    public async Task A_stop_that_writes_the_fiftieth_event_saves_a_snapshot()
    {
        var ct = TestContext.Current.CancellationToken;
        var worker = await WorkerWithEventsAsync(SnapshotInterval - 1, ct, sharded: true);

        worker.Tell(new StopPolling(TargetId));
        await ExpectMsgAsync<Passivate>(TimeSpan.FromSeconds(5), cancellationToken: ct);

        await AwaitSnapshotAsync(SnapshotInterval, ct);
    }

    [Theory(Timeout = 30_000)]
    [MemberData(nameof(PersistenceProtocolMessages))]
    public async Task Persistence_protocol_messages_are_handled(object message)
    {
        var ct = TestContext.Current.CancellationToken;
        Sys.EventStream.Subscribe(TestActor, typeof(UnhandledMessage));
        var worker = CreateWorker();
        worker.Tell(new StartPolling(_target, _intervals));
        await ExpectReportAsync(PollWorkerOutcome.Planned, ct);

        worker.Tell(message);

        await ExpectNoMsgAsync(TimeSpan.FromMilliseconds(300), ct);
    }

    // --- Start ---

    [Theory(Timeout = 30_000)]
    [InlineData(47.10, 8.31)]
    [InlineData(47.05, 8.40)]
    public async Task A_restart_with_one_changed_coordinate_retargets(double latitude, double longitude)
    {
        var ct = TestContext.Current.CancellationToken;
        var moved = new Location("lucerne", latitude, longitude);
        var worker = CreateWorker();
        worker.Tell(new StartPolling(_target, _intervals));
        await ExpectReportAsync(PollWorkerOutcome.Planned, ct);

        worker.Tell(new StartPolling(new PollTarget(moved), _intervals));

        await AwaitAssertAsync(async () =>
        {
            var journal = await JournalAsync(ct);
            Assert.Equal(
                [(47.05, 8.31), (latitude, longitude)],
                journal.Select(e => e.Payload).OfType<PollingStarted>().Select(e => (e.Latitude!.Value, e.Longitude!.Value)));
        }, TimeSpan.FromSeconds(5), cancellationToken: ct);
        var report = await ExpectPlannedAsync(ct);
        Assert.Equal((latitude, longitude), (report.Target.Location.Latitude, report.Target.Location.Longitude));
    }

    [Fact(Timeout = 30_000)]
    public async Task A_restart_with_the_same_coordinates_persists_nothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var worker = CreateWorker();
        worker.Tell(new StartPolling(_target, _intervals));
        await ExpectReportAsync(PollWorkerOutcome.Planned, ct);

        worker.Tell(new StartPolling(_target, _intervals));
        await ExpectReportAsync(PollWorkerOutcome.Planned, ct);

        var journal = await JournalAsync(ct);
        Assert.Equal(1, journal.Count(e => e.Payload is PollingStarted));
    }

    // --- Stop ---

    [Fact(Timeout = 30_000)]
    public async Task Stopping_a_worker_that_was_never_started_stops_it_without_persisting()
    {
        var ct = TestContext.Current.CancellationToken;
        var worker = CreateWorker();
        await WatchAsync(worker);

        worker.Tell(new StopPolling(TargetId));

        await ExpectTerminatedAsync(worker, cancellationToken: ct);
        Assert.Empty(await JournalAsync(ct));
    }

    [Fact(Timeout = 30_000)]
    public async Task A_reply_arriving_after_a_stop_is_ignored()
    {
        var ct = TestContext.Current.CancellationToken;
        var worker = CreateShardedWorker();
        worker.Tell(new StartPolling(_target, _intervals));
        await ExpectReportAsync(PollWorkerOutcome.Planned, ct);
        var inFlight = new List<(IActorRef Sender, DomainKind Domain)>();
        foreach (var _ in _enabledDomains)
        {
            var request = await _gateway.ExpectMsgAsync<FetchDomain>(TimeSpan.FromSeconds(5), cancellationToken: ct);
            inFlight.Add((_gateway.LastSender, request.Domain));
        }

        worker.Tell(new StopPolling(TargetId));
        await ExpectMsgAsync<Passivate>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        foreach (var (sender, domain) in inFlight)
        {
            sender.Tell(ForDomain(Completed(7), domain));
        }

        await _manager.ExpectNoMsgAsync(TimeSpan.FromMilliseconds(300), ct);
        Assert.Equal(0, (await JournalAsync(ct)).Count(e => e.Payload is DomainPolled));
    }

    // --- Replies ---

    [Fact(Timeout = 30_000)]
    public async Task A_reply_without_a_request_in_flight_is_ignored()
    {
        var ct = TestContext.Current.CancellationToken;
        var worker = CreateWorker();
        worker.Tell(new StartPolling(_target, _intervals));
        await ExpectReportAsync(PollWorkerOutcome.Planned, ct);
        await AnswerAllAsync(Completed(1), ct);

        worker.Tell(Completed(2));

        await _manager.ExpectNoMsgAsync(TimeSpan.FromMilliseconds(300), ct);
        Assert.Equal(1 + _enabledDomains.Count, (await JournalAsync(ct)).Count);
    }

    // --- Metrics ---

    [Theory(Timeout = 30_000)]
    [InlineData(true, "changed")]
    [InlineData(false, "failed")]
    public async Task A_domain_poll_is_counted_with_its_outcome(bool changed, string outcome)
    {
        var ct = TestContext.Current.CancellationToken;
        var measurements = new ConcurrentQueue<(long Value, string? Domain, string? Outcome)>();
        using var listener = new MeterListener
        {
            InstrumentPublished = (instrument, l) =>
            {
                if (instrument.Meter.Name == "Njord.Polling" && instrument.Name == "njord_polling_domain_polls_total")
                {
                    l.EnableMeasurementEvents(instrument);
                }
            },
        };
        listener.SetMeasurementEventCallback<long>((_, value, tags, _) =>
        {
            string? domain = null;
            string? tagged = null;
            foreach (var tag in tags)
            {
                switch (tag.Key)
                {
                    case "domain":
                        domain = tag.Value as string;
                        break;
                    case "outcome":
                        tagged = tag.Value as string;
                        break;
                }
            }

            measurements.Enqueue((value, domain, tagged));
        });
        listener.Start();
        var marine = new Location("lucerne", 47.05, 8.31);
        FetchDomainResponse reply = changed
            ? new FetchDomainCompleted(marine, DomainKind.Marine, 11)
            : new FetchDomainFailed(marine, DomainKind.Marine, PollFailureReason.Transport, "down");
        var worker = CreateWorker([DomainKind.Marine]);
        worker.Tell(new StartPolling(_target, new Dictionary<DomainKind, TimeSpan> { [DomainKind.Marine] = _forecastInterval }));
        await ExpectReportAsync(PollWorkerOutcome.Planned, ct);
        await _gateway.ExpectMsgAsync<FetchDomain>(TimeSpan.FromSeconds(5), cancellationToken: ct);

        _gateway.LastSender.Tell(reply);

        await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        Assert.Equal([(1L, "marine", outcome)], measurements.Where(m => m.Domain == "marine").ToArray());
    }
}
