namespace Njord.Core.Domain;

public static class FeatureCategoryMappingExtensions
{
    public static string ToWireName(this FeatureCategory category) => category switch
    {
        FeatureCategory.Forecast => "forecast",
        FeatureCategory.AirQuality => "airquality",
        FeatureCategory.Lifestyle => "lifestyle",
        FeatureCategory.Insight => "insight",
        FeatureCategory.Energy => "energy",
        FeatureCategory.Flood => "flood",
        FeatureCategory.Marine => "marine",
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, null),
    };
}
