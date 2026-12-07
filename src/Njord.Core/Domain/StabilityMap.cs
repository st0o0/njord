using System.Collections.Frozen;
using Njord.Core.Forecast;

namespace Njord.Core.Domain;

public sealed class StabilityMap
{
    private static readonly (ForecastParams Flag, Func<ForecastPoint, double?> Accessor)[] _trackedVariables =
    [
        (ForecastParams.Temperature, static p => p.Temperature),
        (ForecastParams.ApparentTemperature, static p => p.ApparentTemperature),
        (ForecastParams.WindSpeed, static p => p.WindSpeed),
        (ForecastParams.Precipitation, static p => p.Precipitation),
        (ForecastParams.Pressure, static p => p.Pressure),
        (ForecastParams.Humidity, static p => p.Humidity),
        (ForecastParams.DewPoint, static p => p.DewPoint),
        (ForecastParams.UvIndex, static p => p.UvIndex),
        (ForecastParams.WindGusts, static p => p.WindGusts),
        (ForecastParams.CloudCover, static p => p.CloudCover),
        (ForecastParams.Visibility, static p => p.Visibility),
        (ForecastParams.WindDirection, static p => p.WindDirection),
        (ForecastParams.WetBulbTemperature, static p => p.WetBulbTemperature),
        (ForecastParams.SurfacePressure, static p => p.SurfacePressure),
    ];

    public static StabilityMap Empty { get; } = new(FrozenDictionary<ForecastParams, VariableStability>.Empty);

    private readonly FrozenDictionary<ForecastParams, VariableStability> _entries;

    private StabilityMap(FrozenDictionary<ForecastParams, VariableStability> entries)
    {
        _entries = entries;

        var worst = StabilitySignal.Unknown;
        foreach (var entry in entries.Values)
        {
            if (entry.Signal > worst)
            {
                worst = entry.Signal;
            }
        }

        Overall = worst;
    }

    public StabilitySignal Overall { get; }

    public VariableStability Get(ForecastParams variable) =>
        _entries.TryGetValue(variable, out var stability) ? stability : default;

    public IReadOnlyDictionary<ForecastParams, VariableStability> Entries => _entries;

    public static StabilityMap Compute(
        RingBuffer<LocationForecast> ring,
        DateTimeOffset now,
        double stableThreshold = 0.5,
        double volatileThreshold = 2.0)
    {
        if (ring.Count < 2)
        {
            return Empty;
        }

        var targetHour = now.HourStart();
        var entries = new Dictionary<ForecastParams, VariableStability>();

        foreach (var (flag, accessor) in _trackedVariables)
        {
            var values = CollectValues(ring, targetHour, accessor);
            if (values.Count < 2)
            {
                continue;
            }

            var stdDev = StandardDeviation(values);
            var signal = Classify(values, stdDev, stableThreshold, volatileThreshold);
            entries[flag] = new VariableStability(signal, Math.Round(stdDev, 4));
        }

        return entries.Count == 0 ? Empty : new StabilityMap(entries.ToFrozenDictionary());
    }

    private static List<double> CollectValues(
        RingBuffer<LocationForecast> ring,
        DateTimeOffset targetHour,
        Func<ForecastPoint, double?> accessor)
    {
        var values = new List<double>(ring.Count);
        for (var i = 0; i < ring.Count; i++)
        {
            var forecast = ring[i].Forecast;
            if (forecast is null)
            {
                continue;
            }

            var closest = ClosestPoint(forecast.Points, targetHour);
            if (closest is not null && accessor(closest) is { } value)
            {
                values.Add(value);
            }
        }

        return values;
    }

    private static ForecastPoint? ClosestPoint(
        System.Collections.Immutable.ImmutableArray<ForecastPoint> points,
        DateTimeOffset targetHour)
    {
        if (points.IsDefaultOrEmpty)
        {
            return null;
        }

        ForecastPoint? closest = null;
        var minDelta = long.MaxValue;
        foreach (var point in points)
        {
            var delta = Math.Abs((point.ValidFrom - targetHour).Ticks);
            if (delta < minDelta)
            {
                minDelta = delta;
                closest = point;
            }
        }

        return closest;
    }

    private static double StandardDeviation(List<double> values)
    {
        var mean = 0.0;
        foreach (var v in values)
        {
            mean += v;
        }

        mean /= values.Count;

        var sumSq = 0.0;
        foreach (var v in values)
        {
            var diff = v - mean;
            sumSq += diff * diff;
        }

        return Math.Sqrt(sumSq / values.Count);
    }

    private static StabilitySignal Classify(
        List<double> values,
        double stdDev,
        double stableThreshold,
        double volatileThreshold)
    {
        if (stdDev < stableThreshold)
        {
            return StabilitySignal.Stable;
        }

        if (IsMonotonic(values))
        {
            return StabilitySignal.Drifting;
        }

        return stdDev >= volatileThreshold ? StabilitySignal.Volatile : StabilitySignal.Drifting;
    }

    private static bool IsMonotonic(List<double> values)
    {
        if (values.Count < 2)
        {
            return true;
        }

        var increasing = true;
        var decreasing = true;
        for (var i = 1; i < values.Count; i++)
        {
            if (values[i] > values[i - 1])
            {
                decreasing = false;
            }

            if (values[i] < values[i - 1])
            {
                increasing = false;
            }
        }

        return increasing || decreasing;
    }
}
