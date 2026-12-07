using Njord.Core;
using Njord.Grpc.Mapping;
using Njord.Messages.Alerts;
using Njord.Messages.Results.Scores;
using ProtoConfidenceLevel = Njord.Grpc.Proto.ConfidenceLevel;

namespace Njord.Grpc.Tests.Mapping;

public sealed class ScoreValueMappingTests
{
    [Fact]
    public void Score_best_start_and_hours_map()
    {
        var start = new DateTimeOffset(2026, 6, 1, 8, 0, 0, TimeSpan.Zero);
        var result = new BbqScoreResult(new Location("Vienna", 48.2, 16.37), 82, start, 4, ConfidenceLevel.Medium, 50.0);

        var value = result.ToScoreValue();

        Assert.Multiple(
            () => Assert.Equal(82, value.Score),
            () => Assert.Equal(start, value.BestStart.ToDateTimeOffset()),
            () => Assert.Equal(4, value.BestHours));
    }

    [Fact]
    public void Score_confidence_fields_map()
    {
        var start = new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero);
        var result = new BbqScoreResult(new Location("Vienna", 48.2, 16.37), 75, start, 3, ConfidenceLevel.High, 85.0);

        var value = result.ToScoreValue();

        Assert.Multiple(
            () => Assert.Equal(85.0, value.Confidence),
            () => Assert.Equal(ProtoConfidenceLevel.High, value.ConfidenceLevel));
    }
}
