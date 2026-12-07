using Njord.Core.Domain;

namespace Njord.Messages.Alerts;

public static class CombinedConfidence
{
    public static ConfidenceLevel Compute(ConfidenceLevel spread, StabilitySignal stability) =>
        (spread, stability) switch
        {
            (ConfidenceLevel.High, StabilitySignal.Stable) => ConfidenceLevel.High,
            (ConfidenceLevel.High, StabilitySignal.Drifting) => ConfidenceLevel.Medium,
            (ConfidenceLevel.High, StabilitySignal.Volatile) => ConfidenceLevel.Medium,
            (ConfidenceLevel.High, StabilitySignal.Unknown) => ConfidenceLevel.High,

            (ConfidenceLevel.Medium, StabilitySignal.Stable) => ConfidenceLevel.Medium,
            (ConfidenceLevel.Medium, StabilitySignal.Drifting) => ConfidenceLevel.Medium,
            (ConfidenceLevel.Medium, StabilitySignal.Volatile) => ConfidenceLevel.Low,
            (ConfidenceLevel.Medium, StabilitySignal.Unknown) => ConfidenceLevel.Medium,

            (ConfidenceLevel.Low, StabilitySignal.Stable) => ConfidenceLevel.Medium,
            (ConfidenceLevel.Low, StabilitySignal.Drifting) => ConfidenceLevel.Low,
            (ConfidenceLevel.Low, StabilitySignal.Volatile) => ConfidenceLevel.Low,
            (ConfidenceLevel.Low, StabilitySignal.Unknown) => ConfidenceLevel.Low,

            (ConfidenceLevel.Unknown, StabilitySignal.Stable) => ConfidenceLevel.Medium,
            (ConfidenceLevel.Unknown, StabilitySignal.Drifting) => ConfidenceLevel.Medium,
            (ConfidenceLevel.Unknown, StabilitySignal.Volatile) => ConfidenceLevel.Low,
            (ConfidenceLevel.Unknown, StabilitySignal.Unknown) => ConfidenceLevel.Medium,

            _ => ConfidenceLevel.Medium,
        };
}
