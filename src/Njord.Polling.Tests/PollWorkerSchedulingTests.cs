using Akka.Actor;
using Akka.Configuration;
using Akka.Hosting;
using Akka.TestKit;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Njord.Core;
using Njord.Messages.Fetch;
using Njord.Messages.Polling;
using Njord.Tests.Shared;

namespace Njord.Polling.Tests;

public sealed class PollWorkerSchedulingTests : Akka.Hosting.TestKit.TestKit
{
    private const string TargetId = "lucerne";
    private static readonly TimeSpan _forecastInterval = TimeSpan.FromMinutes(60);
    private static readonly TimeSpan _replyTimeout = TimeSpan.FromSeconds(90);
    private static readonly Location _lucerne = new("lucerne", 47.05, 8.31);
    private static readonly PollTarget _target = new(_lucerne);

    private static readonly Dictionary<DomainKind, TimeSpan> _intervals = new()
    {
        [DomainKind.Forecast] = _forecastInterval,
    };

    private static readonly IOptions<Njord.Core.Domain.DomainRequirements> _requirements =
        Options.Create(TestRequirements.For(DomainKind.Forecast));

    private readonly FakeTimeProvider _time = new(TestTimeConstants.PipelineEpoch);
    private TestProbe _gateway = null!;
    private TestProbe _manager = null!;

    private TestScheduler Scheduler => (TestScheduler)Sys.Scheduler;

    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider)
    {
        builder.AddHocon(
            ConfigurationFactory.ParseString("akka.scheduler.implementation = \"Akka.TestKit.TestScheduler, Akka.TestKit\""),
            HoconAddMode.Prepend);
        builder.AddTestPersistence();
        builder.WithActors((_, registry) =>
        {
            _gateway = CreateTestProbe("gateway");
            _manager = CreateTestProbe("manager");
            registry.Register<IForecastGateway>(_gateway.Ref);
            registry.Register<IPollManager>(_manager.Ref);
        });
    }

    private async Task<IActorRef> StartedWorkerAsync(CancellationToken ct)
    {
        var worker = Sys.ActorOf(Props.Create(() => new PollWorker(
            TargetId, _time, _requirements)), $"worker-{Guid.NewGuid():N}");
        worker.Tell(new StartPolling(_target, _intervals));
        var planned = await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        Assert.Equal(PollWorkerOutcome.Planned, planned.Outcome);
        return worker;
    }

    [Fact(Timeout = 30_000)]
    public async Task A_poll_that_is_due_now_is_requested_without_waiting_for_the_scheduler()
    {
        var ct = TestContext.Current.CancellationToken;
        await StartedWorkerAsync(ct);

        var request = await _gateway.ExpectMsgAsync<FetchDomain>(TimeSpan.FromSeconds(5), cancellationToken: ct);

        Assert.Equal(DomainKind.Forecast, request.Domain);
    }

    [Fact(Timeout = 30_000)]
    public async Task The_next_poll_is_requested_when_its_delay_has_elapsed()
    {
        var ct = TestContext.Current.CancellationToken;
        await StartedWorkerAsync(ct);
        await _gateway.ExpectMsgAsync<FetchDomain>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        _gateway.LastSender.Tell(new FetchDomainCompleted(_lucerne, DomainKind.Forecast, 1));
        var changed = await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        var delay = changed.State.NextPollUtc - _time.GetUtcNow();

        Scheduler.Advance(delay - TimeSpan.FromMilliseconds(1));
        await _gateway.ExpectNoMsgAsync(TimeSpan.FromMilliseconds(300), ct);
        Scheduler.Advance(TimeSpan.FromMilliseconds(1));

        var request = await _gateway.ExpectMsgAsync<FetchDomain>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        Assert.Equal(DomainKind.Forecast, request.Domain);
    }

    [Fact(Timeout = 30_000)]
    public async Task A_gateway_that_does_not_answer_fails_the_fetch_when_the_reply_timeout_elapses()
    {
        var ct = TestContext.Current.CancellationToken;
        await StartedWorkerAsync(ct);
        await _gateway.ExpectMsgAsync<FetchDomain>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        var gatewayReplyPath = _gateway.LastSender;

        Scheduler.Advance(_replyTimeout - TimeSpan.FromMilliseconds(1));
        await _manager.ExpectNoMsgAsync(TimeSpan.FromMilliseconds(300), ct);
        Scheduler.Advance(TimeSpan.FromMilliseconds(1));

        var failed = await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        Assert.Multiple(
            () => Assert.Equal(PollWorkerOutcome.Failed, failed.Outcome),
            () => Assert.Equal(_time.GetUtcNow() + TimeSpan.FromSeconds(60), failed.State.NextPollUtc));

        gatewayReplyPath.Tell(new FetchDomainCompleted(_lucerne, DomainKind.Forecast, 1));
        await _manager.ExpectNoMsgAsync(TimeSpan.FromMilliseconds(300), ct);
    }
}
