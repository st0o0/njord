using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Alerts;
using Njord.Messages.Stream;

namespace Njord.Features.Alerts.Fog;

public sealed class FogAlert(IOptions<FogConfig> config) : FeatureRule<ForecastEnsembleInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Alert,
        FeatureCategory.Forecast,
        Name: "Fog",
        new DomainRequirements(
            Forecast: ForecastParams.Temperature | ForecastParams.DewPoint | ForecastParams.WindSpeed | ForecastParams.Humidity,
            OptionalEnsemble: EnsembleParams.TemperatureSpread),
        EntityMetadata: new EntityMetadata(EntityPlatform.BinarySensor, DeviceClass: "safety"));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastEnsembleInput? Project(LocationForecast forecast) =>
        forecast.Forecast is { } f ? new ForecastEnsembleInput(f, forecast.Ensemble) : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastEnsembleInput> ctx)
    {
        var fogPoints = ctx.Current.Forecast.NextHoursInclusive(ctx.Now, config.Value.WindowHours)
            .Where(p => p.Temperature - p.DewPoint < 2.0 && p is { WindSpeed: < 3.0, Humidity: > 90.0 })
            .ToList();
        var fogHours = fogPoints.Count;
        var severity = fogHours switch
        {
            >= 1 when fogHours >= config.Value.PersistentHours => AlertSeverity.Orange,
            >= 1 => AlertSeverity.Yellow,
            _ => AlertSeverity.None,
        };

        if (severity == AlertSeverity.None)
        {
            return null;
        }

        var first = fogPoints[0];
        var spread = ctx.Current.Ensemble?.Points.SpreadAt(first.ValidFrom);
        var spreadLevel = ConfidenceThresholds.Default.LevelFor(spread?.TemperatureSpread);
        var stabilitySignal = ctx.EffectiveStability.Get(ForecastParams.Temperature).Signal;
        var level = CombinedConfidence.Compute(spreadLevel, stabilitySignal);
        return new FogAlertResult(
            ctx.Location, severity, level.ToConfidence(), fogHours, 1,
            PeakValue: null, HoursUntil: first.HoursFrom(ctx.Now), DurationHours: fogHours, Level: level,
            FogHours: fogHours);
    }
}
