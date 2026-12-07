using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Alerts;
using Njord.Messages.Stream;

namespace Njord.Features.Alerts.MigraineRisk;

public sealed class MigraineRiskAlert(IOptions<MigraineRiskConfig> config) : FeatureRule<ForecastEnsembleInput>
{
    private const int DefaultShortLookbackHours = 6;

    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Alert,
        FeatureCategory.Forecast,
        Name: "MigraineRisk",
        new DomainRequirements(
            Forecast: ForecastParams.Pressure | ForecastParams.Temperature | ForecastParams.Humidity
                | ForecastParams.DewPoint | ForecastParams.WindDirection,
            OptionalEnsemble: EnsembleParams.PressureMslSpread),
        PollDepth: DefaultShortLookbackHours,
        EntityMetadata: new EntityMetadata(EntityPlatform.BinarySensor, DeviceClass: "safety"));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastEnsembleInput? Project(LocationForecast forecast) =>
        forecast.Forecast is { } f ? new ForecastEnsembleInput(f, forecast.Ensemble) : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastEnsembleInput> ctx)
    {
        var cfg = config.Value;
        var nowHour = ctx.Now.HourStart();
        if (At(ctx, nowHour) is not { } current || current.Pressure is not { } pressureNow)
        {
            return null;
        }

        var drop6H = Drop(ctx, nowHour, pressureNow, cfg.ShortLookbackHours);
        var drop24H = Drop(ctx, nowHour, pressureNow, cfg.LongLookbackHours);

        var level = 0;
        var trigger = 0.0;
        var threshold = cfg.PressureThreshold6H;
        if (drop6H >= cfg.PressureThreshold6H)
        {
            level = 1;
            trigger = drop6H;
        }

        if (drop24H >= cfg.PressureThreshold24H)
        {
            level = 2;
            trigger = drop24H;
            threshold = cfg.PressureThreshold24H;
        }

        if (level > 0)
        {
            if (Swing(ctx, nowHour, cfg.LongLookbackHours, static p => p.Temperature) > cfg.TempSwingThreshold)
            {
                level++;
            }

            if (Swing(ctx, nowHour, cfg.LongLookbackHours, static p => p.Humidity) > cfg.HumiditySwingThreshold)
            {
                level++;
            }
        }

        if (IsFoehn(ctx, nowHour, current, cfg))
        {
            level += 2;
        }

        if (level == 0)
        {
            return null;
        }

        var severity = Math.Min(level, 3) switch
        {
            1 => AlertSeverity.Yellow,
            2 => AlertSeverity.Orange,
            _ => AlertSeverity.Red,
        };
        var spread = ctx.Current.Ensemble?.Points.SpreadAt(current.ValidFrom);
        var spreadLevel = ConfidenceThresholds.Default.LevelFor(spread?.PressureMslSpread);
        var stabilitySignal = ctx.EffectiveStability.Get(ForecastParams.Pressure).Signal;
        var confidence = CombinedConfidence.Compute(spreadLevel, stabilitySignal);
        return new MigraineRiskAlertResult(
            ctx.Location, severity, confidence.ToConfidence(), Math.Round(trigger, 1), threshold,
            PeakValue: null, HoursUntil: null, DurationHours: null, Level: confidence);
    }

    private static ForecastPoint? At(FeatureContext<ForecastEnsembleInput> ctx, DateTimeOffset hour)
    {
        foreach (var input in ctx.History)
        {
            foreach (var point in input.Forecast.Points)
            {
                if (point.ValidFrom == hour)
                {
                    return point;
                }
            }
        }

        return null;
    }

    private static double Drop(FeatureContext<ForecastEnsembleInput> ctx, DateTimeOffset nowHour, double pressureNow, int hours) =>
        At(ctx, nowHour.AddHours(-hours))?.Pressure is { } earlier ? earlier - pressureNow : 0.0;

    private static double Swing(FeatureContext<ForecastEnsembleInput> ctx, DateTimeOffset nowHour, int lookbackHours, Func<ForecastPoint, double?> selector)
    {
        double? min = null;
        double? max = null;
        for (var h = 0; h <= lookbackHours; h++)
        {
            if (At(ctx, nowHour.AddHours(-h)) is { } point && selector(point) is { } value)
            {
                min = min is null ? value : Math.Min(min.Value, value);
                max = max is null ? value : Math.Max(max.Value, value);
            }
        }

        return max - min ?? 0.0;
    }

    private static bool IsFoehn(FeatureContext<ForecastEnsembleInput> ctx, DateTimeOffset nowHour, ForecastPoint current, MigraineRiskConfig cfg)
    {
        if (current is not { WindDirection: { } direction, Temperature: { } temperature, Humidity: { } humidity, Pressure: { } pressure }
            || direction < cfg.FoehnDirectionMin || direction > cfg.FoehnDirectionMax)
        {
            return false;
        }

        return At(ctx, nowHour.AddHours(-cfg.FoehnLookbackHours)) is { Temperature: { } t0, Humidity: { } h0, Pressure: { } p0 }
            && temperature > t0 && humidity < h0 && pressure > p0;
    }
}
