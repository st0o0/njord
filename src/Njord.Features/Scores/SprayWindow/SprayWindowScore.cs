using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Shared;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Scores;
using Njord.Messages.Stream;

namespace Njord.Features.Scores.SprayWindow;

public sealed class SprayWindowScore(IOptions<SprayWindowConfig> config) : FeatureRule<ForecastInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Score,
        FeatureCategory.Lifestyle,
        Name: "SprayWindow",
        new DomainRequirements(Forecast: ForecastParams.WindSpeed | ForecastParams.Rain
            | ForecastParams.PrecipitationProbability | ForecastParams.Temperature | ForecastParams.Humidity,
            OptionalEnsemble: EnsembleParams.WindSpeedSpread),
        EntityMetadata: new EntityMetadata(EntityPlatform.Sensor, Unit: "%"));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastInput? Project(LocationForecast forecast) =>
        forecast.Forecast is { } w ? new ForecastInput(w) : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastInput> ctx)
    {
        var hours = ctx.Current.Forecast.NextHours(ctx.Now);
        if (hours.Count == 0)
        {
            return null;
        }

        var options = config.Value;
        var scores = hours.Select((_, i) => ScoreHour(hours, i, options)).ToList();
        var windows = WindowScanner.Scan(scores, options.MinWindowScore, options.MinWindowHours, options.MaxWindows);
        var stabilitySignal = ctx.EffectiveStability.Get(ForecastParams.WindSpeed).Signal;
        var level = CombinedConfidence.Compute(ConfidenceLevel.Unknown, stabilitySignal);
        if (windows.Count > 0)
        {
            var best = windows.OrderByDescending(window => window.Score).ThenBy(window => window.Start).First();
            return new SprayWindowScoreResult(ctx.Location, best.Score, best.Start, (int)(best.End - best.Start).TotalHours, level, level.ToConfidence()) { Windows = windows };
        }

        var top = scores.MaxBy(score => score.Score)!;
        return new SprayWindowScoreResult(ctx.Location, (int)Math.Round(top.Score), top.Time, 0, level, level.ToConfidence()) { Windows = windows };
    }

    private static HourlyScore ScoreHour(IReadOnlyList<ForecastPoint> hours, int index, SprayWindowConfig options)
    {
        var point = hours[index];
        if (point is not { WindSpeed: { } wind, Temperature: { } temperature, Humidity: { } humidity })
        {
            return new HourlyScore(point.ValidFrom, 0.0);
        }

        if (wind > options.MaxWindSpeed)
        {
            return new HourlyScore(point.ValidFrom, 0.0, LimitingKind.Wind, wind);
        }

        var upcoming = hours.Skip(index).Take(Math.Max(1, options.RainFreeHours));
        var wet = upcoming.FirstOrDefault(p => p.Rain is > 0.0 || p.PrecipitationProbability is { } prob && prob >= options.RainProbabilityLimit);
        if (wet is not null)
        {
            return new HourlyScore(point.ValidFrom, 0.0, LimitingKind.Rain, wet.Rain ?? wet.PrecipitationProbability ?? 0.0);
        }

        var temperatureScore = 20.0 * Falloff(temperature, options.MinTemp, options.MaxTemp, options.TemperatureFalloff);
        var humidityScore = 10.0 * Falloff(humidity, options.HumidityMin, options.HumidityMax, options.HumidityFalloff);
        var total = 70.0 + temperatureScore + humidityScore;

        LimitingKind? worst = null;
        double? worstValue = null;
        if (temperatureScore < 20.0 && 20.0 - temperatureScore >= 10.0 - humidityScore)
        {
            worst = temperature < options.MinTemp ? LimitingKind.TemperatureLow : LimitingKind.TemperatureHigh;
            worstValue = temperature;
        }
        else if (humidityScore < 10.0)
        {
            worst = LimitingKind.Humidity;
            worstValue = humidity;
        }

        return new HourlyScore(point.ValidFrom, total, worst, worstValue);
    }

    private static double Falloff(double value, double min, double max, double width)
    {
        var distance = value < min ? min - value : value > max ? value - max : 0.0;
        return Math.Max(0.0, 1.0 - distance / width);
    }
}
