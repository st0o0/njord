using Njord.Core.Configuration;

namespace Njord.Features.Scores.OutdoorDay;

public sealed class OutdoorDayConfig : IConfigSection
{
    private const string SectionNameValue = "Njord:Features:OutdoorDay";
    static string IConfigSection.SectionName => SectionNameValue;

    public bool Enabled { get; set; }
    public int WindowHours { get; set; } = 4;
}
