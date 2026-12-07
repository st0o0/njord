using Njord.Features.Scores.Shared;

namespace Njord.Features.Tests.Scores.Shared;

public sealed class UvSafetyScoringTests
{
    [Fact]
    public void Low_uv_returns_max()
    {
        Assert.Equal(1.0, UvSafetyScoring.UvSafetyScore(1.0));
    }

    [Fact]
    public void Moderate_uv_returns_good()
    {
        Assert.Equal(0.8, UvSafetyScoring.UvSafetyScore(4.0));
    }

    [Fact]
    public void High_uv_returns_half()
    {
        Assert.Equal(0.5, UvSafetyScoring.UvSafetyScore(6.0));
    }

    [Fact]
    public void Very_high_uv_returns_low()
    {
        Assert.Equal(0.3, UvSafetyScoring.UvSafetyScore(9.0));
    }

    [Fact]
    public void Extreme_uv_returns_min()
    {
        Assert.Equal(0.1, UvSafetyScoring.UvSafetyScore(12.0));
    }

    [Fact]
    public void Null_uv_returns_neutral()
    {
        Assert.Equal(0.5, UvSafetyScoring.UvSafetyScore(null));
    }
}
