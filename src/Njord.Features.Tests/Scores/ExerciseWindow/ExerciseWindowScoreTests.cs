using System.Collections.Immutable;
using Microsoft.Extensions.Options;
using Njord.Core;
using Njord.Core.AirQuality;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Core.Marine;
using Njord.Features.Scores.ExerciseWindow;
using Njord.Messages.Results.Scores;
using Njord.Tests.Shared;
using static Njord.Tests.Shared.AlertRuleFixture;
using static Njord.Tests.Shared.FeatureRunner;
using static Njord.Tests.Shared.LifestyleFixture;

namespace Njord.Features.Tests.Scores.ExerciseWindow;

public sealed class ExerciseWindowScoreTests
{
    private static ExerciseWindowScore Feature(bool enabled = true) =>
        new(Options.Create(new ExerciseWindowConfig { Enabled = enabled }));

    [Fact]
    public void Perfect_running_weather_scores_high()
    {
        var forecast = new LocationForecast(
            Lucerne,
            Forecast: Uniform(p => p with
            {
                Temperature = 18.0,
                ApparentTemperature = 16.0,
                Humidity = 50.0,
                WindSpeed = 2.0,
                Precipitation = 0.0,
                UvIndex = 3.0,
            }),
            AirQuality: CleanAir());

        var result = Assert.IsType<ExerciseWindowScoreResult>(Run(Feature(), Now, forecast));
        Assert.True(result.Score >= 70, $"Expected >= 70, got {result.Score}");
    }

    [Fact]
    public void Too_hot_scores_low()
    {
        var forecast = new LocationForecast(
            Lucerne,
            Forecast: Uniform(p => p with
            {
                Temperature = 40.0,
                ApparentTemperature = 42.0,
                Humidity = 80.0,
                WindSpeed = 1.0,
                Precipitation = 0.0,
                UvIndex = 11.0,
            }),
            AirQuality: CleanAir(24, (_, aq) => aq with { Pm25 = 60.0 }));

        var result = Assert.IsType<ExerciseWindowScoreResult>(Run(Feature(), Now, forecast));
        Assert.True(result.Score < 60, $"Expected < 60, got {result.Score}");
    }

    [Fact]
    public void Works_without_marine_data()
    {
        var forecast = new LocationForecast(
            Lucerne,
            Forecast: Uniform(p => p with
            {
                Temperature = 18.0,
                ApparentTemperature = 16.0,
                Humidity = 50.0,
                WindSpeed = 3.0,
                Precipitation = 0.0,
                UvIndex = 3.0,
            }),
            AirQuality: CleanAir());

        var result = Assert.IsType<ExerciseWindowScoreResult>(Run(Feature(), Now, forecast));
        Assert.True(result.Score > 0);
    }

    [Fact]
    public void Returns_null_when_air_quality_missing()
    {
        var forecast = new LocationForecast(Lucerne, Forecast: Uniform(p => p with
        {
            Temperature = 18.0,
            ApparentTemperature = 16.0,
            Humidity = 50.0,
            WindSpeed = 3.0,
            Precipitation = 0.0,
        }));

        var result = Run(Feature(), Now, forecast);
        FeatureAssert.NoResult(result);
    }

    [Fact]
    public void Thermal_comfort_score_in_ideal_range()
    {
        Assert.Equal(1.0, ExerciseWindowScore.ThermalComfortScore(16.0));
    }

    [Fact]
    public void Thermal_comfort_score_outside_range()
    {
        Assert.Equal(0.2, ExerciseWindowScore.ThermalComfortScore(35.0));
    }
}
