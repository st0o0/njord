using Njord.Features.Scores.Shared;

namespace Njord.Features.Tests.Scores.Shared;

public sealed class AirQualityScoringTests
{
    [Fact]
    public void Clean_air_low_pollen_returns_high_score()
    {
        Assert.Equal(1.0 * 0.6 + 1.0 * 0.4, AirQualityScoring.AirQualityScore(5.0, 0.5));
    }

    [Fact]
    public void Moderate_pm25_moderate_pollen()
    {
        Assert.Equal(0.7 * 0.6 + 0.7 * 0.4, AirQualityScoring.AirQualityScore(20.0, 2.0));
    }

    [Fact]
    public void High_pm25_high_pollen_returns_low_score()
    {
        Assert.Equal(0.1 * 0.6 + 0.1 * 0.4, AirQualityScoring.AirQualityScore(60.0, 7.0));
    }

    [Fact]
    public void Null_values_use_neutral_score()
    {
        Assert.Equal(0.5 * 0.6 + 0.5 * 0.4, AirQualityScoring.AirQualityScore(null, null));
    }
}
