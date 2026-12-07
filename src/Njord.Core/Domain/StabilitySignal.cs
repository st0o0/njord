namespace Njord.Core.Domain;

public enum StabilitySignal
{
    Unknown = 0,
    Stable = 1,
    Drifting = 2,
    Volatile = 3,
}

public readonly record struct VariableStability(StabilitySignal Signal, double Magnitude);
