using Njord.Core.Configuration;

namespace Njord.Features.Scores.ExerciseWindow;

public sealed class ExerciseWindowConfig : IConfigSection
{
    private const string SectionName = "Njord:Features:ExerciseWindow";
    static string IConfigSection.SectionName => SectionName;
    public bool Enabled { get; set; }
    public int WindowHours { get; set; } = 4;
}
