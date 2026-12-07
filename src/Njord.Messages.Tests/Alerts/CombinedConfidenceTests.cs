using Njord.Core.Domain;
using Njord.Messages.Alerts;

namespace Njord.Messages.Tests.Alerts;

public sealed class CombinedConfidenceTests
{
    [Theory]
    [InlineData(ConfidenceLevel.High, StabilitySignal.Stable, ConfidenceLevel.High)]
    [InlineData(ConfidenceLevel.High, StabilitySignal.Drifting, ConfidenceLevel.Medium)]
    [InlineData(ConfidenceLevel.High, StabilitySignal.Volatile, ConfidenceLevel.Medium)]
    [InlineData(ConfidenceLevel.High, StabilitySignal.Unknown, ConfidenceLevel.High)]
    [InlineData(ConfidenceLevel.Medium, StabilitySignal.Stable, ConfidenceLevel.Medium)]
    [InlineData(ConfidenceLevel.Medium, StabilitySignal.Drifting, ConfidenceLevel.Medium)]
    [InlineData(ConfidenceLevel.Medium, StabilitySignal.Volatile, ConfidenceLevel.Low)]
    [InlineData(ConfidenceLevel.Medium, StabilitySignal.Unknown, ConfidenceLevel.Medium)]
    [InlineData(ConfidenceLevel.Low, StabilitySignal.Stable, ConfidenceLevel.Medium)]
    [InlineData(ConfidenceLevel.Low, StabilitySignal.Drifting, ConfidenceLevel.Low)]
    [InlineData(ConfidenceLevel.Low, StabilitySignal.Volatile, ConfidenceLevel.Low)]
    [InlineData(ConfidenceLevel.Low, StabilitySignal.Unknown, ConfidenceLevel.Low)]
    [InlineData(ConfidenceLevel.Unknown, StabilitySignal.Stable, ConfidenceLevel.Medium)]
    [InlineData(ConfidenceLevel.Unknown, StabilitySignal.Drifting, ConfidenceLevel.Medium)]
    [InlineData(ConfidenceLevel.Unknown, StabilitySignal.Volatile, ConfidenceLevel.Low)]
    [InlineData(ConfidenceLevel.Unknown, StabilitySignal.Unknown, ConfidenceLevel.Medium)]
    public void Compute_returns_expected_level(ConfidenceLevel spread, StabilitySignal stability, ConfidenceLevel expected) =>
        Assert.Equal(expected, CombinedConfidence.Compute(spread, stability));
}
