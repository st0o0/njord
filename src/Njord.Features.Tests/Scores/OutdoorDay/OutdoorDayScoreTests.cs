using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Features.Scores.OutdoorDay;
using Njord.Messages.Results.Scores;
using Njord.Tests.Shared;
using static Njord.Tests.Shared.AlertRuleFixture;
using static Njord.Tests.Shared.FeatureRunner;
using static Njord.Tests.Shared.LifestyleFixture;

namespace Njord.Features.Tests.Scores.OutdoorDay;

public sealed class OutdoorDayScoreTests
{
    private static OutdoorDayScore Feature(OutdoorDayConfig? cfg = null) =>
        new(Options.Create(cfg ?? new OutdoorDayConfig { Enabled = true }));

    [Fact]
    public void Good_outdoor_day_scores_at_least_seventy()
    {
        var weather = Uniform(p => p with
        {
            Temperature = 22.0,
            Humidity = 50.0,
            WindSpeed = 2.0,
            Precipitation = 0.0,
            PrecipitationProbability = 0.0,
            UvIndex = 3.0,
            CloudCover = 20.0,
        });
        var air = CleanAir();
        var forecast = Combined(weather, air);

        var score = Assert.IsType<OutdoorDayScoreResult>(Run(Feature(), Now, forecast));

        Assert.True(score.Score >= 70, $"Expected >= 70 but got {score.Score}");
    }

    [Fact]
    public void Rainy_day_produces_low_score()
    {
        var weather = Uniform(p => p with
        {
            Temperature = 15.0,
            Humidity = 85.0,
            WindSpeed = 8.0,
            Precipitation = 5.0,
            PrecipitationProbability = 90.0,
            UvIndex = 1.0,
            CloudCover = 95.0,
        });
        var air = CleanAir();
        var forecast = Combined(weather, air);

        var score = Assert.IsType<OutdoorDayScoreResult>(Run(Feature(), Now, forecast));

        Assert.True(score.Score < 60, $"Expected < 60 but got {score.Score}");
    }

    [Fact]
    public void Missing_air_quality_yields_nothing()
    {
        var weather = Uniform(p => p with
        {
            Temperature = 22.0,
            Humidity = 50.0,
            WindSpeed = 2.0,
            Precipitation = 0.0,
            PrecipitationProbability = 0.0,
            UvIndex = 3.0,
            CloudCover = 20.0,
        });
        var forecast = ForecastOnly(weather);

        FeatureAssert.NoResult(Run(Feature(), Now, forecast));
    }

    [Fact]
    public void Disabled_feature_reports_not_enabled()
    {
        var feature = Feature(new OutdoorDayConfig { Enabled = false });
        Assert.False(feature.Enabled);
    }

    [Fact]
    public void Best_window_is_identified()
    {
        var weather = Day((hour, p) => p with
        {
            Temperature = hour is >= 4 and < 8 ? 22.0 : 5.0,
            Humidity = 50.0,
            WindSpeed = 2.0,
            Precipitation = 0.0,
            PrecipitationProbability = 0.0,
            UvIndex = 3.0,
            CloudCover = 20.0,
        });
        var air = CleanAir();
        var forecast = Combined(weather, air);

        var score = Assert.IsType<OutdoorDayScoreResult>(Run(Feature(), Now, forecast));

        Assert.Equal(4, score.BestHours);
        Assert.Equal(Now.AddHours(4), score.BestStart);
    }
}
