using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Njord.Core.Configuration;
using Njord.Core.Domain;
using Njord.Features.Alerts.ClearSkyUv;
using Njord.Features.Alerts.CoastalFlood;
using Njord.Features.Alerts.CompoundHeatStress;
using Njord.Features.Alerts.Dust;
using Njord.Features.Alerts.FireRisk;
using Njord.Features.Alerts.FloodRain;
using Njord.Features.Alerts.FloodRisk;
using Njord.Features.Alerts.Fog;
using Njord.Features.Alerts.Frost;
using Njord.Features.Alerts.Heat;
using Njord.Features.Alerts.HeavyRain;
using Njord.Features.Alerts.Humidity;
using Njord.Features.Alerts.Ice;
using Njord.Features.Alerts.MigraineRisk;
using Njord.Features.Alerts.Pm25;
using Njord.Features.Alerts.Pollen;
using Njord.Features.Alerts.PollenBlast;
using Njord.Features.Alerts.PressureDrop;
using Njord.Features.Alerts.RainProbability;
using Njord.Features.Alerts.Shower;
using Njord.Features.Alerts.SmogRisk;
using Njord.Features.Alerts.Snow;
using Njord.Features.Alerts.Storm;
using Njord.Features.Alerts.SwimmingConditions;
using Njord.Features.Alerts.Thunderstorm;
using Njord.Features.Alerts.TropicalNight;
using Njord.Features.Alerts.Uv;
using Njord.Features.Alerts.Visibility;
using Njord.Features.Alerts.WetBulbDanger;
using Njord.Features.Alerts.WindChill;
using Njord.Features.Conditions.ApproachingFront;
using Njord.Features.Conditions.AtmosphericStability;
using Njord.Features.Conditions.CloudCeiling;
using Njord.Features.Conditions.CommuteSafety;
using Njord.Features.Conditions.ElevatedWind;
using Njord.Features.Conditions.Evapotranspiration;
using Njord.Features.Conditions.ExerciseAdvisory;
using Njord.Features.Conditions.FloodTimeline;
using Njord.Features.Conditions.FrostDepth;
using Njord.Features.Conditions.Gardening;
using Njord.Features.Conditions.GranularAqi;
using Njord.Features.Conditions.HeatPumpCop;
using Njord.Features.Conditions.InversionDetection;
using Njord.Features.Conditions.IrrigationNeed;
using Njord.Features.Conditions.NightVentilation;
using Njord.Features.Conditions.OceanCurrents;
using Njord.Features.Conditions.PollenTrend;
using Njord.Features.Conditions.RagweedPollen;
using Njord.Features.Conditions.SnowDepthWatch;
using Njord.Features.Conditions.SoilMoisture;
using Njord.Features.Conditions.SolarYield;
using Njord.Features.Conditions.SurfConditions;
using Njord.Features.Conditions.VentilationWindow;
using Njord.Features.Forecasts.EnsembleModelComparison;
using Njord.Features.Forecasts.ForecastModelComparison;
using Njord.Features.Forecasts.GrowingDegree;
using Njord.Features.Forecasts.SeasonalOutlook;
using Njord.Features.Observations.CarbonMonoxide;
using Njord.Features.Observations.DewPoint;
using Njord.Features.Observations.DischargeMean;
using Njord.Features.Observations.EuropeanAqi;
using Njord.Features.Observations.Evapotranspiration;
using Njord.Features.Observations.FloodDischarge;
using Njord.Features.Observations.NitrogenDioxide;
using Njord.Features.Observations.OceanCurrentVelocity;
using Njord.Features.Observations.Ozone;
using Njord.Features.Observations.Pm10;
using Njord.Features.Observations.Pm25;
using Njord.Features.Observations.ShortwaveRadiation;
using Njord.Features.Observations.SnowDepth;
using Njord.Features.Observations.SoilMoisture;
using Njord.Features.Observations.SoilTemperature;
using Njord.Features.Observations.SulphurDioxide;
using Njord.Features.Observations.UvIndex;
using Njord.Features.Observations.Visibility;
using Njord.Features.Observations.WaterTemperature;
using Njord.Features.Observations.WaveDirection;
using Njord.Features.Observations.WaveHeight;
using Njord.Features.Observations.WavePeriod;
using Njord.Features.Observations.WindGusts;
using Njord.Features.Scores.AllergySeverity;
using Njord.Features.Scores.AsthmaRisk;
using Njord.Features.Scores.Bbq;
using Njord.Features.Scores.ExerciseWindow;
using Njord.Features.Scores.GardenCare;
using Njord.Features.Scores.Laundry;
using Njord.Features.Scores.Outdoor;
using Njord.Features.Scores.OutdoorDay;
using Njord.Features.Scores.SleepQuality;
using Njord.Features.Scores.SprayWindow;
using Njord.Features.Trends.ConfidenceTrend;
using Njord.Features.Trends.ForecastStability;
using Njord.Features.Weather;
using Njord.Messages.Results;

namespace Njord.Features;

public static class ServiceCollectionExtensions
{
    private static void AddFeature<TRule, TConfig>(this IServiceCollection services)
        where TRule : class, IFeatureRule
        where TConfig : class, IConfigSection
    {
        services.AddNjordOptions<TConfig>();
        services.AddSingleton<IFeatureRule, TRule>();
    }

    private static void AddFeature<TRule, TConfig, TValidator>(this IServiceCollection services)
        where TRule : class, IFeatureRule
        where TConfig : class, IConfigSection
        where TValidator : class, IValidateOptions<TConfig>
    {
        services.AddNjordOptions<TConfig, TValidator>();
        services.AddSingleton<IFeatureRule, TRule>();
    }

    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        services.AddOptions<DomainRequirements>();
        services.AddSingleton<IOptionsFactory<DomainRequirements>, DomainRequirementsFactory>();

        // Alerts
        services.AddFeature<ClearSkyUvAlert, ClearSkyUvConfig, ClearSkyUvConfigValidator>();
        services.AddFeature<CoastalFloodAlert, CoastalFloodConfig, CoastalFloodConfigValidator>();
        services.AddFeature<CompoundHeatStressAlert, CompoundHeatStressConfig, CompoundHeatStressConfigValidator>();
        services.AddFeature<DustAlert, DustConfig, DustConfigValidator>();
        services.AddFeature<FireRiskAlert, FireRiskConfig, FireRiskConfigValidator>();
        services.AddFeature<FloodRainAlert, FloodRainConfig, FloodRainConfigValidator>();
        services.AddFeature<FloodRiskAlert, FloodRiskConfig, FloodRiskConfigValidator>();
        services.AddFeature<FogAlert, FogConfig, FogConfigValidator>();
        services.AddFeature<FrostAlert, FrostConfig, FrostConfigValidator>();
        services.AddFeature<HeatAlert, HeatConfig, HeatConfigValidator>();
        services.AddFeature<HeavyRainAlert, HeavyRainConfig, HeavyRainConfigValidator>();
        services.AddFeature<HumidityAlert, HumidityConfig, HumidityConfigValidator>();
        services.AddFeature<IceAlert, IceConfig, IceConfigValidator>();
        services.AddFeature<MigraineRiskAlert, MigraineRiskConfig, MigraineRiskConfigValidator>();
        services.AddFeature<Pm25Alert, Pm25Config, Pm25ConfigValidator>();
        services.AddFeature<PollenAlert, PollenConfig, PollenConfigValidator>();
        services.AddFeature<PollenBlastAlert, PollenBlastConfig, PollenBlastConfigValidator>();
        services.AddFeature<PressureDropAlert, PressureDropConfig, PressureDropConfigValidator>();
        services.AddFeature<RainProbabilityAlert, RainProbabilityConfig, RainProbabilityConfigValidator>();
        services.AddFeature<ShowerAlert, ShowerConfig, ShowerConfigValidator>();
        services.AddFeature<SmogRiskAlert, SmogRiskConfig, SmogRiskConfigValidator>();
        services.AddFeature<SnowAlert, SnowConfig, SnowConfigValidator>();
        services.AddFeature<StormAlert, StormConfig, StormConfigValidator>();
        services.AddFeature<SwimmingConditionsAlert, SwimmingConditionsConfig, SwimmingConditionsConfigValidator>();
        services.AddFeature<ThunderstormAlert, ThunderstormConfig, ThunderstormConfigValidator>();
        services.AddFeature<TropicalNightAlert, TropicalNightConfig, TropicalNightConfigValidator>();
        services.AddFeature<UvAlert, UvConfig, UvConfigValidator>();
        services.AddFeature<VisibilityAlert, VisibilityConfig, VisibilityConfigValidator>();
        services.AddFeature<WetBulbDangerAlert, WetBulbDangerConfig, WetBulbDangerConfigValidator>();
        services.AddFeature<WindChillAlert, WindChillConfig, WindChillConfigValidator>();

        // Scores
        services.AddFeature<AllergySeverityScore, AllergySeverityConfig, AllergySeverityConfigValidator>();
        services.AddFeature<AsthmaRiskScore, AsthmaRiskConfig, AsthmaRiskConfigValidator>();
        services.AddFeature<BbqScore, BbqConfig, BbqConfigValidator>();
        services.AddFeature<LaundryScore, LaundryConfig, LaundryConfigValidator>();
        services.AddFeature<ExerciseWindowScore, ExerciseWindowConfig>();
        services.AddFeature<GardenCareScore, GardenCareConfig>();
        services.AddFeature<OutdoorDayScore, OutdoorDayConfig>();
        services.AddFeature<OutdoorScore, OutdoorConfig, OutdoorConfigValidator>();
        services.AddFeature<SleepQualityScore, SleepQualityConfig, SleepQualityConfigValidator>();

        // Conditions
        services.AddFeature<ApproachingFront, ApproachingFrontConfig, ApproachingFrontConfigValidator>();
        services.AddFeature<AtmosphericStabilityCondition, AtmosphericStabilityConfig>();
        services.AddFeature<CloudCeilingCondition, CloudCeilingConfig>();
        services.AddFeature<CommuteSafety, CommuteSafetyConfig>();
        services.AddFeature<ElevatedWind, ElevatedWindConfig>();
        services.AddFeature<Evapotranspiration, EvapotranspirationConfig, EvapotranspirationConfigValidator>();
        services.AddFeature<ExerciseAdvisory, ExerciseAdvisoryConfig, ExerciseAdvisoryConfigValidator>();
        services.AddFeature<FloodTimeline, FloodTimelineConfig>();
        services.AddFeature<FrostDepthCondition, FrostDepthConfig, FrostDepthConfigValidator>();
        services.AddFeature<Gardening, GardeningConfig>();
        services.AddFeature<GranularAqi, GranularAqiConfig>();
        services.AddFeature<HeatPumpCopCondition, HeatPumpCopConfig, HeatPumpCopConfigValidator>();
        services.AddFeature<InversionDetectionCondition, InversionDetectionConfig>();
        services.AddFeature<IrrigationNeedCondition, IrrigationNeedConfig, IrrigationNeedConfigValidator>();
        services.AddFeature<NightVentilation, NightVentilationConfig>();
        services.AddFeature<OceanCurrents, OceanCurrentsConfig, OceanCurrentsConfigValidator>();
        services.AddFeature<PollenTrend, PollenTrendConfig>();
        services.AddFeature<RagweedPollen, RagweedPollenConfig>();
        services.AddFeature<SnowDepthWatch, SnowDepthWatchConfig, SnowDepthWatchConfigValidator>();
        services.AddFeature<SoilMoisture, SoilMoistureConfig, SoilMoistureConfigValidator>();
        services.AddFeature<SolarYield, SolarYieldConfig, SolarYieldConfigValidator>();
        services.AddFeature<SprayWindowScore, SprayWindowConfig, SprayWindowConfigValidator>();
        services.AddFeature<SurfConditions, SurfConditionsConfig, SurfConditionsConfigValidator>();
        services.AddFeature<VentilationWindow, VentilationWindowConfig>();

        // Trends
        services.AddFeature<ConfidenceTrend, ConfidenceTrendConfig>();
        services.AddFeature<ForecastStability, ForecastStabilityConfig>();

        // Forecasts
        services.AddFeature<EnsembleModelComparison, EnsembleModelComparisonConfig>();
        services.AddFeature<ForecastModelComparison, ForecastModelComparisonConfig>();
        services.AddFeature<GrowingDegree, GrowingDegreeConfig, GrowingDegreeConfigValidator>();
        services.AddFeature<SeasonalOutlook, SeasonalOutlookConfig>();

        // Weather
        services.AddFeature<WeatherRule, WeatherConfig>();

        // Observations
        services.AddFeature<Pm25Observation, Pm25ObservationConfig>();
        services.AddFeature<Pm10Observation, Pm10ObservationConfig>();
        services.AddFeature<OzoneObservation, OzoneObservationConfig>();
        services.AddFeature<NitrogenDioxideObservation, NitrogenDioxideObservationConfig>();
        services.AddFeature<EuropeanAqiObservation, EuropeanAqiObservationConfig>();
        services.AddFeature<CarbonMonoxideObservation, CarbonMonoxideObservationConfig>();
        services.AddFeature<SulphurDioxideObservation, SulphurDioxideObservationConfig>();
        services.AddFeature<WaveHeightObservation, WaveHeightObservationConfig>();
        services.AddFeature<WaterTemperatureObservation, WaterTemperatureObservationConfig>();
        services.AddFeature<WavePeriodObservation, WavePeriodObservationConfig>();
        services.AddFeature<WaveDirectionObservation, WaveDirectionObservationConfig>();
        services.AddFeature<OceanCurrentVelocityObservation, OceanCurrentVelocityObservationConfig>();
        services.AddFeature<FloodDischargeObservation, FloodDischargeObservationConfig>();
        services.AddFeature<DischargeMeanObservation, DischargeMeanObservationConfig>();
        services.AddFeature<UvIndexObservation, UvIndexObservationConfig>();
        services.AddFeature<DewPointObservation, DewPointObservationConfig>();
        services.AddFeature<WindGustsObservation, WindGustsObservationConfig>();
        services.AddFeature<SoilTemperatureObservation, SoilTemperatureObservationConfig>();
        services.AddFeature<SoilMoistureObservation, SoilMoistureObservationConfig>();
        services.AddFeature<SnowDepthObservation, SnowDepthObservationConfig>();
        services.AddFeature<EvapotranspirationObservation, EvapotranspirationObservationConfig>();
        services.AddFeature<ShortwaveRadiationObservation, ShortwaveRadiationObservationConfig>();
        services.AddFeature<VisibilityObservation, VisibilityObservationConfig>();

        return services;
    }
}
