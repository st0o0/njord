using Njord.Core;
using Njord.Persistence.Events.Polling;

namespace Njord.Polling;

internal static class DomainKindPersistenceMappingExtensions
{
    public static PersistedDomainKind ToPersistence(this DomainKind domain) => domain switch
    {
        DomainKind.Forecast => PersistedDomainKind.Forecast,
        DomainKind.AirQuality => PersistedDomainKind.AirQuality,
        DomainKind.Flood => PersistedDomainKind.Flood,
        DomainKind.Marine => PersistedDomainKind.Marine,
        DomainKind.Seasonal => PersistedDomainKind.Seasonal,
        DomainKind.Ensemble => PersistedDomainKind.Ensemble,
        _ => throw new ArgumentOutOfRangeException(nameof(domain), domain, "Unknown domain kind"),
    };

    public static DomainKind ToDomain(this PersistedDomainKind domain) => domain switch
    {
        PersistedDomainKind.Forecast => DomainKind.Forecast,
        PersistedDomainKind.AirQuality => DomainKind.AirQuality,
        PersistedDomainKind.Flood => DomainKind.Flood,
        PersistedDomainKind.Marine => DomainKind.Marine,
        PersistedDomainKind.Seasonal => DomainKind.Seasonal,
        PersistedDomainKind.Ensemble => DomainKind.Ensemble,
        _ => throw new ArgumentOutOfRangeException(nameof(domain), domain, "Unknown persisted domain kind"),
    };
}
