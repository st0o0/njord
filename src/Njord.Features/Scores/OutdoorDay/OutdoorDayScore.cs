using Microsoft.Extensions.Options;
using Njord.Core.AirQuality;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Scores.Shared;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Scores;
using Njord.Messages.Stream;

namespace Njord.Features.Scores.OutdoorDay;

public sealed class OutdoorDayScore(IOptions<OutdoorDayConfig> config) : FeatureRule<ForecastAqEnsembleInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Score,
        FeatureCategory.Lifestyle,
        Name: "OutdoorDay",
        new DomainRequirements(
            Forecast: ForecastParams.Temperature | ForecastParams.Humidity | ForecastParams.WindSpeed
                | ForecastParams.Precipitation | ForecastParams.PrecipitationProbability
                | ForecastParams.UvIndex | ForecastParams.CloudCover,
            OptionalForecast: ForecastParams.IsDay,
            AirQuality: AirQualityParams.Pm25,
            OptionalAirQuality: AirQualityParams.BirchPollen,
            OptionalEnsemble: EnsembleParams.TemperatureSpread),
        EntityMetadata: new EntityMetadata(EntityPlatform.Sensor, Unit: "%"));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastAqEnsembleInput? Project(LocationForecast forecast) =>
        forecast is { Forecast: { } f, AirQuality: { } aq }
            ? new ForecastAqEnsembleInput(f, aq, forecast.Ensemble)
            : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastAqEnsembleInput> ctx)
    {
        var cfg = config.Value;
        var forecastHours = ctx.Current.Forecast.NextHoursInclusive(ctx.Now).ToList();
        if (forecastHours.Count == 0)
        {
            return null;
        }

        var aqPoints = ctx.Current.AirQuality.NextHoursInclusive(ctx.Now).ToList();
        var hourlyScores = new List<(DateTimeOffset Time, double Score)>(forecastHours.Count);

        foreach (var point in forecastHours)
        {
            if (point is not
                {
                    Temperature: { } temp, Humidity: { } humid, WindSpeed: { } wind,
                    Precipitation: { } precip, UvIndex: { } uv, CloudCover: { } cloud
                })
            {
                continue;
            }

            var aq = NearestAq(aqPoints, point.ValidFrom);
            var comfort = ComfortScoring.ComfortScore(temp, humid, wind) * 0.4;
            var precipitation = ComfortScoring.PrecipitationRiskScore(precip, point.PrecipitationProbability) * 0.2;
            var airQuality = AirQualityScoring.AirQualityScore(aq?.Pm25, aq?.BirchPollen) * 0.2;
            var uvSafety = UvSafetyScoring.UvSafetyScore(uv) * 0.1;
            var cloudBonus = (100.0 - cloud) / 100.0 * 0.1;
            var hourScore = (comfort + precipitation + airQuality + uvSafety + cloudBonus) * 100.0;
            hourlyScores.Add((point.ValidFrom, hourScore));
        }

        if (hourlyScores.Count == 0)
        {
            return null;
        }

        var window = WindowCalculation.BestWindow(
            hourlyScores,
            cfg.WindowHours,
            t => forecastHours.Find(p => p.ValidFrom == t)?.IsDay is > 0);

        if (window is not var (start, hours, avg))
        {
            return null;
        }

        var stabilitySignal = ctx.EffectiveStability.Get(ForecastParams.Temperature).Signal;
        var level = CombinedConfidence.Compute(ConfidenceLevel.Unknown, stabilitySignal);
        return new OutdoorDayScoreResult(ctx.Location, (int)Math.Round(avg), start, hours, level, level.ToConfidence());
    }

    private static AirQualityPoint? NearestAq(List<AirQualityPoint> points, DateTimeOffset target)
    {
        if (points.Count == 0)
        {
            return null;
        }

        AirQualityPoint? closest = null;
        var minDelta = long.MaxValue;
        foreach (var point in points)
        {
            var delta = Math.Abs((point.ValidFrom - target).Ticks);
            if (delta < minDelta)
            {
                minDelta = delta;
                closest = point;
            }
        }

        return closest;
    }
}
