using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Alerts.Shared;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Alerts;
using Njord.Messages.Stream;

namespace Njord.Features.Alerts.TropicalNight;

public sealed class TropicalNightAlert(IOptions<TropicalNightConfig> config) : FeatureRule<ForecastEnsembleInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Alert,
        FeatureCategory.Forecast,
        Name: "TropicalNight",
        new DomainRequirements(Forecast: ForecastParams.Temperature | ForecastParams.IsDay, Ensemble: EnsembleParams.TemperatureSpread),
        EntityMetadata: new EntityMetadata(EntityPlatform.BinarySensor, DeviceClass: "safety"));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastEnsembleInput? Project(LocationForecast forecast) =>
        forecast is { Forecast: { } w, Ensemble: { } e } ? new ForecastEnsembleInput(w, e) : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastEnsembleInput> ctx)
    {
        var thresholds = config.Value.Thresholds.ToSeverity(ScanDirection.Max);
        var night = ctx.Current.Forecast.NextHoursInclusive(ctx.Now, config.Value.WindowHours).Where(p => p is { IsDay: <= 0.5, Temperature: not null }).ToList();
        if (night.Count == 0)
        {
            return null;
        }

        if (night.MinBy(p => p.Temperature) is not { Temperature: { } nightLow } coldest)
        {
            return null;
        }

        var hoursAbove = night.Count(p => p.Temperature is { } temp && thresholds.CrossesAdvisory(temp, strict: true));
        var (severity, effectiveThreshold) = thresholds.Classify(nightLow, strict: true);
        if (severity == AlertSeverity.None)
        {
            return null;
        }

        var rounded = Math.Round(nightLow, 1);
        var spread = ctx.Current.Ensemble?.Points.SpreadAt(coldest.ValidFrom);
        var spreadLevel = ConfidenceThresholds.Default.LevelFor(spread?.TemperatureSpread);
        var level = CombinedConfidence.Compute(spreadLevel, ctx.EffectiveStability.Get(ForecastParams.Temperature).Signal);
        return new TropicalNightAlertResult(
            ctx.Location, severity, level.ToConfidence(), rounded, effectiveThreshold,
            PeakValue: null, HoursUntil: night[0].HoursFrom(ctx.Now), DurationHours: null, Level: level,
            NightMinimum: rounded, HoursAbove20: hoursAbove);
    }
}
