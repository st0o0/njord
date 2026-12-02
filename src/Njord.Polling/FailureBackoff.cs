using Terp.Resilience;

namespace Njord.Polling;

internal static class FailureBackoff
{
    private static readonly TimeSpan _base = TimeSpan.FromSeconds(60);

    public static TimeSpan Delay(int consecutiveFailures, TimeSpan pollInterval) =>
        Backoff.Create(_base, maxDelay: pollInterval).Delay(Math.Max(consecutiveFailures - 1, 0));

    public static TimeSpan RateLimited(int consecutiveFailures, TimeSpan pollInterval)
    {
        var delay = Delay(consecutiveFailures, pollInterval);
        return delay > PollWorkerState.RateLimitMinDelay ? delay : PollWorkerState.RateLimitMinDelay;
    }
}
