namespace Njord.Persistence.Events.Polling;

/// <summary>Poll phase as stored by <see cref="PersistedDomainState"/>. Stored numbers never change or get reused.</summary>
public enum PersistedPollPhase
{
    Unknown = 0,
    Active = 1,
    Suspended = 2,
}
