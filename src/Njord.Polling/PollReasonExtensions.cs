namespace Njord.Polling;

internal static class PollReasonExtensions
{
    public static string ToLogText(this PollReason reason) => reason switch
    {
        PollReason.Trigger => "trigger",
        PollReason.Timer => "timer",
        _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, null),
    };
}
