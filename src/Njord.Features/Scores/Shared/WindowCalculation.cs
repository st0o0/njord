namespace Njord.Features.Scores.Shared;

public static class WindowCalculation
{
    public static (DateTimeOffset Start, int Hours, double AverageScore)? BestWindow(
        IReadOnlyList<(DateTimeOffset Time, double Score)> hourly,
        int windowHours,
        Func<DateTimeOffset, bool>? daylightFilter = null)
    {
        if (hourly.Count == 0)
        {
            return null;
        }

        List<(DateTimeOffset Time, double Score)> filtered;
        if (daylightFilter is not null)
        {
            filtered = [.. hourly.Where(h => daylightFilter(h.Time))];
            if (filtered.Count == 0)
            {
                filtered = [.. hourly];
            }
        }
        else
        {
            filtered = [.. hourly];
        }

        var width = Math.Min(windowHours, filtered.Count);
        var bestAvg = double.MinValue;
        var bestStart = 0;

        var sum = 0.0;
        for (var i = 0; i < width; i++)
        {
            sum += filtered[i].Score;
        }

        bestAvg = sum / width;

        for (var i = width; i < filtered.Count; i++)
        {
            sum += filtered[i].Score - filtered[i - width].Score;
            var avg = sum / width;
            if (avg > bestAvg)
            {
                bestAvg = avg;
                bestStart = i - width + 1;
            }
        }

        return (filtered[bestStart].Time, width, Math.Round(bestAvg, 1));
    }
}
