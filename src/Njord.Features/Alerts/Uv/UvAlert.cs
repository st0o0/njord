using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Alerts.Shared;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Alerts;
using Njord.Messages.Stream;

namespace Njord.Features.Alerts.Uv;

public sealed class UvAlert(IOptions<UvConfig> config) : FeatureRule<ForecastEnsembleInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Alert,
        FeatureCategory.Forecast,
        Name: "Uv",
        new DomainRequirements(
            Forecast: ForecastParams.UvIndex,
            OptionalEnsemble: EnsembleParams.TemperatureSpread),
        EntityMetadata: new EntityMetadata(EntityPlatform.BinarySensor, DeviceClass: "safety"));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastEnsembleInput? Project(LocationForecast forecast) =>
        forecast.Forecast is { } f ? new ForecastEnsembleInput(f, forecast.Ensemble) : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastEnsembleInput> ctx)
    {
        if (ctx.Current.Forecast.NextHoursInclusive(ctx.Now).HighestBy(p => p.UvIndex) is not { UvIndex: { } uvIndex } peak || uvIndex <= 0)
        {
            return null;
        }

        var t = config.Value.Thresholds;
        var (uvLevel, severity, uvThreshold) = uvIndex switch
        {
            _ when uvIndex >= t[3] => (UvLevel.Extreme, AlertSeverity.Red, t[3]),
            _ when uvIndex >= t[2] => (UvLevel.VeryHigh, AlertSeverity.Red, t[2]),
            _ when uvIndex >= t[1] => (UvLevel.High, AlertSeverity.Orange, t[1]),
            _ when uvIndex >= t[0] => (UvLevel.Moderate, AlertSeverity.Yellow, t[0]),
            _ => (UvLevel.Moderate, AlertSeverity.None, 0.0),
        };

        if (severity == AlertSeverity.None)
        {
            return null;
        }

        var rounded = Math.Round(uvIndex, 1);
        var spread = ctx.Current.Ensemble?.Points.SpreadAt(peak.ValidFrom);
        var spreadLevel = ConfidenceThresholds.Default.LevelFor(spread?.TemperatureSpread);
        var stabilitySignal = ctx.EffectiveStability.Get(ForecastParams.UvIndex).Signal;
        var level = CombinedConfidence.Compute(spreadLevel, stabilitySignal);
        return new UvAlertResult(
            ctx.Location, severity, level.ToConfidence(), rounded, uvThreshold,
            PeakValue: null, HoursUntil: peak.HoursFrom(ctx.Now), DurationHours: null, Level: level,
            UvLevel: uvLevel, UvIndex: rounded);
    }
}
