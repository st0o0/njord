using Google.Protobuf.WellKnownTypes;
using Njord.Messages.Results;
using DomainConfidenceLevel = Njord.Messages.Alerts.ConfidenceLevel;
using ProtoConfidenceLevel = Njord.Grpc.Proto.ConfidenceLevel;

namespace Njord.Grpc.Mapping;

internal static class ScoreValueMappingExtensions
{
    public static Proto.ScoreValue ToScoreValue(this ScoreFeatureResult r)
    {
        return new Proto.ScoreValue
        {
            Score = r.Score,
            BestStart = Timestamp.FromDateTimeOffset(r.BestStart),
            BestHours = r.BestHours,
            Confidence = r.Confidence,
            ConfidenceLevel = ToProtoConfidence(r.Level),
        };
    }

    private static ProtoConfidenceLevel ToProtoConfidence(DomainConfidenceLevel level) => level switch
    {
        DomainConfidenceLevel.Low => ProtoConfidenceLevel.Low,
        DomainConfidenceLevel.Medium => ProtoConfidenceLevel.Medium,
        DomainConfidenceLevel.High => ProtoConfidenceLevel.High,
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, null),
    };
}
