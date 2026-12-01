namespace Njord.Core;

public static class DomainKindWireMappingExtensions
{
    public static string ToWireName(this DomainKind domain) => domain switch
    {
        DomainKind.Forecast => "forecast",
        DomainKind.AirQuality => "airquality",
        DomainKind.Flood => "flood",
        DomainKind.Marine => "marine",
        DomainKind.Seasonal => "seasonal",
        DomainKind.Ensemble => "ensemble",
        _ => throw new ArgumentOutOfRangeException(nameof(domain), domain, null),
    };
}
