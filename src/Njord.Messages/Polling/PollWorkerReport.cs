namespace Njord.Messages.Polling;

public enum PollWorkerOutcome
{
    Unknown = 0,
    Planned = 1,
    Changed = 2,
    Unchanged = 3,
    Failed = 4,
}

public sealed record PollWorkerReport(PollTarget Target, PollWorkerOutcome Outcome, PollStateEntry State);
