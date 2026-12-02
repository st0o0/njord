using Akka.Actor;
using Akka.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Njord.Core;
using Njord.Messages.Polling;
using Njord.Tests.Shared;

namespace Njord.Polling.Tests;

public sealed class PollWorkerMissingManagerTests : Akka.Hosting.TestKit.TestKit
{
    private static readonly PollTarget _target = new(new Location("lucerne", 47.05, 8.31));

    private readonly FakeTimeProvider _time = new(TestTimeConstants.PipelineEpoch);

    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider)
    {
        builder.AddTestPersistence();
        builder.WithActors((_, registry) => registry.Register<IForecastGateway>(CreateTestProbe("gateway").Ref));
    }

    [Fact(Timeout = 30_000)]
    public async Task A_missing_poll_manager_is_logged_when_a_report_is_dropped()
    {
        var ct = TestContext.Current.CancellationToken;
        var requirements = Options.Create(TestRequirements.For(DomainKind.Forecast));
        var worker = Sys.ActorOf(Props.Create(() => new PollWorker("lucerne", _time, requirements)), "worker");
        var intervals = new Dictionary<DomainKind, TimeSpan> { [DomainKind.Forecast] = TimeSpan.FromMinutes(60) };

        await EventFilter.Warning(contains: "Poll manager is not registered").ExpectAsync(1, TimeSpan.FromSeconds(10), () =>
        {
            worker.Tell(new StartPolling(_target, intervals));
            return Task.CompletedTask;
        }, ct);
    }
}
