using Microsoft.Extensions.Options;
using Njord.Core.Domain;
using Njord.Core.Forecast;
using Njord.Messages.Results;
using Njord.Messages.Results.Trends;
using Njord.Messages.Stream;

namespace Njord.Features.Trends.ForecastStability;

public sealed class ForecastStability(IOptions<ForecastStabilityConfig> config) : FeatureRule<ForecastInput>
{
    public override FeatureDescriptor Descriptor { get; } = new(
        OutputKind.Trend,
        FeatureCategory.Insight,
        Name: "ForecastStability",
        new DomainRequirements(Forecast: ForecastParams.Temperature),
        PollDepth: 3,
        EntityMetadata: new EntityMetadata(EntityPlatform.Sensor));

    public override bool Enabled => config.Value.Enabled;

    protected override ForecastInput? Project(LocationForecast forecast)
        => forecast.Forecast is { } f ? new ForecastInput(f) : null;

    protected override PipelineEvent? Evaluate(FeatureContext<ForecastInput> ctx)
    {
        var stability = ctx.EffectiveStability;
        if (stability.Overall == StabilitySignal.Unknown)
        {
            return null;
        }

        var variables = new Dictionary<string, VariableStability>();
        foreach (var (param, entry) in stability.Entries)
        {
            variables[param.ToString()] = entry;
        }

        return new ForecastStabilityResult(ctx.Location, stability.Overall, variables, variables.Count);
    }
}
