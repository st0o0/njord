using Akka.Actor;
using Akka.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Njord.Budget.Configuration;
using Njord.Core.Configuration;
using Njord.Messages.Budget;
using Njord.Tests.Shared;

namespace Njord.Budget.Tests;

// A persistent actor stops itself after a journal failure. The supervisor must survive that stop and start
// the tracker again, which a failure-only backoff supervisor would not do.
public sealed class BudgetTrackerSupervisionTests : Akka.Hosting.TestKit.TestKit
{
    private static readonly TimeSpan _backoff = TimeSpan.FromMilliseconds(50);

    private readonly FakeTimeProvider _time = new(TestTimeConstants.BudgetEpoch);
    private readonly IOptions<PollingOptions> _polling = Options.Create(AppSettingsDefaults.Options<PollingOptions>());

    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider) =>
        builder.AddTestPersistence();

    protected override void ConfigureServices(HostBuilderContext context, IServiceCollection services) =>
        services.AddSingleton<TimeProvider>(_time);

    [Fact(Timeout = 30_000)]
    public async Task A_stopped_tracker_is_started_again_and_recovers_its_usage()
    {
        var ct = TestContext.Current.CancellationToken;
        var supervisor = Sys.ActorOf(
            BudgetActorRegistration.Supervise(Props.Create(() => new BudgetTracker(_time, _polling)), _backoff, _backoff),
            $"budget-tracker-supervisor-{Guid.NewGuid():N}");
        supervisor.Tell(new RecordApiCall(4));
        var before = await supervisor.Ask<BudgetStatusResult>(new QueryBudgetStatus(), TimeSpan.FromSeconds(5), ct);
        Assert.Equal((4, 4), (before.MonthlyUsed, before.DailyUsed));
        var child = await Sys.ActorSelection(supervisor.Path / "budget-tracker").ResolveOne(TimeSpan.FromSeconds(5), ct);

        Watch(child);
        child.Tell(PoisonPill.Instance);
        await ExpectTerminatedAsync(child, cancellationToken: ct);

        await AwaitAssertAsync(async () =>
        {
            var after = await supervisor.Ask<BudgetStatusResult>(new QueryBudgetStatus(), TimeSpan.FromSeconds(5), ct);
            Assert.Equal((4, 4), (after.MonthlyUsed, after.DailyUsed));
        }, TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(100), cancellationToken: ct);
    }
}
