using System.Text;
using Akka.Hosting;
using Njord.Core;
using Njord.Persistence.Events.Polling;

namespace Njord.Polling.Tests;

/// <summary>
/// Pins the stored form of everything the code writes today (real Akka.NET Newtonsoft serializer, serializer id 1).
/// The numbers and type names below are persisted; a change here means a stored-format change.
/// </summary>
public sealed class CurrentPersistenceFormatTests : Akka.Hosting.TestKit.TestKit
{
    private const string PollingStartedStored =
        """{"$id":"1","$type":"Njord.Persistence.Events.Polling.PollingStarted, Njord.Persistence","Location":"lucerne","Domains":{"$type":"Njord.Persistence.Events.Polling.PersistedDomainKind[], Njord.Persistence","$values":[1,6]},"DomainIntervals":{"$type":"Njord.Persistence.Events.Polling.PersistedDomainInterval[], Njord.Persistence","$values":[{"$id":"2","$type":"Njord.Persistence.Events.Polling.PersistedDomainInterval, Njord.Persistence","Domain":1,"Interval":"01:00:00"},{"$id":"3","$type":"Njord.Persistence.Events.Polling.PersistedDomainInterval, Njord.Persistence","Domain":6,"Interval":"00:30:00"}]},"Utc":"2026-07-15T10:00:00+00:00","Latitude":47.05,"Longitude":8.31}""";

    private const string DomainPolledNoDataStored =
        """{"$id":"1","$type":"Njord.Persistence.Events.Polling.DomainPolled, Njord.Persistence","Domain":4,"Outcome":4,"Utc":"2026-07-15T10:00:00+00:00","Delay":"1.00:00:00","ConsecutiveFailures":{"$":"I2"}}""";

    private const string DomainPolledChangedStored =
        """{"$id":"1","$type":"Njord.Persistence.Events.Polling.DomainPolled, Njord.Persistence","Domain":1,"Outcome":1,"Hash":42,"Utc":"2026-07-15T10:00:00+00:00"}""";

    private const string SnapshotStored =
        """{"$id":"1","$type":"Njord.Persistence.Events.Polling.PersistedPollWorkerState, Njord.Persistence","Location":"lucerne","Active":true,"DomainStates":{"$type":"System.Collections.Generic.List`1[[Njord.Persistence.Events.Polling.PersistedDomainState, Njord.Persistence]], System.Private.CoreLib","$values":[{"$id":"2","$type":"Njord.Persistence.Events.Polling.PersistedDomainState, Njord.Persistence","Domain":1,"LastHash":42,"Phase":1,"LastChanged":"2026-07-15T10:00:00+00:00","NextPollAt":"2026-07-15T13:00:00+00:00","PollInterval":"01:00:00"},{"$id":"3","$type":"Njord.Persistence.Events.Polling.PersistedDomainState, Njord.Persistence","Domain":6,"Phase":2}]},"Latitude":47.05,"Longitude":8.31}""";

    /// <summary>The domain discriminator is omitted by the serializer when it is 0, so a payload without it is Unknown.</summary>
    private const string DomainPolledWithoutDomainStored =
        """{"$id":"1","$type":"Njord.Persistence.Events.Polling.DomainPolled, Njord.Persistence","Outcome":2,"Utc":"2026-07-15T10:00:00+00:00"}""";

    private const string SnapshotWithoutPhaseStored =
        """{"$id":"1","$type":"Njord.Persistence.Events.Polling.PersistedPollWorkerState, Njord.Persistence","Location":"lucerne","Active":true,"DomainStates":{"$type":"System.Collections.Generic.List`1[[Njord.Persistence.Events.Polling.PersistedDomainState, Njord.Persistence]], System.Private.CoreLib","$values":[{"$id":"2","$type":"Njord.Persistence.Events.Polling.PersistedDomainState, Njord.Persistence","Domain":1,"LastHash":42}]}}""";

    private static readonly DateTimeOffset _utc = new(2026, 7, 15, 10, 0, 0, TimeSpan.Zero);

    private static readonly PollingStarted _started = new(
        "lucerne",
        [PersistedDomainKind.Forecast, PersistedDomainKind.Ensemble],
        [
            new(PersistedDomainKind.Forecast, TimeSpan.FromMinutes(60)),
            new(PersistedDomainKind.Ensemble, TimeSpan.FromMinutes(30)),
        ],
        _utc, 47.05, 8.31);

    private static readonly PersistedPollWorkerState _snapshot = new(
        "lucerne", true,
        [
            new(PersistedDomainKind.Forecast, 42, PersistedPollPhase.Active, _utc, _utc.AddHours(3), 0, TimeSpan.FromMinutes(60)),
            new(PersistedDomainKind.Ensemble, null, PersistedPollPhase.Suspended),
        ],
        47.05, 8.31);

    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider)
    {
    }

    private string Write(object payload)
    {
        var serializer = Sys.Serialization.FindSerializerFor(payload);
        Assert.Equal(1, serializer.Identifier);
        return Encoding.UTF8.GetString(serializer.ToBinary(payload));
    }

    private object Read(string json) =>
        Sys.Serialization.Deserialize(Encoding.UTF8.GetBytes(json), 1, string.Empty);

    [Fact]
    public void The_current_events_and_snapshot_are_written_in_the_pinned_form()
    {
        Assert.Multiple(
            () => Assert.Equal(PollingStartedStored, Write(_started)),
            () => Assert.Equal(DomainPolledNoDataStored,
                Write(new DomainPolled(PersistedDomainKind.Marine, PersistedDomainPollOutcome.NoData, null, _utc, TimeSpan.FromHours(24), 2))),
            () => Assert.Equal(DomainPolledChangedStored,
                Write(new DomainPolled(PersistedDomainKind.Forecast, PersistedDomainPollOutcome.Changed, 42, _utc, null))),
            () => Assert.Equal(SnapshotStored, Write(_snapshot)));
    }

    [Fact]
    public void The_current_events_and_snapshot_round_trip_through_the_serializer()
    {
        var started = Assert.IsType<PollingStarted>(Read(PollingStartedStored));
        var polled = Assert.IsType<DomainPolled>(Read(DomainPolledNoDataStored));
        var snapshot = Assert.IsType<PersistedPollWorkerState>(Read(SnapshotStored));

        Assert.Multiple(
            () => Assert.Equal(_started.Domains, started.Domains),
            () => Assert.Equal(_started.DomainIntervals, started.DomainIntervals),
            () => Assert.Equal((_started.Location, _started.Utc, _started.Latitude, _started.Longitude),
                (started.Location, started.Utc, started.Latitude, started.Longitude)),
            () => Assert.Equal(
                new DomainPolled(PersistedDomainKind.Marine, PersistedDomainPollOutcome.NoData, null, _utc, TimeSpan.FromHours(24), 2),
                polled),
            () => Assert.Equal(_snapshot.DomainStates, snapshot.DomainStates),
            () => Assert.Equal(SnapshotStored, Write(snapshot)));
    }

    [Fact]
    public void A_stored_event_without_a_domain_reads_as_unknown_and_is_rejected()
    {
        var evt = Assert.IsType<DomainPolled>(Read(DomainPolledWithoutDomainStored));

        Assert.Multiple(
            () => Assert.Equal(PersistedDomainKind.Unknown, evt.Domain),
            () => Assert.Throws<ArgumentOutOfRangeException>(() => PollWorkerState.Empty.Apply(evt)));
    }

    [Fact]
    public void A_stored_snapshot_without_a_phase_reads_as_unknown_and_is_rejected()
    {
        var snapshot = Assert.IsType<PersistedPollWorkerState>(Read(SnapshotWithoutPhaseStored));

        Assert.Multiple(
            () => Assert.Equal(PersistedPollPhase.Unknown, Assert.Single(snapshot.DomainStates!).Phase),
            () => Assert.Throws<ArgumentOutOfRangeException>(() => snapshot.FromPersistence([DomainKind.Forecast])));
    }
}
