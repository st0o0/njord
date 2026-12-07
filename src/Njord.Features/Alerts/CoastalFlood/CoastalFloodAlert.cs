using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Core.Marine;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Alerts;
using Njord.Messages.Stream;

namespace Njord.Features.Alerts.CoastalFlood;

public sealed class CoastalFloodAlert(IOptions<CoastalFloodConfig> config) : FeatureRule<MarineForecastEnsembleInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Alert,
        FeatureCategory.Marine,
        Name: "CoastalFlood",
        new DomainRequirements(
            Marine: MarineParams.SeaLevelHeight | MarineParams.WaveHeight,
            Forecast: ForecastParams.WindSpeed,
            Ensemble: EnsembleParams.TemperatureSpread,
            OptionalMarine: MarineParams.WaveDirection,
            OptionalForecast: ForecastParams.WindDirection),
        EntityMetadata: new EntityMetadata(EntityPlatform.BinarySensor, DeviceClass: "safety"));

    public override bool Enabled => config.Value.Enabled;

    protected override MarineForecastEnsembleInput? Project(LocationForecast forecast) =>
        forecast is { Marine: { } m, Forecast: { } w, Ensemble: { } e } ? new MarineForecastEnsembleInput(m, w, e) : null;

    protected override PipelineEvent? Evaluate(FeatureContext<MarineForecastEnsembleInput> ctx)
    {
        var cfg = config.Value;
        var marine = ctx.Current.Marine.NextHoursInclusive(ctx.Now);
        var weather = ctx.Current.Forecast.NextHoursInclusive(ctx.Now);

        double? maxSeaLevel = null;
        double? maxWaveHeight = null;
        DateTimeOffset? peakTime = null;

        foreach (var p in marine)
        {
            if (p.SeaLevelHeight is { } sl && (maxSeaLevel is null || sl > maxSeaLevel))
            {
                maxSeaLevel = sl;
                peakTime = p.ValidFrom;
            }

            if (p.WaveHeight is { } wh && (maxWaveHeight is null || wh > maxWaveHeight))
            {
                maxWaveHeight = wh;
            }
        }

        if (maxSeaLevel is null || maxSeaLevel < cfg.SeaLevelThresholdM)
        {
            return null;
        }

        var hasHighWaves = maxWaveHeight >= cfg.WaveHeightThresholdM;
        var hasStrongWind = weather.Any(p => p.WindSpeed >= cfg.WindSpeedThreshold);

        var factors = (hasHighWaves ? 1 : 0) + (hasStrongWind ? 1 : 0);
        var severity = (maxSeaLevel.Value, factors) switch
        {
            _ when maxSeaLevel.Value >= cfg.RedSeaLevelM && factors >= cfg.RedMinFactors => AlertSeverity.Red,
            _ when maxSeaLevel.Value >= cfg.OrangeSeaLevelM => AlertSeverity.Orange,
            _ when factors >= 2 => AlertSeverity.Orange,
            _ => AlertSeverity.Yellow,
        };

        var spread = peakTime.HasValue ? ctx.Current.Ensemble?.Points.SpreadAt(peakTime.Value) : null;
        var spreadLevel = ConfidenceThresholds.Default.LevelFor(spread?.TemperatureSpread);
        var level = CombinedConfidence.Compute(spreadLevel, ctx.EffectiveStability.Get(ForecastParams.Pressure).Signal);
        return new CoastalFloodAlertResult(
            ctx.Location, severity, level.ToConfidence(),
            Math.Round(maxSeaLevel.Value, 2), cfg.SeaLevelThresholdM,
            PeakValue: maxWaveHeight.HasValue ? Math.Round(maxWaveHeight.Value, 1) : null,
            HoursUntil: peakTime.HasValue ? (int?)Math.Max(0, (int)(peakTime.Value - ctx.Now).TotalHours) : null,
            DurationHours: null, Level: level,
            SeaLevelDeviation: Math.Round(maxSeaLevel.Value, 2),
            MaxWaveHeight: maxWaveHeight.HasValue ? Math.Round(maxWaveHeight.Value, 1) : null);
    }
}
