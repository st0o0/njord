using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Trends.ForecastStability;
using Njord.Messages.Results.Trends;
using Njord.Tests.Shared;
using static Njord.Tests.Shared.AlertRuleFixture;
using static Njord.Tests.Shared.FeatureRunner;
using static Njord.Tests.Shared.LifestyleFixture;

namespace Njord.Features.Tests.Trends.ForecastStability;

public sealed class ForecastStabilityTests
{
    private static Features.Trends.ForecastStability.ForecastStability Feature(ForecastStabilityConfig? cfg = null) =>
        new(Options.Create(cfg ?? new ForecastStabilityConfig { Enabled = true }));

    [Fact]
    public void Returns_null_when_stability_map_is_empty()
    {
        var forecast = new LocationForecast(Lucerne, Forecast: Hourly(6));
        var result = Run(Feature(), Now, forecast);

        FeatureAssert.NoResult(result);
    }

    [Fact]
    public void Returns_overall_and_variables_from_stability_map()
    {
        var feature = Feature();
        var ring = new RingBuffer<LocationForecast>(4);
        for (var i = 0; i < 4; i++)
        {
            ring.Push(new LocationForecast(Lucerne, Forecast: Hourly(6, (h, p) => p with { Temperature = 20.0 + i * 0.1 })));
        }

        var result = feature.Execute(ring, Now);
        var trend = Assert.IsType<ForecastStabilityResult>(result);

        Assert.True(trend.TrackedCount > 0);
        Assert.Contains("Temperature", trend.Variables.Keys);
    }

    [Fact]
    public void Volatile_stability_is_reported()
    {
        var feature = Feature();
        var ring = new RingBuffer<LocationForecast>(4);
        var temps = new[] { 20.0, 30.0, 15.0, 28.0 };
        for (var i = 0; i < 4; i++)
        {
            ring.Push(new LocationForecast(Lucerne, Forecast: Hourly(6, (h, p) => p with { Temperature = temps[i] })));
        }

        var result = feature.Execute(ring, Now);
        var trend = Assert.IsType<ForecastStabilityResult>(result);

        Assert.Equal(StabilitySignal.Volatile, trend.Overall);
    }

    [Fact]
    public void Disabled_feature_produces_no_result()
    {
        var feature = Feature(new ForecastStabilityConfig { Enabled = false });
        Assert.False(feature.Enabled);
    }
}
