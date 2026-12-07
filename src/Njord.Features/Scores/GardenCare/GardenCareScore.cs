using Microsoft.Extensions.Options;
using Njord.Core.AirQuality;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Features.Scores.Shared;
using Njord.Messages.Alerts;
using Njord.Messages.Results;
using Njord.Messages.Results.Scores;
using Njord.Messages.Stream;

namespace Njord.Features.Scores.GardenCare;

public sealed class GardenCareScore(IOptions<GardenCareConfig> config) : FeatureRule<ForecastAqEnsembleInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Score,
        FeatureCategory.Lifestyle,
        Name: "GardenCare",
        new DomainRequirements(
            Forecast: ForecastParams.Temperature | ForecastParams.Humidity | ForecastParams.WindSpeed
                | ForecastParams.Precipitation | ForecastParams.SoilMoisture0To1Cm | ForecastParams.Evapotranspiration,
            AirQuality: AirQualityParams.Pm25,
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
        var weatherHours = ctx.Current.Forecast.NextHours(ctx.Now);
        var aqHours = ctx.Current.AirQuality.NextHours(ctx.Now);
        if (weatherHours.Count == 0)
        {
            return null;
        }

        var pm25ByTime = new Dictionary<DateTimeOffset, double>();
        foreach (var point in aqHours)
        {
            if (point.Pm25 is { } pm)
            {
                pm25ByTime[point.ValidFrom] = pm;
            }
        }

        var hourlyScores = new List<(DateTimeOffset Time, double Score)>(weatherHours.Count);
        foreach (var point in weatherHours)
        {
            var score = ScoreHour(point, pm25ByTime.GetValueOrDefault(point.ValidFrom, -1));
            hourlyScores.Add((point.ValidFrom, score));
        }

        var window = WindowCalculation.BestWindow(hourlyScores, cfg.WindowHours);
        if (window is not { } w)
        {
            return null;
        }

        var totalScore = (int)Math.Round(w.AverageScore);
        var stabilitySignal = ctx.EffectiveStability.Get(ForecastParams.Temperature).Signal;
        var level = CombinedConfidence.Compute(ConfidenceLevel.Unknown, stabilitySignal);
        return new GardenCareScoreResult(ctx.Location, totalScore, w.Start, w.Hours, level, level.ToConfidence());
    }

    internal static double ScoreHour(ForecastPoint point, double pm25)
    {
        if (point is not { Temperature: { } temp, Humidity: { } humid, WindSpeed: { } wind, Precipitation: { } precip })
        {
            return 0.0;
        }

        var soil = SoilScore(point.SoilMoisture0To1Cm, point.Evapotranspiration);
        var weather = ComfortScoring.PrecipitationRiskScore(precip, point.PrecipitationProbability) * 0.5
            + ComfortScoring.WindComfortScore(wind) * 0.5;
        var temperature = PlantTemperatureScore(temp);
        var air = pm25 >= 0 ? AirQualityScoring.AirQualityScore(pm25, null) : 0.5;

        return 100.0 * (soil * 0.3 + weather * 0.3 + temperature * 0.2 + air * 0.2);
    }

    private static double PlantTemperatureScore(double temp) => temp switch
    {
        >= 10.0 and <= 25.0 => 1.0,
        >= 5.0 and < 10.0 or > 25.0 and <= 30.0 => 0.6,
        >= 0.0 and < 5.0 or > 30.0 and <= 35.0 => 0.3,
        _ => 0.1,
    };

    private static double SoilScore(double? moisture, double? evapotranspiration)
    {
        var moistureScore = moisture switch
        {
            null => 0.5,
            >= 0.1 and <= 0.3 => 1.0,
            >= 0.05 and < 0.1 or > 0.3 and <= 0.5 => 0.6,
            _ => 0.2,
        };

        var etBonus = evapotranspiration switch
        {
            null => 0.0,
            <= 0.2 => 0.1,
            _ => 0.0,
        };

        return Math.Min(moistureScore + etBonus, 1.0);
    }
}
