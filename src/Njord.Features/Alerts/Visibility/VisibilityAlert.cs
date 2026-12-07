using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Alerts.Shared;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Alerts;
using Njord.Messages.Stream;

namespace Njord.Features.Alerts.Visibility;

public sealed class VisibilityAlert(IOptions<VisibilityConfig> config) : FeatureRule<ForecastEnsembleInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Alert,
        FeatureCategory.Forecast,
        Name: "Visibility",
        new DomainRequirements(
            Forecast: ForecastParams.Visibility,
            OptionalEnsemble: EnsembleParams.TemperatureSpread),
        EntityMetadata: new EntityMetadata(EntityPlatform.BinarySensor, DeviceClass: "safety"));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastEnsembleInput? Project(LocationForecast forecast) =>
        forecast.Forecast is { } f ? new ForecastEnsembleInput(f, forecast.Ensemble) : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastEnsembleInput> ctx)
    {
        var thresholds = config.Value.Thresholds.ToSeverity(ScanDirection.Min);
        var window = ctx.Current.Forecast.NextHoursInclusive(ctx.Now, config.Value.WindowHours);
        if (window.LowestBy(p => p.Visibility) is not { Visibility: { } low } lowest)
        {
            return null;
        }

        var hoursBelow = window.Count(p => p.Visibility is { } v && thresholds.CrossesAdvisory(v, strict: true));
        var (severity, effectiveThreshold) = thresholds.Classify(low, strict: true);
        if (severity == AlertSeverity.None)
        {
            return null;
        }

        var rounded = Math.Round(low, 0);
        var spread = ctx.Current.Ensemble?.Points.SpreadAt(lowest.ValidFrom);
        var spreadLevel = ConfidenceThresholds.Default.LevelFor(spread?.TemperatureSpread);
        var stabilitySignal = ctx.EffectiveStability.Get(ForecastParams.Visibility).Signal;
        var level = CombinedConfidence.Compute(spreadLevel, stabilitySignal);
        return new VisibilityAlertResult(
            ctx.Location, severity, level.ToConfidence(), rounded, effectiveThreshold,
            PeakValue: null, HoursUntil: lowest.HoursFrom(ctx.Now), DurationHours: null, Level: level,
            MinVisibility: rounded, HoursBelow1000M: hoursBelow);
    }
}
