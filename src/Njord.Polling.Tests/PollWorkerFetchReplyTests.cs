using Akka.Actor;
using Akka.Configuration;
using Akka.Hosting;
using Akka.TestKit;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Njord.Core;
using Njord.Core.Configuration;
using Njord.Core.Domain;
using Njord.Messages.Polling;
using Njord.Tests.Shared;

namespace Njord.Polling.Tests;

public sealed class PollWorkerFetchReplyTests : Akka.Hosting.TestKit.TestKit
{
    private static readonly IOptions<DomainRequirements> _requirements =
        Options.Create(TestRequirements.For(DomainKind.Forecast, DomainKind.AirQuality));

    private static readonly PollTarget _target = new(new Location("lucerne", 47.05, 8.31));
    private readonly FakeTimeProvider _time = new(TestTimeConstants.PipelineEpoch);
    private TestProbe _manager = null!;

    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider)
    {
        builder.AddHocon(
            ConfigurationFactory.ParseString("akka.scheduler.implementation = \"Akka.TestKit.TestScheduler, Akka.TestKit\""),
            HoconAddMode.Prepend);
        builder.AddTestPersistence();
        builder.WithActors((_, registry) =>
        {
            _manager = CreateTestProbe("manager");
            registry.Register<IPollManager>(_manager.Ref);
        });
    }

    [Fact(Timeout = 30_000)]
    public async Task A_missing_gateway_ends_in_a_transient_backoff()
    {
        var ct = TestContext.Current.CancellationToken;
        var intervals = new Dictionary<DomainKind, TimeSpan>
        {
            [DomainKind.Forecast] = TimeSpan.FromHours(1),
            [DomainKind.AirQuality] = TimeSpan.FromHours(1),
        };
        Sys.ActorOf(
                Props.Create(() => new PollWorker(_target.Id, _time, _requirements)),
                $"worker-{Guid.NewGuid():N}")
            .Tell(new StartPolling(_target, intervals));

        var planned = await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        Assert.Equal(PollWorkerOutcome.Planned, planned.Outcome);

        PollWorkerReport? last = null;
        for (var i = 0; i < 2; i++)
        {
            last = await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
            Assert.Equal(PollWorkerOutcome.Failed, last.Outcome);
        }

        Assert.NotNull(last);
        Assert.Equal(_time.GetUtcNow() + TimeSpan.FromMinutes(1), last.State.NextPollUtc);
        await _manager.ExpectNoMsgAsync(TimeSpan.FromMilliseconds(500), ct);
    }

    [Fact(Timeout = 30_000)]
    public async Task A_missing_gateway_is_retried_when_the_backoff_has_elapsed()
    {
        var ct = TestContext.Current.CancellationToken;
        var intervals = new Dictionary<DomainKind, TimeSpan>
        {
            [DomainKind.Forecast] = TimeSpan.FromHours(1),
            [DomainKind.AirQuality] = TimeSpan.FromHours(1),
        };
        Sys.ActorOf(
                Props.Create(() => new PollWorker(_target.Id, _time, _requirements)),
                $"worker-{Guid.NewGuid():N}")
            .Tell(new StartPolling(_target, intervals));
        for (var i = 0; i < 3; i++)
        {
            await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        }

        var scheduler = (TestScheduler)Sys.Scheduler;
        scheduler.Advance(TimeSpan.FromSeconds(60) - TimeSpan.FromMilliseconds(1));
        await _manager.ExpectNoMsgAsync(TimeSpan.FromMilliseconds(300), ct);
        scheduler.Advance(TimeSpan.FromMilliseconds(1));

        PollWorkerReport? last = null;
        for (var i = 0; i < 2; i++)
        {
            last = await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
            Assert.Equal(PollWorkerOutcome.Failed, last.Outcome);
        }

        Assert.Equal(_time.GetUtcNow() + TimeSpan.FromMinutes(2), last!.State.NextPollUtc);
    }
}
