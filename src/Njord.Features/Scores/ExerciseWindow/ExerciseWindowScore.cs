using Microsoft.Extensions.Options;
using Njord.Core.AirQuality;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Core.Marine;
using Njord.Features.Scores.Shared;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Scores;
using Njord.Messages.Stream;

namespace Njord.Features.Scores.ExerciseWindow;

public sealed class ExerciseWindowScore(IOptions<ExerciseWindowConfig> config) : FeatureRule<ForecastAqMarineEnsembleInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Score,
        FeatureCategory.Lifestyle,
        Name: "ExerciseWindow",
        new DomainRequirements(
            Forecast: ForecastParams.Temperature | ForecastParams.ApparentTemperature | ForecastParams.Humidity
                | ForecastParams.WindSpeed | ForecastParams.Precipitation | ForecastParams.UvIndex,
            AirQuality: AirQualityParams.Pm25,
            OptionalMarine: MarineParams.SwellWaveHeight,
            OptionalEnsemble: EnsembleParams.TemperatureSpread),
        EntityMetadata: new EntityMetadata(EntityPlatform.Sensor, Unit: "%"));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastAqMarineEnsembleInput? Project(LocationForecast forecast) =>
        forecast is { Forecast: { } f, AirQuality: { } aq }
            ? new ForecastAqMarineEnsembleInput(f, aq, forecast.Marine, forecast.Ensemble)
            : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastAqMarineEnsembleInput> ctx)
    {
        var cfg = config.Value;
        var hours = ctx.Current.Forecast.NextHours(ctx.Now);
        if (hours.Count == 0)
        {
            return null;
        }

        var aqPoints = ctx.Current.AirQuality.NextHoursInclusive(ctx.Now).ToList();
        var marinePoints = ctx.Current.Marine?.NextHoursInclusive(ctx.Now).ToList();
        var hourlyScores = new List<(DateTimeOffset Time, double Score)>(hours.Count);

        foreach (var point in hours)
        {
            var pm25 = ClosestPm25(aqPoints, point.ValidFrom);
            var score = ScoreHour(point, pm25, marinePoints, cfg);
            hourlyScores.Add((point.ValidFrom, score));
        }

        var window = WindowCalculation.BestWindow(hourlyScores, cfg.WindowHours);
        if (window is null)
        {
            return null;
        }

        var (start, windowHours, avgScore) = window.Value;
        var rounded = (int)Math.Round(Math.Clamp(avgScore, 0.0, 100.0));

        var stabilitySignal = ctx.EffectiveStability.Get(ForecastParams.Temperature).Signal;
        var level = CombinedConfidence.Compute(ConfidenceLevel.Unknown, stabilitySignal);
        return new ExerciseWindowScoreResult(ctx.Location, rounded, start, windowHours, level, level.ToConfidence());
    }

    internal static double ScoreHour(
        ForecastPoint point, double? pm25,
        IReadOnlyList<MarinePoint>? marinePoints, ExerciseWindowConfig cfg)
    {
        if (point is not
            {
                ApparentTemperature: { } apparent, Humidity: { } humidity,
                WindSpeed: { } windSpeed, Precipitation: { } precipitation
            })
        {
            return 0.0;
        }

        var thermal = ThermalComfortScore(apparent);
        var aq = AirQualityScoring.AirQualityScore(pm25, null);
        var precip = ComfortScoring.PrecipitationRiskScore(precipitation, point.PrecipitationProbability);
        var uv = UvSafetyScoring.UvSafetyScore(point.UvIndex);
        var wind = ComfortScoring.WindComfortScore(windSpeed);

        var score = 100.0 * (0.3 * thermal + 0.25 * aq + 0.2 * precip + 0.15 * uv + 0.1 * wind);

        if (marinePoints is { Count: > 0 } && CoastalBonus(marinePoints, point.ValidFrom))
        {
            score = Math.Min(score + 5.0, 100.0);
        }

        return score;
    }

    internal static double ThermalComfortScore(double apparentTemperature) => apparentTemperature switch
    {
        >= 10.0 and <= 22.0 => 1.0,
        >= 5.0 and < 10.0 or > 22.0 and <= 28.0 => 0.6,
        _ => 0.2,
    };

    private static bool CoastalBonus(IReadOnlyList<MarinePoint> points, DateTimeOffset validFrom)
    {
        foreach (var point in points)
        {
            if (point.ValidFrom == validFrom && point.SwellWaveHeight is < 1.0)
            {
                return true;
            }
        }

        return false;
    }

    private static double? ClosestPm25(IReadOnlyList<AirQualityPoint> aqPoints, DateTimeOffset validFrom)
    {
        foreach (var point in aqPoints)
        {
            if (point.ValidFrom == validFrom)
            {
                return point.Pm25;
            }
        }

        return aqPoints.Count > 0 ? aqPoints[0].Pm25 : null;
    }
}
