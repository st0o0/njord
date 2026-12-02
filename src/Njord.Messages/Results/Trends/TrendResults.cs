using Njord.Core;

namespace Njord.Messages.Results.Trends;

public enum ConfidenceTrendDirection
{
    Unknown = 0,
    Converging = 1,
    Stable = 2,
    Diverging = 3,
}

public enum PollenType
{
    Unknown = 0,
    Birch = 1,
    Grass = 2,
    Alder = 3,
    Mugwort = 4,
}

public enum PollenTrendDirection
{
    Unknown = 0,
    Stable = 1,
    Rising = 2,
    Falling = 3,
}

public sealed record ConfidenceTrendResult(Location Location, ConfidenceTrendDirection Direction, double Magnitude, double CurrentAvgStdDev, double PreviousAvgStdDev) : TrendFeatureResult(Location);

public sealed record PollenTrendResult(
    Location Location,
    PollenType? PeakType,
    DateTimeOffset? PeakTime,
    PollenTrendDirection? Birch,
    PollenTrendDirection? Grass,
    PollenTrendDirection? Alder,
    PollenTrendDirection? Mugwort) : TrendFeatureResult(Location);
