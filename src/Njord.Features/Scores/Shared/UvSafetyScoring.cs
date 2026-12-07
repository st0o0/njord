namespace Njord.Features.Scores.Shared;

public static class UvSafetyScoring
{
    public static double UvSafetyScore(double? uvIndex) => uvIndex switch
    {
        null => 0.5,
        <= 2.0 => 1.0,
        <= 5.0 => 0.8,
        <= 7.0 => 0.5,
        <= 10.0 => 0.3,
        _ => 0.1,
    };
}
