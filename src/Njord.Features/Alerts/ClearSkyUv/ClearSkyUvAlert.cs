using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Alerts.Shared;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Alerts;
using Njord.Messages.Stream;

namespace Njord.Features.Alerts.ClearSkyUv;

public sealed class ClearSkyUvAlert(IOptions<ClearSkyUvConfig> config) : FeatureRule<ForecastEnsembleInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Alert,
        FeatureCategory.Lifestyle,
        Name: "ClearSkyUv",
        new DomainRequirements(
            Forecast: ForecastParams.UvIndexClearSky | ForecastParams.IsDay,
            OptionalEnsemble: EnsembleParams.TemperatureSpread),
        EntityMetadata: new EntityMetadata(EntityPlatform.BinarySensor, DeviceClass: "safety"));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastEnsembleInput? Project(LocationForecast forecast) =>
        forecast.Forecast is { } f ? new ForecastEnsembleInput(f, forecast.Ensemble) : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastEnsembleInput> ctx)
    {
        var thresholds = config.Value.Thresholds.ToSeverity(ScanDirection.Max);
        var daytime = ctx.Current.Forecast.NextHoursInclusive(ctx.Now, config.Value.WindowHours)
            .Where(p => p.IsDay is > 0)
            .ToList();
        if (daytime.HighestBy(p => p.UvIndexClearSky) is not { UvIndexClearSky: { } peak } highest)
        {
            return null;
        }

        var (severity, effectiveThreshold) = thresholds.Classify(peak);
        if (severity == AlertSeverity.None)
        {
            return null;
        }

        var rounded = Math.Round(peak, 1);
        var spread = ctx.Current.Ensemble?.Points.SpreadAt(highest.ValidFrom);
        var spreadLevel = ConfidenceThresholds.Default.LevelFor(spread?.TemperatureSpread);
        var stabilitySignal = ctx.EffectiveStability.Get(ForecastParams.UvIndex).Signal;
        var level = CombinedConfidence.Compute(spreadLevel, stabilitySignal);
        return new ClearSkyUvAlertResult(
            ctx.Location, severity, level.ToConfidence(), rounded, effectiveThreshold,
            PeakValue: null, HoursUntil: highest.HoursFrom(ctx.Now), DurationHours: null, Level: level,
            PeakClearSkyUv: rounded);
    }
}
