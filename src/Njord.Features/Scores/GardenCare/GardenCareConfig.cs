using Njord.Core.Configuration;

namespace Njord.Features.Scores.GardenCare;

public sealed class GardenCareConfig : IConfigSection
{
    private const string SectionNameValue = "Njord:Features:GardenCare";
    static string IConfigSection.SectionName => SectionNameValue;

    public bool Enabled { get; set; }
    public int WindowHours { get; set; } = 4;
}
