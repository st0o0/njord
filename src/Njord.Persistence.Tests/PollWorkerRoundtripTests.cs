using Njord.Persistence.Events.Polling;

namespace Njord.Persistence.Tests;

public sealed class PollWorkerRoundtripTests
{
    private static readonly DateTimeOffset _utc = new(2026, 7, 15, 10, 0, 0, TimeSpan.Zero);

    public static TheoryData<object> Events() =>
    [
        new PollingStarted("lucerne", [PersistedDomainKind.Forecast, PersistedDomainKind.AirQuality],
            [
                new PersistedDomainInterval(PersistedDomainKind.Forecast, TimeSpan.FromMinutes(60)),
                new PersistedDomainInterval(PersistedDomainKind.AirQuality, TimeSpan.FromMinutes(30)),
            ],
            _utc, 47.05, 8.31),
        new DomainPolled(PersistedDomainKind.Forecast, PersistedDomainPollOutcome.Changed, 42, _utc, null),
        new DomainPolled(PersistedDomainKind.AirQuality, PersistedDomainPollOutcome.Unchanged, null, _utc, null),
        new DomainPolled(PersistedDomainKind.Flood, PersistedDomainPollOutcome.Failed, null, _utc, TimeSpan.FromMinutes(1), 1),
        new DomainPolled(PersistedDomainKind.Marine, PersistedDomainPollOutcome.NoData, null, _utc, TimeSpan.FromHours(24), 2),
    ];

    [Fact]
    public void Suspended_domain_state_roundtrip()
    {
        var state = new PersistedPollWorkerState(
            "barcelona", true,
            [
                new(PersistedDomainKind.Seasonal, null, PersistedPollPhase.Suspended, null, _utc.AddHours(24)),
            ],
            41.39, 2.17);

        var recovered = PersistenceRoundtripHelper.Roundtrip(state);

        Assert.Multiple(
            () => Assert.Equal(state with { DomainStates = null }, recovered with { DomainStates = null }),
            () => Assert.Equal(state.DomainStates, recovered.DomainStates));
    }

    [Fact]
    public void Unstarted_worker_state_roundtrip()
    {
        var empty = new PersistedPollWorkerState(null, false, null);

        Assert.Equal(empty, PersistenceRoundtripHelper.Roundtrip(empty));
    }

    [Fact]
    public void Populated_worker_state_roundtrip()
    {
        var state = new PersistedPollWorkerState(
            "lucerne", true,
            [
                new(PersistedDomainKind.Forecast, 7, PersistedPollPhase.Active, _utc.AddHours(-6), _utc.AddHours(6), 0, TimeSpan.FromMinutes(60)),
                new(PersistedDomainKind.Ensemble, null, PersistedPollPhase.Suspended, null, _utc.AddHours(24), 3),
            ],
            47.05, 8.31);

        var recovered = PersistenceRoundtripHelper.Roundtrip(state);

        Assert.Multiple(
            () => Assert.Equal(state with { DomainStates = null }, recovered with { DomainStates = null }),
            () => Assert.Equal(state.DomainStates, recovered.DomainStates));
    }

    [Theory]
    [MemberData(nameof(Events))]
    public void Poll_worker_events_roundtrip(object evt)
    {
        var recovered = PersistenceRoundtripHelper.Roundtrip(evt);

        Assert.IsType(evt.GetType(), recovered);

        if (evt is PollingStarted original && recovered is PollingStarted restored)
        {
            Assert.Multiple(
                () => Assert.Equal(original.Location, restored.Location),
                () => Assert.Equal(original.Domains, restored.Domains),
                () => Assert.Equal(original.DomainIntervals, restored.DomainIntervals),
                () => Assert.Equal(original.Utc, restored.Utc),
                () => Assert.Equal(original.Latitude, restored.Latitude),
                () => Assert.Equal(original.Longitude, restored.Longitude));
        }
        else
        {
            Assert.Equal(evt, recovered);
        }
    }

    [Fact]
    public void Polling_stopped_roundtrip()
    {
        var stopped = new PollingStopped(_utc);

        Assert.Equal(stopped, PersistenceRoundtripHelper.Roundtrip(stopped));
    }
}
