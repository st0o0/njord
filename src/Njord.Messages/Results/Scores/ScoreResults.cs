using Njord.Core;
using Njord.Messages.Alerts;

namespace Njord.Messages.Results.Scores;

public sealed record BbqScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record SprayWindowScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record LaundryScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record AllergySeverityScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record SleepQualityScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record AsthmaRiskScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record OutdoorScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record SurfConditionsResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record GardenCareScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record OutdoorDayScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);

public sealed record ExerciseWindowScoreResult(
    Location Location, int Score, DateTimeOffset BestStart, int BestHours,
    ConfidenceLevel Level, double Confidence)
    : ScoreFeatureResult(Location, Score, BestStart, BestHours, Level, Confidence);
