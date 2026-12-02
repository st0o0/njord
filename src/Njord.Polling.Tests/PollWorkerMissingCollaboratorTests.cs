using Akka.Actor;
using Akka.Hosting;
using Akka.TestKit;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Njord.Core;
using Njord.Messages.Polling;
using Njord.Tests.Shared;

namespace Njord.Polling.Tests;

public sealed class PollWorkerMissingCollaboratorTests : Akka.Hosting.TestKit.TestKit
{
    private static readonly Location _lucerne = new("lucerne", 47.05, 8.31);
    private static readonly PollTarget _target = new(_lucerne);

    private static readonly Dictionary<DomainKind, TimeSpan> _intervals = new()
    {
        [DomainKind.Forecast] = TimeSpan.FromMinutes(60),
    };

    private readonly FakeTimeProvider _time = new(TestTimeConstants.PipelineEpoch);
    private TestProbe _manager = null!;

    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider)
    {
        builder.AddTestPersistence();
        builder.WithActors((_, registry) =>
        {
            _manager = CreateTestProbe("manager");
            registry.Register<IPollManager>(_manager.Ref);
        });
    }

    private IActorRef CreateWorker()
    {
        var requirements = Options.Create(TestRequirements.For(DomainKind.Forecast));
        return Sys.ActorOf(Props.Create(() => new PollWorker("lucerne", _time, requirements)), $"worker-{Guid.NewGuid():N}");
    }

    [Fact(Timeout = 30_000)]
    public async Task A_missing_gateway_is_logged_and_the_poll_is_reported_as_failed()
    {
        var ct = TestContext.Current.CancellationToken;
        var worker = CreateWorker();

        await EventFilter.Warning(contains: "Gateway is not registered").ExpectAsync(1, TimeSpan.FromSeconds(10), () =>
        {
            worker.Tell(new StartPolling(_target, _intervals));
            return Task.CompletedTask;
        }, ct);

        var planned = await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        var failed = await _manager.ExpectMsgAsync<PollWorkerReport>(TimeSpan.FromSeconds(5), cancellationToken: ct);
        Assert.Equal((PollWorkerOutcome.Planned, PollWorkerOutcome.Failed), (planned.Outcome, failed.Outcome));
    }
}
