using Akka.Actor;
using Akka.Cluster.Hosting;
using Akka.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Njord.Budget.Health;
using Njord.Core;
using Njord.Core.Actors;
using Terp.Akka;
using Terp.Akka.Hosting;
using Terp.Hosting;

namespace Njord.Budget.Configuration;

public sealed class BudgetSetup : ISetup<IServiceCollection>
{
    public void Setup(IServiceCollection services, SetupContext context)
    {
        services.AddActorRegistration<BudgetActorRegistration>();
        services.AddHealthChecks().AddCheck<BudgetHealthCheck>("budget", failureStatus: HealthStatus.Unhealthy);
    }
}

internal sealed class BudgetActorRegistration : IActorRegistration
{
    public void Configure(AkkaConfigurationBuilder builder, IServiceProvider provider)
    {
        builder.WithSingleton<IBudgetTracker>("budget-tracker-supervisor",
            (_, _, resolver) => Supervise(resolver.Props<BudgetTracker>(), SupervisorDefaults.MinBackoff, SupervisorDefaults.MaxBackoff));
    }

    // A persistence failure stops the tracker instead of throwing, so the supervisor has to react to the stop;
    // a failure supervisor would stop together with its child. The tracker never stops itself on purpose
    // (singleton hand-over stops the supervisor and with it the child), hence no final stop message.
    internal static Props Supervise(Props tracker, TimeSpan minBackoff, TimeSpan maxBackoff) =>
        tracker.BackoffOnStop("budget-tracker", minBackoff, maxBackoff, SupervisorDefaults.RandomFactor,
            config => config.WithMaxNrOfRetries(-1));
}
