using Njord.Core.Domain;

namespace Njord.Grpc.Mapping;

public static class FeatureCategoryStatusMappingExtensions
{
    // Pascal-case text that ha-njord reads from StatusResponse.ActiveEnrichments ("<Category>:<Name>").
    public static string ToStatusName(this FeatureCategory category) => category switch
    {
        FeatureCategory.Forecast => "Forecast",
        FeatureCategory.AirQuality => "AirQuality",
        FeatureCategory.Lifestyle => "Lifestyle",
        FeatureCategory.Insight => "Insight",
        FeatureCategory.Energy => "Energy",
        FeatureCategory.Flood => "Flood",
        FeatureCategory.Marine => "Marine",
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, null),
    };
}
