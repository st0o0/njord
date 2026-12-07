namespace Njord.Features.Scores.Shared;

public static class ComfortScoring
{
    public static double ComfortScore(double temperature, double humidity, double windSpeed)
    {
        var temp = temperature switch
        {
            >= 18.0 and <= 24.0 => 1.0,
            >= 15.0 and < 18.0 or > 24.0 and <= 28.0 => 0.7,
            >= 10.0 and < 15.0 or > 28.0 and <= 33.0 => 0.4,
            _ => 0.1,
        };

        var humid = humidity switch
        {
            >= 30.0 and <= 60.0 => 1.0,
            >= 20.0 and < 30.0 or > 60.0 and <= 75.0 => 0.7,
            _ => 0.3,
        };

        var wind = WindComfortScore(windSpeed);
        return temp * 0.5 + humid * 0.3 + wind * 0.2;
    }

    public static double PrecipitationRiskScore(double precipitation, double? probability)
    {
        if (precipitation <= 0.0 && probability is null or <= 10.0)
        {
            return 1.0;
        }

        if (precipitation <= 0.5 && probability is null or <= 30.0)
        {
            return 0.7;
        }

        if (precipitation <= 2.0 && probability is null or <= 60.0)
        {
            return 0.4;
        }

        return 0.1;
    }

    public static double WindComfortScore(double windSpeed) => windSpeed switch
    {
        <= 3.0 => 1.0,
        <= 6.0 => 0.7,
        <= 10.0 => 0.4,
        _ => 0.1,
    };
}
