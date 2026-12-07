using Njord.Features.Scores.Shared;

namespace Njord.Features.Tests.Scores.Shared;

public sealed class WindowCalculationTests
{
    private static readonly DateTimeOffset _base = new(2026, 7, 15, 6, 0, 0, TimeSpan.Zero);

    private static (DateTimeOffset, double) H(int offset, double score) => (_base.AddHours(offset), score);

    [Fact]
    public void Empty_input_returns_null()
    {
        Assert.Null(WindowCalculation.BestWindow([], 4));
    }

    [Fact]
    public void Clear_best_window_in_middle()
    {
        var hourly = new[] { H(0, 30), H(1, 40), H(2, 80), H(3, 90), H(4, 85), H(5, 70), H(6, 50), H(7, 30) };

        var result = WindowCalculation.BestWindow(hourly, 3);

        Assert.NotNull(result);
        Assert.Equal(_base.AddHours(2), result.Value.Start);
        Assert.Equal(3, result.Value.Hours);
        Assert.Equal(85.0, result.Value.AverageScore);
    }

    [Fact]
    public void Uniform_scores_pick_first_window()
    {
        var hourly = new[] { H(0, 60), H(1, 60), H(2, 60), H(3, 60), H(4, 60) };

        var result = WindowCalculation.BestWindow(hourly, 3);

        Assert.NotNull(result);
        Assert.Equal(_base, result.Value.Start);
        Assert.Equal(3, result.Value.Hours);
        Assert.Equal(60.0, result.Value.AverageScore);
    }

    [Fact]
    public void Fewer_hours_than_window_uses_all()
    {
        var hourly = new[] { H(0, 70), H(1, 80) };

        var result = WindowCalculation.BestWindow(hourly, 4);

        Assert.NotNull(result);
        Assert.Equal(2, result.Value.Hours);
        Assert.Equal(75.0, result.Value.AverageScore);
    }

    [Fact]
    public void Daylight_filter_restricts_hours()
    {
        var hourly = new[]
        {
            H(0, 90), H(1, 90), H(2, 90),
            H(3, 70), H(4, 80), H(5, 85),
        };

        var result = WindowCalculation.BestWindow(hourly, 3, t => t.Hour >= 9);

        Assert.NotNull(result);
        Assert.Equal(_base.AddHours(3), result.Value.Start);
        Assert.Equal(3, result.Value.Hours);
    }

    [Fact]
    public void Daylight_filter_fallback_when_all_night()
    {
        var hourly = new[] { H(0, 50), H(1, 60), H(2, 55) };

        var result = WindowCalculation.BestWindow(hourly, 2, _ => false);

        Assert.NotNull(result);
        Assert.Equal(2, result.Value.Hours);
    }
}
