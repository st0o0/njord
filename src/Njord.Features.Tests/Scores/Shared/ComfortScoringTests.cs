using Njord.Features.Scores.Shared;

namespace Njord.Features.Tests.Scores.Shared;

public sealed class ComfortScoringTests
{
    [Fact]
    public void Ideal_conditions_produce_high_score()
    {
        var score = ComfortScoring.ComfortScore(temperature: 21.0, humidity: 45.0, windSpeed: 2.0);

        Assert.Equal(1.0, score);
    }

    [Fact]
    public void Moderate_conditions_produce_medium_score()
    {
        var score = ComfortScoring.ComfortScore(temperature: 16.0, humidity: 65.0, windSpeed: 5.0);

        Assert.Equal(0.7 * 0.5 + 0.7 * 0.3 + 0.7 * 0.2, score);
    }

    [Fact]
    public void Extreme_cold_and_humid_produce_low_score()
    {
        var score = ComfortScoring.ComfortScore(temperature: -5.0, humidity: 95.0, windSpeed: 15.0);

        Assert.Equal(0.1 * 0.5 + 0.3 * 0.3 + 0.1 * 0.2, score);
    }

    [Fact]
    public void Wind_comfort_gentle_breeze()
    {
        Assert.Equal(1.0, ComfortScoring.WindComfortScore(2.0));
    }

    [Fact]
    public void Wind_comfort_strong_wind()
    {
        Assert.Equal(0.1, ComfortScoring.WindComfortScore(12.0));
    }

    [Fact]
    public void No_rain_no_probability_returns_max()
    {
        Assert.Equal(1.0, ComfortScoring.PrecipitationRiskScore(0.0, null));
    }

    [Fact]
    public void Heavy_rain_high_probability_returns_min()
    {
        Assert.Equal(0.1, ComfortScoring.PrecipitationRiskScore(5.0, 90.0));
    }
}
