using Njord.Core.Forecast;

namespace Njord.Core.Domain;

public static class ForecastQueries
{
    public static T? ValueAt<T>(DomainForecast<T> forecast, DateTimeOffset time)
        where T : class, IHasValidTime
    {
        var span = forecast.Resolution.ToTimeSpan();
        foreach (var point in forecast.Points)
        {
            if (point.ValidFrom <= time && time < point.ValidFrom + span)
            {
                return point;
            }
        }

        return null;
    }

    public static IEnumerable<T> Window<T>(DomainForecast<T> forecast, DateTimeOffset from, DateTimeOffset to)
        where T : IHasValidTime
    {
        foreach (var point in forecast.Points)
        {
            if (point.ValidFrom >= from && point.ValidFrom <= to)
            {
                yield return point;
            }
        }
    }

    public static IReadOnlyList<T> Upcoming<T>(DomainForecast<T> forecast, DateTimeOffset now, int hours)
        where T : IHasValidTime
    {
        var start = now.HourStart();
        var end = start.AddHours(hours);
        return [.. forecast.Points.Where(point => point.ValidFrom >= start && point.ValidFrom < end)];
    }

    public static T? Nearest<T>(DomainForecast<T> forecast, DateTimeOffset time, TimeSpan maxGap)
        where T : class, IHasValidTime
    {
        T? best = null;
        var bestGap = TimeSpan.MaxValue;
        foreach (var point in forecast.Points)
        {
            var gap = (point.ValidFrom - time).Duration();
            if (gap <= maxGap && gap < bestGap)
            {
                best = point;
                bestGap = gap;
            }
        }

        return best;
    }

    public static IReadOnlyList<(T1 First, T2 Second)> Correlate<T1, T2>(
        DomainForecast<T1> first,
        DomainForecast<T2> second)
        where T1 : IHasValidTime
        where T2 : IHasValidTime
    {
        var firstSpan = first.Resolution.ToTimeSpan();
        var secondSpan = second.Resolution.ToTimeSpan();
        var result = new List<(T1, T2)>();
        var secondPoints = second.Points;
        var j = 0;

        foreach (var a in first.Points)
        {
            var aEnd = a.ValidFrom + firstSpan;
            while (j < secondPoints.Length && secondPoints[j].ValidFrom + secondSpan <= a.ValidFrom)
            {
                j++;
            }

            for (var k = j; k < secondPoints.Length; k++)
            {
                var b = secondPoints[k];
                if (b.ValidFrom >= aEnd)
                {
                    break;
                }

                result.Add((a, b));
            }
        }

        return result;
    }
}
