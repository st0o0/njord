using Njord.Core;
using Njord.Core.Domain;

namespace Njord.Messages.Results.Trends;

public sealed record ForecastStabilityResult(
    Location Location,
    StabilitySignal Overall,
    IReadOnlyDictionary<string, VariableStability> Variables,
    int TrackedCount) : TrendFeatureResult(Location);
