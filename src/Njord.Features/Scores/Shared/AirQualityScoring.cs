namespace Njord.Features.Scores.Shared;

public static class AirQualityScoring
{
    public static double AirQualityScore(double? pm25, double? pollenIndex)
    {
        var pm = pm25 switch
        {
            null => 0.5,
            <= 10.0 => 1.0,
            <= 25.0 => 0.7,
            <= 50.0 => 0.4,
            _ => 0.1,
        };

        var pollen = pollenIndex switch
        {
            null => 0.5,
            <= 1.0 => 1.0,
            <= 3.0 => 0.7,
            <= 5.0 => 0.4,
            _ => 0.1,
        };

        return pm * 0.6 + pollen * 0.4;
    }
}
