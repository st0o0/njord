using Njord.Core;
using Njord.Core.Polling;
using Njord.Persistence.Events.Polling;
using Njord.Tests.Shared;

namespace Njord.Polling.Tests;

internal static class PollStateFixture
{
    public static readonly DateTimeOffset T0 = TestTimeConstants.PipelineEpoch;
    public static readonly Location Lucerne = new("lucerne", 47.05, 8.31);

    private static readonly PersistedDomainKind[] _forecastOnly = [PersistedDomainKind.Forecast];

    private static readonly PersistedDomainKind[] _allDomains =
        [PersistedDomainKind.Forecast, PersistedDomainKind.AirQuality, PersistedDomainKind.Flood, PersistedDomainKind.Marine];

    public static PersistedDomainInterval[] IntervalsFor(params (DomainKind Domain, TimeSpan Interval)[] overrides) =>
        [.. overrides.Select(o => new PersistedDomainInterval(o.Domain.ToPersistence(), o.Interval))];

    public static PersistedDomainInterval[] DefaultIntervals(params DomainKind[] domains) =>
        [.. domains.Select(d => new PersistedDomainInterval(d.ToPersistence(), DomainDefaults.PollInterval(d)))];


    public static PollWorkerState Started(DateTimeOffset? at = null, TimeSpan? forecastInterval = null) =>
        PollWorkerState.Empty.Apply(new PollingStarted("lucerne", _forecastOnly,
            IntervalsFor((DomainKind.Forecast, forecastInterval ?? TimeSpan.FromMinutes(60))),
            at ?? T0));

    public static PollWorkerState StartedAll() =>
        PollWorkerState.Empty.Apply(new PollingStarted("lucerne", _allDomains,
            DefaultIntervals(DomainKind.Forecast, DomainKind.AirQuality, DomainKind.Flood, DomainKind.Marine),
            T0));

    public static DomainPolled Changed(DomainKind domain, int hash, DateTimeOffset at) =>
        new(domain.ToPersistence(), PersistedDomainPollOutcome.Changed, hash, at, null);

    public static DomainPolled Unchanged(DomainKind domain, DateTimeOffset at) =>
        new(domain.ToPersistence(), PersistedDomainPollOutcome.Unchanged, null, at, null);

    public static DomainPolled Failed(DomainKind domain, DateTimeOffset at, TimeSpan? delay = null) =>
        new(domain.ToPersistence(), PersistedDomainPollOutcome.Failed, null, at, delay ?? TimeSpan.FromMinutes(1));

    public static DomainPolled NoData(DomainKind domain, DateTimeOffset at) =>
        new(domain.ToPersistence(), PersistedDomainPollOutcome.NoData, null, at, PollWorkerState.SuspendedRecheckInterval);

    public static PollWorkerState WithChanges(DomainKind domain = DomainKind.Forecast) =>
        Started()
            .Apply(Changed(domain, 1, T0))
            .Apply(Changed(domain, 2, T0.AddHours(3)))
            .Apply(Changed(domain, 3, T0.AddHours(6)));
}
