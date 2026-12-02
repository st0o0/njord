namespace Njord.Persistence.Events.Polling;

public sealed record DomainPolled(PersistedDomainKind Domain, PersistedDomainPollOutcome Outcome, int? Hash, DateTimeOffset Utc, TimeSpan? Delay, int ConsecutiveFailures = 0);
