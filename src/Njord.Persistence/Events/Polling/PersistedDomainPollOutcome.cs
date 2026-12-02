namespace Njord.Persistence.Events.Polling;

/// <summary>Outcome of one domain poll as stored by <see cref="DomainPolled"/>. Stored numbers never change or get reused.</summary>
public enum PersistedDomainPollOutcome
{
    Unknown = 0,
    Changed = 1,
    Unchanged = 2,
    Failed = 3,
    NoData = 4,
}
