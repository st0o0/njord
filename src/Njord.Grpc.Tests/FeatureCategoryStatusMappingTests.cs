using Njord.Core.Domain;
using Njord.Grpc.Mapping;

namespace Njord.Grpc.Tests;

public sealed class FeatureCategoryStatusMappingTests
{
    [Theory]
    [InlineData(FeatureCategory.Forecast, "Forecast")]
    [InlineData(FeatureCategory.AirQuality, "AirQuality")]
    [InlineData(FeatureCategory.Lifestyle, "Lifestyle")]
    [InlineData(FeatureCategory.Insight, "Insight")]
    [InlineData(FeatureCategory.Energy, "Energy")]
    [InlineData(FeatureCategory.Flood, "Flood")]
    [InlineData(FeatureCategory.Marine, "Marine")]
    public void Category_keeps_the_text_the_consumer_reads(FeatureCategory category, string expected) =>
        Assert.Equal(expected, category.ToStatusName());

    [Fact]
    public void Every_category_has_a_status_name_equal_to_its_enum_name()
    {
        foreach (var category in Enum.GetValues<FeatureCategory>().Where(v => v != FeatureCategory.Unknown))
        {
            Assert.Equal(category.ToString(), category.ToStatusName());
        }
    }

    [Fact]
    public void An_undefined_category_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ((FeatureCategory)99).ToStatusName());

    [Fact]
    public void The_unknown_category_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FeatureCategory.Unknown.ToStatusName());
}
