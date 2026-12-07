using System.Collections.Immutable;
using Njord.Core;
using Njord.Core.Domain;
using Njord.Core.Forecast;

namespace Njord.Core.Tests.Domain;

public sealed class StabilityMapTests
{
    private static readonly Location _location = new("Test", 0, 0);
    private static readonly DateTimeOffset _now = new(2026, 12, 7, 14, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Empty_map_has_unknown_overall()
    {
        Assert.Equal(StabilitySignal.Unknown, StabilityMap.Empty.Overall);
    }

    [Fact]
    public void Get_missing_variable_returns_unknown()
    {
        var result = StabilityMap.Empty.Get(ForecastParams.Temperature);

        Assert.Equal(StabilitySignal.Unknown, result.Signal);
        Assert.Equal(0.0, result.Magnitude);
    }

    [Fact]
    public void Single_variable_stable_when_low_deviation()
    {
        var ring = BuildRing(
            [20.0, 20.1, 20.0, 19.9],
            static (p, v) => p with { Temperature = v });

        var map = StabilityMap.Compute(ring, _now, stableThreshold: 0.5, volatileThreshold: 2.0);

        Assert.Equal(StabilitySignal.Stable, map.Get(ForecastParams.Temperature).Signal);
        Assert.Equal(StabilitySignal.Stable, map.Overall);
    }

    [Fact]
    public void Single_variable_drifting_when_monotonic()
    {
        var ring = BuildRing(
            [5.0, 7.0, 9.0, 11.0],
            static (p, v) => p with { WindSpeed = v });

        var map = StabilityMap.Compute(ring, _now, stableThreshold: 0.5, volatileThreshold: 2.0);

        Assert.Equal(StabilitySignal.Drifting, map.Get(ForecastParams.WindSpeed).Signal);
    }

    [Fact]
    public void Single_variable_volatile_when_high_deviation_non_monotonic()
    {
        var ring = BuildRing(
            [0.0, 8.0, 0.5, 7.5],
            static (p, v) => p with { Precipitation = v });

        var map = StabilityMap.Compute(ring, _now, stableThreshold: 0.5, volatileThreshold: 2.0);

        Assert.Equal(StabilitySignal.Volatile, map.Get(ForecastParams.Precipitation).Signal);
    }

    [Fact]
    public void Multiple_variables_overall_reflects_worst()
    {
        var ring = new RingBuffer<LocationForecast>(4);
        double[] temps = [20.0, 20.1, 20.0, 19.9];
        double[] precips = [0.0, 8.0, 0.5, 7.5];

        for (var i = 0; i < 4; i++)
        {
            var point = new ForecastPoint(_now, Temperature: temps[i], Precipitation: precips[i]);
            ring.Push(MakeForecast(point));
        }

        var map = StabilityMap.Compute(ring, _now, stableThreshold: 0.5, volatileThreshold: 2.0);

        Assert.Equal(StabilitySignal.Stable, map.Get(ForecastParams.Temperature).Signal);
        Assert.Equal(StabilitySignal.Volatile, map.Get(ForecastParams.Precipitation).Signal);
        Assert.Equal(StabilitySignal.Volatile, map.Overall);
    }

    [Fact]
    public void Insufficient_data_returns_unknown()
    {
        var ring = new RingBuffer<LocationForecast>(4);
        ring.Push(MakeForecast(new ForecastPoint(_now, Temperature: 20.0)));

        var map = StabilityMap.Compute(ring, _now, stableThreshold: 0.5, volatileThreshold: 2.0);

        Assert.Equal(StabilitySignal.Unknown, map.Overall);
        Assert.Equal(StabilitySignal.Unknown, map.Get(ForecastParams.Temperature).Signal);
    }

    [Fact]
    public void Drifting_between_thresholds_when_not_monotonic()
    {
        // σ between 0.5 and 2.0 but not monotonic → still Drifting (between thresholds)
        var ring = BuildRing(
            [10.0, 11.0, 10.5, 11.5],
            static (p, v) => p with { Pressure = v });

        var map = StabilityMap.Compute(ring, _now, stableThreshold: 0.5, volatileThreshold: 2.0);

        Assert.Equal(StabilitySignal.Drifting, map.Get(ForecastParams.Pressure).Signal);
    }

    private static RingBuffer<LocationForecast> BuildRing(
        double[] values,
        Func<ForecastPoint, double, ForecastPoint> withValue)
    {
        var ring = new RingBuffer<LocationForecast>(values.Length);
        foreach (var value in values)
        {
            var point = withValue(new ForecastPoint(_now), value);
            ring.Push(MakeForecast(point));
        }

        return ring;
    }

    private static LocationForecast MakeForecast(ForecastPoint point) =>
        new(_location, new DomainForecast<ForecastPoint>(
            DomainKind.Forecast, _now, TimeResolution.Hourly, ImmutableArray.Create(point)));
}
