namespace Njord.Messages.Fetch;

public enum PollFailureReason
{
    Unknown = 0,
    RateLimited = 1,
    ModelUnavailable = 2,
    MalformedPayload = 3,
    Transport = 4,
    NoData = 5,
}
