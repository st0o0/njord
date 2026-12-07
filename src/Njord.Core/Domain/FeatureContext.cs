namespace Njord.Core.Domain;

public readonly record struct FeatureContext<TInput>(
    Location Location,
    TInput Current,
    IReadOnlyList<TInput> History,
    DateTimeOffset Now,
    StabilityMap? Stability = null) where TInput : struct
{
    public StabilityMap EffectiveStability => Stability ?? StabilityMap.Empty;
}
