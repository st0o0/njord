using System.Collections.Immutable;
using Njord.Core;

namespace Njord.Messages.Results.Conditions;

public enum CommuteLevel
{
    Unknown = 0,
    Safe = 1,
    Caution = 2,
    Dangerous = 3,
}

public enum CommuteHazard
{
    Unknown = 0,
    Ice = 1,
    Fog = 2,
    HeavyRain = 3,
    StrongWind = 4,
}

public enum ExerciseLevel
{
    Unknown = 0,
    Safe = 1,
    Caution = 2,
    Avoid = 3,
}

public enum ExerciseFactor
{
    Unknown = 0,
    Pm25 = 1,
    Ozone = 2,
    Temperature = 3,
    Humidity = 4,
    Uv = 5,
}

public enum GardeningAdvice
{
    Unknown = 0,
    Plant = 1,
    Hold = 2,
}

public enum FloodStatus
{
    Unknown = 0,
    Normal = 1,
    AboveWarning = 2,
}

public enum HeatPumpRecommendation
{
    Unknown = 0,
    Ideal = 1,
    Normal = 2,
    Inefficient = 3,
    Avoid = 4,
}

public enum BatteryStrategy
{
    Unknown = 0,
    FeedIn = 1,
    ChargeBattery = 2,
    Conserve = 3,
    Normal = 4,
}

public enum IrrigationAdvice
{
    Unknown = 0,
    Water = 1,
    Skip = 2,
    Reduce = 3,
    SoilWet = 4,
}

public enum FrostDepthRisk
{
    Unknown = 0,
    None = 1,
    Surface = 2,
    Shallow = 3,
    Moderate = 4,
    Deep = 5,
}

public enum InversionStrength
{
    Unknown = 0,
    None = 1,
    Mild = 2,
    Strong = 3,
    Extreme = 4,
}

public enum InversionType
{
    Unknown = 0,
    Radiation = 1,
    Subsidence = 2,
    Frontal = 3,
}

public enum StabilityClass
{
    Unknown = 0,
    Stable = 1,
    Marginal = 2,
    Capped = 3,
    Unstable = 4,
    Explosive = 5,
}

public enum CeilingCategory
{
    Unknown = 0,
    VeryLow = 1,
    Low = 2,
    Moderate = 3,
    High = 4,
    VeryHigh = 5,
    Unlimited = 6,
}

public sealed record CommuteSafetyResult(Location Location, CommuteLevel Level, ImmutableArray<CommuteHazard> Hazards) : ConditionFeatureResult(Location);

public sealed record VentilationWindowResult(Location Location, DateTimeOffset BestStart, DateTimeOffset BestEnd) : ConditionFeatureResult(Location);

public sealed record NightVentilationResult(Location Location, DateTimeOffset OpenAt, DateTimeOffset CloseAt, double LowTemperature, double TomorrowPeak) : ConditionFeatureResult(Location);

public sealed record ExerciseAdvisoryResult(Location Location, ExerciseLevel Level, ImmutableArray<ExerciseFactor> Reasons, DateTimeOffset BestWindow) : ConditionFeatureResult(Location);

public sealed record GardeningResult(Location Location, GardeningAdvice Advice, bool PlantingSafe, bool WateringNeeded, bool FrostRisk) : ConditionFeatureResult(Location);

public sealed record FloodTimelineResult(Location Location, FloodStatus Status, DateTimeOffset PeakTime, double PeakDischarge, int DaysAboveWarning) : ConditionFeatureResult(Location);

public sealed record HeatPumpCopConditionResult(Location Location, double Cop, HeatPumpRecommendation Recommendation, double BestCop, int BestHour) : ConditionFeatureResult(Location);

public sealed record SolarBatteryStrategyConditionResult(Location Location, BatteryStrategy Strategy, double TodayKwh, double TomorrowKwhEstimate) : ConditionFeatureResult(Location);

public sealed record IrrigationNeedConditionResult(Location Location, IrrigationAdvice Advice, double SoilMoisturePercent, double RainExpectedMm, double EtMm) : ConditionFeatureResult(Location);

public sealed record FrostDepthConditionResult(Location Location, double DepthCm, FrostDepthRisk Risk, double SnowInsulationCm, double SoilTemperatureC) : ConditionFeatureResult(Location);

public sealed record InversionDetectionConditionResult(Location Location, InversionStrength Strength, InversionType? InversionType, double TemperatureDifferenceC, double BoundaryLayerHeightM) : ConditionFeatureResult(Location);

public sealed record AtmosphericStabilityConditionResult(Location Location, StabilityClass StabilityClass, double CapeJPerKg, double CinJPerKg, double LiftedIndex) : ConditionFeatureResult(Location);

public sealed record CloudCeilingConditionResult(Location Location, CeilingCategory CeilingCategory, int EstimatedCeilingM, int CloudCoverLowPercent, int CloudCoverMidPercent, int CloudCoverHighPercent) : ConditionFeatureResult(Location);

public sealed record SolarYieldResult(Location Location, double KwhPerKwp, int PeakHour) : ConditionFeatureResult(Location);

public sealed record ApproachingFrontResult(Location Location, double EstimatedInHours, double PressureDrop, double TemperatureDrop) : ConditionFeatureResult(Location);

public enum SnowDepthLevel { Unknown = 0, None = 1, Light = 2, Moderate = 3, Heavy = 4, Extreme = 5 }

public sealed record SnowDepthWatchResult(Location Location, SnowDepthLevel Level, double DepthCm) : ConditionFeatureResult(Location);

public enum SoilMoistureLevel { Unknown = 0, Dry = 1, Optimal = 2, Wet = 3 }

public sealed record SoilMoistureResult(Location Location, SoilMoistureLevel Level, double Moisture) : ConditionFeatureResult(Location);

public enum EvapotranspirationLevel { Unknown = 0, Low = 1, Moderate = 2, High = 3 }

public sealed record EvapotranspirationResult(Location Location, EvapotranspirationLevel Level, double DailyMm) : ConditionFeatureResult(Location);

public sealed record RagweedPollenResult(Location Location, double PeakValue) : ConditionFeatureResult(Location);

public sealed record GranularAqiResult(Location Location, double? Pm25Aqi, double? Pm10Aqi, double? No2Aqi, double? OzoneAqi, double? So2Aqi) : ConditionFeatureResult(Location);

public enum CurrentStrength { Unknown = 0, Weak = 1, Moderate = 2, Strong = 3, VeryStrong = 4 }

public sealed record OceanCurrentsResult(Location Location, CurrentStrength Strength, double PeakVelocityKmh, double? Direction) : ConditionFeatureResult(Location);

public sealed record ElevatedWindResult(Location Location, double Speed80M, double Direction80M, double? Speed120M, double? Direction120M) : ConditionFeatureResult(Location);
