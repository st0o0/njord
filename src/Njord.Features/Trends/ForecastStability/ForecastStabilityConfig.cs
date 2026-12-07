using Njord.Core.Configuration;

namespace Njord.Features.Trends.ForecastStability;

public sealed class ForecastStabilityConfig : IConfigSection
{
    private const string SectionNameValue = "Njord:Features:ForecastStability";
    static string IConfigSection.SectionName => SectionNameValue;

    public bool Enabled { get; set; }
    public double StableThreshold { get; set; } = 0.5;
    public double VolatileThreshold { get; set; } = 2.0;
}
