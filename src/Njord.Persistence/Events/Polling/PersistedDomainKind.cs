namespace Njord.Persistence.Events.Polling;

/// <summary>Domain kind as stored by <see cref="PollingStarted"/>, <see cref="DomainPolled"/> and <see cref="PersistedDomainState"/>. Stored numbers never change or get reused.</summary>
public enum PersistedDomainKind
{
    Unknown = 0,
    Forecast = 1,
    AirQuality = 2,
    Flood = 3,
    Marine = 4,
    Seasonal = 5,
    Ensemble = 6,
}
