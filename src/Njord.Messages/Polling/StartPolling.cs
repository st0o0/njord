using Njord.Core;

namespace Njord.Messages.Polling;

public sealed record StartPolling(PollTarget Target, IReadOnlyDictionary<DomainKind, TimeSpan> DomainIntervals) : IWithLocationId
{
    public string LocationName => Target.Location.Name;
}
