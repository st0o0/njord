namespace Njord.Persistence.Events.Polling;

public sealed record PollingStarted(
    string Location,
    PersistedDomainKind[] Domains,
    PersistedDomainInterval[] DomainIntervals,
    DateTimeOffset Utc,
    double? Latitude = null,
    double? Longitude = null);

public sealed record PersistedDomainInterval(PersistedDomainKind Domain, TimeSpan Interval);
