using Microsoft.Extensions.Options;
using Njord.Features.Conditions.InversionDetection;
using Njord.Messages.Results.Conditions;
using Njord.Messages.Stream;
using Njord.Tests.Shared;
using static Njord.Tests.Shared.AlertRuleFixture;
using static Njord.Tests.Shared.FeatureRunner;
using static Njord.Tests.Shared.LifestyleFixture;

namespace Njord.Features.Tests.Conditions.InversionDetection;

public sealed class InversionDetectionConditionTests
{
    private static InversionDetectionCondition Feature() => new(Options.Create(new InversionDetectionConfig { Enabled = true }));

    private static PipelineEvent? Eval(double surface, double t80, double? t120, double layer, double cloud, double wind)
    {
        var forecast = ForecastOnly(Uniform(point => point with
        {
            Temperature = surface,
            Temperature80M = t80,
            Temperature120M = t120,
            BoundaryLayerHeight = layer,
            CloudCover = cloud,
            WindSpeed = wind,
        }));
        return Run(Feature(), Now, forecast);
    }

    [Fact]
    public void A_clear_calm_shallow_inversion_is_a_strong_radiation_inversion()
    {
        var result = Assert.IsType<InversionDetectionConditionResult>(Eval(2.0, 4.5, 5.0, 400, 10, 1));

        Assert.Multiple(
            () => Assert.Equal(InversionStrength.Strong, result.Strength),
            () => Assert.Equal(InversionType.Radiation, result.InversionType),
            () => Assert.Equal(2.5, result.TemperatureDifferenceC),
            () => Assert.Equal(400, result.BoundaryLayerHeightM));
    }

    [Fact]
    public void A_cloudy_windy_strong_shallow_inversion_is_subsidence()
    {
        var result = Assert.IsType<InversionDetectionConditionResult>(Eval(2.0, 5.0, 5.0, 400, 80, 6));

        Assert.Equal(InversionType.Subsidence, result.InversionType);
    }

    [Fact]
    public void A_mild_cloudy_inversion_is_frontal()
    {
        var result = Assert.IsType<InversionDetectionConditionResult>(Eval(2.0, 3.0, 3.0, 700, 80, 6));

        Assert.Multiple(
            () => Assert.Equal(InversionStrength.Mild, result.Strength),
            () => Assert.Equal(InversionType.Frontal, result.InversionType));
    }

    [Fact]
    public void A_very_shallow_strong_inversion_is_extreme()
    {
        var result = Assert.IsType<InversionDetectionConditionResult>(Eval(0.0, 5.0, 6.0, 200, 10, 1));

        Assert.Equal(InversionStrength.Extreme, result.Strength);
    }

    [Fact]
    public void A_normal_atmosphere_returns_none_strength_with_readings()
    {
        var result = Assert.IsType<InversionDetectionConditionResult>(Eval(10.0, 9.0, 8.0, 400, 10, 1));

        Assert.Multiple(
            () => Assert.Equal(InversionStrength.None, result.Strength),
            () => Assert.Equal(InversionType.Unknown, result.InversionType),
            () => Assert.Equal(-1.0, result.TemperatureDifferenceC),
            () => Assert.Equal(400, result.BoundaryLayerHeightM));
    }

    [Fact]
    public void A_deep_boundary_layer_returns_none_strength()
    {
        var result = Assert.IsType<InversionDetectionConditionResult>(Eval(2.0, 5.0, 5.0, 800, 10, 1));

        Assert.Equal(InversionStrength.None, result.Strength);
    }

    [Theory]
    [InlineData(0.0, 400, InversionStrength.None)]
    [InlineData(1.0, 799, InversionStrength.Mild)]
    [InlineData(1.0, 800, InversionStrength.None)]
    [InlineData(2.01, 499, InversionStrength.Strong)]
    [InlineData(2.0, 499, InversionStrength.Mild)]
    [InlineData(4.01, 299, InversionStrength.Extreme)]
    [InlineData(4.01, 300, InversionStrength.Strong)]
    public void Strength_boundaries(double diff, double layer, InversionStrength expected) => Assert.Equal(expected, InversionDetectionCondition.ClassifyStrength(diff, layer));

    [Fact]
    public void Nothing_is_reported_without_the_80m_temperature()
    {
        var forecast = ForecastOnly(Uniform(point => point with { Temperature80M = null }));

        FeatureAssert.NoResult(Run(Feature(), Now, forecast));
    }
}
