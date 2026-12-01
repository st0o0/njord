using System.Collections.Frozen;
using System.Text.Json;
using Njord.Core;
using Njord.Core.Forecast;
using Njord.OpenMeteo.Forecast;
using Njord.OpenMeteo.Http;

namespace Njord.OpenMeteo.Ensemble;

internal static class EnsembleResponseMappingExtensions
{
    private const string TimeKey = "time";

    private static readonly FrozenDictionary<string, EnsembleApiVariable> _spreadNames =
        ApiVariableNames.For<EnsembleApiVariable>().ToFrozenDictionary(kv => kv.Value, kv => kv.Key);

    private static readonly string[] _baseNames = [.. _spreadNames.Keys.OrderByDescending(n => n.Length)];

    public static DomainForecast<EnsemblePoint>? ToEnsembleForecast(
        this ForecastResponse response, DateTimeOffset modelRun, string primaryModel)
    {
        if (response.Hourly is not { } hourly || hourly.Count == 0)
        {
            return null;
        }

        if (!hourly.TryGetValue(TimeKey, out var timeElement))
        {
            return null;
        }

        var times = JsonSerializer.Deserialize(timeElement.GetRawText(), OpenMeteoJsonContext.Default.Int64Array) ?? [];
        if (times.Length == 0)
        {
            return null;
        }

        var suffix = $"_{primaryModel}";
        double?[]? tempSpread = null;
        double?[]? precipSpread = null;
        double?[]? windSpread = null;
        double?[]? pressureMslSpreadValues = null;
        double?[]? cloudCoverSpreadValues = null;
        double?[]? windGustsSpreadValues = null;
        double?[]? capeSpreadValues = null;
        double?[]? snowfallSpreadValues = null;
        double?[]? rainSpreadValues = null;
        double?[]? dewPointSpreadValues = null;
        double?[]? humiditySpreadValues = null;
        double?[]? surfacePressureSpreadValues = null;
        double?[]? windDirectionSpreadValues = null;
        double?[]? wetBulbTemperatureSpreadValues = null;
        double?[]? windSpeed100MSpreadValues = null;

        foreach (var (key, value) in hourly)
        {
            if (key == TimeKey)
            {
                continue;
            }

            var baseName = ResolveBaseName(key, suffix);
            if (baseName is null)
            {
                continue;
            }

            if (!_spreadNames.TryGetValue(baseName, out var variable))
            {
                continue;
            }

            var values = JsonSerializer.Deserialize(value.GetRawText(), OpenMeteoJsonContext.Default.NullableDoubleArray);
            switch (variable)
            {
                case EnsembleApiVariable.TemperatureSpread:
                    tempSpread = values;
                    break;
                case EnsembleApiVariable.PrecipitationSpread:
                    precipSpread = values;
                    break;
                case EnsembleApiVariable.WindSpeedSpread:
                    windSpread = values;
                    break;
                case EnsembleApiVariable.PressureMslSpread:
                    pressureMslSpreadValues = values;
                    break;
                case EnsembleApiVariable.CloudCoverSpread:
                    cloudCoverSpreadValues = values;
                    break;
                case EnsembleApiVariable.WindGustsSpread:
                    windGustsSpreadValues = values;
                    break;
                case EnsembleApiVariable.CapeSpread:
                    capeSpreadValues = values;
                    break;
                case EnsembleApiVariable.SnowfallSpread:
                    snowfallSpreadValues = values;
                    break;
                case EnsembleApiVariable.RainSpread:
                    rainSpreadValues = values;
                    break;
                case EnsembleApiVariable.DewPointSpread:
                    dewPointSpreadValues = values;
                    break;
                case EnsembleApiVariable.HumiditySpread:
                    humiditySpreadValues = values;
                    break;
                case EnsembleApiVariable.SurfacePressureSpread:
                    surfacePressureSpreadValues = values;
                    break;
                case EnsembleApiVariable.WindDirectionSpread:
                    windDirectionSpreadValues = values;
                    break;
                case EnsembleApiVariable.WetBulbTemperatureSpread:
                    wetBulbTemperatureSpreadValues = values;
                    break;
                case EnsembleApiVariable.WindSpeed100MSpread:
                    windSpeed100MSpreadValues = values;
                    break;
            }
        }

        var points = new EnsemblePoint[times.Length];
        for (var i = 0; i < times.Length; i++)
        {
            points[i] = new EnsemblePoint(
                ValidFrom: DateTimeOffset.FromUnixTimeSeconds(times[i]),
                TemperatureSpread: At(tempSpread, i),
                PrecipitationSpread: At(precipSpread, i),
                WindSpeedSpread: At(windSpread, i),
                PressureMslSpread: At(pressureMslSpreadValues, i),
                CloudCoverSpread: At(cloudCoverSpreadValues, i),
                WindGustsSpread: At(windGustsSpreadValues, i),
                CapeSpread: At(capeSpreadValues, i),
                SnowfallSpread: At(snowfallSpreadValues, i),
                RainSpread: At(rainSpreadValues, i),
                DewPointSpread: At(dewPointSpreadValues, i),
                HumiditySpread: At(humiditySpreadValues, i),
                SurfacePressureSpread: At(surfacePressureSpreadValues, i),
                WindDirectionSpread: At(windDirectionSpreadValues, i),
                WetBulbTemperatureSpread: At(wetBulbTemperatureSpreadValues, i),
                WindSpeed100MSpread: At(windSpeed100MSpreadValues, i));
        }

        return new DomainForecast<EnsemblePoint>(
            DomainKind.Ensemble, DateTimeOffset.FromUnixTimeSeconds(times[0]), TimeResolution.Hourly, [.. points]);
    }

    private static string? ResolveBaseName(string key, string modelSuffix)
    {
        foreach (var name in _baseNames)
        {
            if (key == name)
            {
                return name;
            }

            var suffixed = name + modelSuffix;
            if (key == suffixed)
            {
                return name;
            }
        }

        return null;
    }

    private static double? At(double?[]? series, int index) =>
        series is not null && index < series.Length ? series[index] : null;
}
