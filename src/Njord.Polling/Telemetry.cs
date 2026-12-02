using System.Diagnostics.Metrics;
using Njord.Core;
using Njord.Persistence.Events.Polling;

namespace Njord.Polling;

internal static class Telemetry
{
    public const string MeterName = "Njord.Polling";

    internal static readonly Meter Meter = new(MeterName);

    internal static readonly Counter<long> DataChanged =
        Meter.CreateCounter<long>("njord_polling_data_changed_total", "{change}");

    internal static readonly Counter<long> DomainPolls =
        Meter.CreateCounter<long>("njord_polling_domain_polls_total", "{poll}");

    internal static readonly Counter<long> CycleLearned =
        Meter.CreateCounter<long>("njord_polling_cycle_learned_total", "{cycle}");

    internal static void RecordDomainPoll(DomainKind domain, PersistedDomainPollOutcome outcome) =>
        DomainPolls.Add(1, DomainTag(domain), new KeyValuePair<string, object?>("outcome", outcome switch
        {
            PersistedDomainPollOutcome.Changed => "changed",
            PersistedDomainPollOutcome.Unchanged => "unchanged",
            PersistedDomainPollOutcome.NoData => "no_data",
            PersistedDomainPollOutcome.Failed => "failed",
            _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, null),
        }));

    internal static void RecordCycleLearned(DomainKind domain) => CycleLearned.Add(1, DomainTag(domain));

    private static KeyValuePair<string, object?> DomainTag(DomainKind domain) => new("domain", domain switch
    {
        DomainKind.Forecast => "forecast",
        DomainKind.Ensemble => "ensemble",
        DomainKind.AirQuality => "air_quality",
        DomainKind.Flood => "flood",
        DomainKind.Marine => "marine",
        DomainKind.Seasonal => "seasonal",
        _ => throw new ArgumentOutOfRangeException(nameof(domain), domain, "Unknown domain kind"),
    });
}
