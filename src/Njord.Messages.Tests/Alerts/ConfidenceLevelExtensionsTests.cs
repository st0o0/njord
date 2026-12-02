using Njord.Messages.Alerts;

namespace Njord.Messages.Tests.Alerts;

public sealed class ConfidenceLevelExtensionsTests
{
    [Theory]
    [InlineData(ConfidenceLevel.Low, 0.25)]
    [InlineData(ConfidenceLevel.Medium, 0.5)]
    [InlineData(ConfidenceLevel.High, 1.0)]
    public void Every_level_maps_to_its_confidence(ConfidenceLevel level, double expected) =>
        Assert.Equal(expected, level.ToConfidence());

    [Fact]
    public void The_unknown_level_has_no_confidence()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => ConfidenceLevel.Unknown.ToConfidence());

        Assert.Equal("level", ex.ParamName);
    }
}
