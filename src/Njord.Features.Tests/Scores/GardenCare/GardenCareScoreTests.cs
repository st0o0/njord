using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Scores.GardenCare;
using Njord.Messages.Results.Scores;
using Njord.Tests.Shared;
using static Njord.Tests.Shared.AlertRuleFixture;
using static Njord.Tests.Shared.FeatureRunner;
using static Njord.Tests.Shared.LifestyleFixture;

namespace Njord.Features.Tests.Scores.GardenCare;

public sealed class GardenCareScoreTests
{
    private static GardenCareScore Feature(GardenCareConfig? cfg = null) =>
        new(Options.Create(cfg ?? new GardenCareConfig { Enabled = true }));

    [Fact]
    public void Ideal_conditions_produce_high_score()
    {
        var weather = Uniform(p => p with
        {
            Temperature = 20.0,
            Humidity = 50.0,
            WindSpeed = 2.0,
            Precipitation = 0.0,
            SoilMoisture0To1Cm = 0.2,
            Evapotranspiration = 0.1,
        });
        var forecast = Combined(weather, CleanAir());

        var result = Assert.IsType<GardenCareScoreResult>(Run(Feature(), Now, forecast));

        Assert.True(result.Score >= 70, $"expected >= 70, got {result.Score}");
    }

    [Fact]
    public void Rainy_conditions_produce_low_score()
    {
        var weather = Uniform(p => p with
        {
            Temperature = 15.0,
            Humidity = 90.0,
            WindSpeed = 8.0,
            Precipitation = 5.0,
            PrecipitationProbability = 90.0,
            SoilMoisture0To1Cm = 0.6,
        });
        var forecast = Combined(weather, CleanAir());

        var result = Assert.IsType<GardenCareScoreResult>(Run(Feature(), Now, forecast));

        Assert.True(result.Score <= 55, $"expected <= 55, got {result.Score}");
    }

    [Fact]
    public void Missing_air_quality_returns_null()
    {
        var weather = Uniform(p => p with { Temperature = 20.0, Humidity = 50.0, WindSpeed = 2.0, Precipitation = 0.0 });
        var forecast = ForecastOnly(weather);

        FeatureAssert.NoResult(Run(Feature(), Now, forecast));
    }
}
