using Newtonsoft.Json;
using Njord.Persistence.Events.Polling;

namespace Njord.Persistence.Tests;

public sealed class WireFormatTests
{
    private static readonly DateTimeOffset _utc = new(2026, 7, 15, 10, 0, 0, TimeSpan.Zero);

    private static readonly PersistedPollWorkerState _state = new(
        "lucerne", true,
        [new PersistedDomainState(PersistedDomainKind.Forecast, 42, PersistedPollPhase.Active, _utc, _utc.AddHours(3), 0, TimeSpan.FromMinutes(60))],
        47.05, 8.31);

    [Fact]
    public Task Poll_worker_state_shape() =>
        Verify(JsonConvert.SerializeObject(_state, Formatting.Indented));

    [Fact]
    public Task Poll_worker_event_shape() =>
        Verify(string.Join("\n", PollWorkerRoundtripTests.Events()
            .Select(row => JsonConvert.SerializeObject(row.Data, Formatting.Indented))));

    [Fact]
    public void Should_deserialize_a_domain_state_without_its_optional_members()
    {
        const string stored = """{ "Domain": 2, "LastHash": 7, "Phase": 1 }""";
        var recovered = JsonConvert.DeserializeObject<PersistedDomainState>(stored);
        Assert.Equal(new PersistedDomainState(PersistedDomainKind.AirQuality, 7, PersistedPollPhase.Active), recovered);
    }

    [Fact]
    public void Should_deserialize_a_worker_state_without_its_optional_members()
    {
        const string stored = """{ "Location": "lucerne", "Active": true }""";
        var recovered = JsonConvert.DeserializeObject<PersistedPollWorkerState>(stored);
        Assert.NotNull(recovered);
        Assert.Multiple(
            () => Assert.Equal("lucerne", recovered.Location),
            () => Assert.Null(recovered.Latitude),
            () => Assert.Null(recovered.Longitude));
    }

    [Fact]
    public void Should_keep_the_stored_numbers_of_the_persisted_enums_with_unknown_at_zero()
    {
        Assert.Multiple(
            () => Assert.Equal(
                [(0, "Unknown"), (1, "Forecast"), (2, "AirQuality"), (3, "Flood"), (4, "Marine"), (5, "Seasonal"), (6, "Ensemble")],
                Enum.GetValues<PersistedDomainKind>().Select(v => ((int)v, v.ToString()))),
            () => Assert.Equal(
                [(0, "Unknown"), (1, "Active"), (2, "Suspended")],
                Enum.GetValues<PersistedPollPhase>().Select(v => ((int)v, v.ToString()))),
            () => Assert.Equal(
                [(0, "Unknown"), (1, "Changed"), (2, "Unchanged"), (3, "Failed"), (4, "NoData")],
                Enum.GetValues<PersistedDomainPollOutcome>().Select(v => ((int)v, v.ToString()))));
    }
}
