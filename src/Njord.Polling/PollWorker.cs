using Akka.Actor;
using Akka.Cluster.Sharding;
using Akka.Event;
using Akka.Persistence;
using Microsoft.Extensions.Options;
using Njord.Core;
using Njord.Core.Configuration;
using Njord.Core.Domain;
using Njord.Messages.Fetch;
using Njord.Messages.Polling;
using Njord.Persistence.Events.Polling;
using Terp.Akka;

namespace Njord.Polling;

public sealed class PollWorker : ReceivePersistentActor, IWithTimers
{
    private const int SnapshotInterval = 50;
    private static readonly TimeSpan _defaultReplyTimeout = TimeSpan.FromSeconds(90);

    private sealed record PollDomain(DomainKind Domain);

    private sealed record FetchReplyTimeout(DomainKind Domain);

    private readonly HashSet<DomainKind> _inFlight = [];

    private readonly TimeProvider _timeProvider;
    private readonly ILoggingAdapter _log = Context.GetLogger();
    private readonly DomainKind[] _enabledDomains;
    private PollWorkerState _state = PollWorkerState.Empty;

    public ITimerScheduler Timers { get; set; } = null!;

    public override string PersistenceId { get; }

    public PollWorker(string entityId, TimeProvider timeProvider,
        IOptions<DomainRequirements> requirements)
    {
        _enabledDomains = [.. requirements.Value.RequiredDomains()];
        _timeProvider = timeProvider;
        PersistenceId = $"poll-worker-{entityId}";

        Recover<PollingStarted>(evt => _state = _state.Apply(evt));
        Recover<PollingStopped>(evt => _state = _state.Apply(evt));
        Recover<DomainPolled>(evt => _state = _state.Apply(evt));
        Recover<SnapshotOffer>(offer =>
            _state = offer.Snapshot switch
            {
                PersistedPollWorkerState snapshot => snapshot.FromPersistence(_enabledDomains),
                _ => _state,
            });
        Recover<RecoveryCompleted>(_ => OnRecovered());

        Command<StartPolling>(OnStartPolling);
        Command<StopPolling>(_ => OnStopPolling());
        Command<TriggerLocationPoll>(_ => PollAll(PollReason.Trigger));
        Command<PollDomain>(msg => PollSingle(msg.Domain, PollReason.Timer));
        Command<FetchDomainResponse>(OnFetchDomainResponse);
        Command<FetchReplyTimeout>(OnFetchReplyTimeout);
        Command<SaveSnapshotSuccess>(success =>
        {
            _log.Debug("Snapshot saved at sequence {SequenceNr}, cleaning journal", success.Metadata.SequenceNr);
            DeleteMessages(success.Metadata.SequenceNr);
            DeleteSnapshots(new SnapshotSelectionCriteria(success.Metadata.SequenceNr - 1));
        });
        Command<SaveSnapshotFailure>(fail =>
            _log.Warning(fail.Cause, "Snapshot save failed for {PersistenceId}", PersistenceId));
        Command<DeleteMessagesFailure>(fail =>
            _log.Warning(fail.Cause, "Delete messages failed for {PersistenceId}", PersistenceId));
        Command<DeleteSnapshotsFailure>(fail =>
            _log.Warning(fail.Cause, "Delete snapshots failed for {PersistenceId}", PersistenceId));
        Command<DeleteMessagesSuccess>(_ => { });
        Command<DeleteSnapshotsSuccess>(_ => { });
    }

    private void OnRecovered()
    {
        if (!_state.Active)
        {
            return;
        }

        ScheduleAllDomains();
        Report(PollWorkerOutcome.Planned);
    }

    private void OnStartPolling(StartPolling cmd)
    {
        var location = cmd.Target.Location;
        if (_state is { Active: true, Target: { } current }
            && current.Location.Latitude == location.Latitude
            && current.Location.Longitude == location.Longitude
            && _state.HasIntervals(_enabledDomains, cmd.DomainIntervals))
        {
            Report(PollWorkerOutcome.Planned);
            return;
        }

        var evt = new PollingStarted(cmd.Target.Location.Name,
            [.. _enabledDomains.Select(d => d.ToPersistence())], cmd.DomainIntervals.ToPersistence(), _timeProvider.GetUtcNow(),
            location.Latitude, location.Longitude);
        var seqNrBefore = LastSequenceNr;
        Persist(evt, e =>
        {
            _state = _state.Apply(e);
            ScheduleAllDomains();
            Report(PollWorkerOutcome.Planned);
            MaybeSnapshot(seqNrBefore);
        });
    }

    private void OnStopPolling()
    {
        Timers.CancelAll();
        _inFlight.Clear();
        if (!_state.Active)
        {
            Context.Stop(Self);
            return;
        }

        var seqNrBefore = LastSequenceNr;
        Persist(new PollingStopped(_timeProvider.GetUtcNow()), e =>
        {
            _state = _state.Apply(e);
            _log.Info("Polling stopped for {Location}", _state.Target);
            MaybeSnapshot(seqNrBefore);
            Context.Parent.Tell(new Passivate(PoisonPill.Instance));
        });
    }

    private void PollAll(PollReason reason)
    {
        if (_state is not { Active: true, Target: not null })
        {
            _log.Debug("Ignoring {Reason} poll - polling is not started", reason.ToLogText());
            return;
        }

        foreach (var domain in _enabledDomains)
        {
            PollSingle(domain, reason);
        }
    }

    private void PollSingle(DomainKind domain, PollReason reason)
    {
        if (_state is not { Active: true, Target: { } target })
        {
            _log.Debug("Ignoring {Reason} poll for {Domain} - polling is not started", reason.ToLogText(), domain);
            return;
        }

        if (_inFlight.Contains(domain))
        {
            _log.Debug("Skipping {Reason} poll for {Location}/{Domain} - fetch is in flight", reason.ToLogText(), target.Location,
                domain);
            return;
        }

        Timers.Cancel(TimerKey(domain));

        if (!Context.TryGetActor<IForecastGateway>(out var gateway))
        {
            _log.Warning("Gateway is not registered; {Reason} poll for {Location}/{Domain} failed and will be retried",
                reason.ToLogText(), target.Location, domain);
            OnDomainFetchResult(domain, null);
            return;
        }

        _inFlight.Add(domain);
        gateway.Tell(new FetchDomain(target.Location, domain));
        Timers.StartSingleTimer(ReplyTimerKey(domain), new FetchReplyTimeout(domain), _defaultReplyTimeout);
    }

    private void OnFetchDomainResponse(FetchDomainResponse reply)
    {
        if (!_inFlight.Remove(reply.Domain))
        {
            _log.Debug("Ignoring a reply for a domain not in flight: {Domain}", reply.Domain);
            return;
        }

        Timers.Cancel(ReplyTimerKey(reply.Domain));
        LogDomainOutcome(reply.Domain, reply);
        OnDomainFetchResult(reply.Domain, reply);
    }

    private void OnFetchReplyTimeout(FetchReplyTimeout msg)
    {
        if (!_inFlight.Remove(msg.Domain) || _state.Target is not { } target)
        {
            return;
        }

        var failed = new FetchDomainFailed(target.Location, msg.Domain, PollFailureReason.Transport,
            $"Gateway did not answer within {_defaultReplyTimeout}");
        LogDomainOutcome(msg.Domain, failed);
        OnDomainFetchResult(msg.Domain, failed);
    }

    private void OnDomainFetchResult(DomainKind domain, FetchDomainResponse? reply)
    {
        var now = _timeProvider.GetUtcNow();
        var evt = ToDomainPolled(domain, reply, now);
        var previousSequenceNr = LastSequenceNr;

        Persist(evt, e =>
        {
            _state = _state.Apply(e);
            Telemetry.RecordDomainPoll(domain, e.Outcome);
            ScheduleDomain(domain);
            Report(ChooseOutcome(e.Outcome));
            MaybeSnapshot(previousSequenceNr);
        });
    }

    private DomainPolled ToDomainPolled(DomainKind domain, FetchDomainResponse? reply, DateTimeOffset now)
    {
        var ds = _state.GetDomain(domain);
        var failures = ds.ConsecutiveFailures;
        var cap = ds.PollInterval;
        return reply switch
        {
            FetchDomainCompleted c when c.Hash != _state.GetDomainHash(domain) =>
                new DomainPolled(domain.ToPersistence(), PersistedDomainPollOutcome.Changed, c.Hash, now, null),
            FetchDomainCompleted =>
                new DomainPolled(domain.ToPersistence(), PersistedDomainPollOutcome.Unchanged, null, now, null),
            FetchDomainRejected { Reason: FetchRejectionReason.PipelineUnavailable } =>
                new DomainPolled(domain.ToPersistence(), PersistedDomainPollOutcome.Failed, null, now,
                    PollWorkerState.PipelineUnavailableRetry, failures),
            FetchDomainFailed { Reason: PollFailureReason.NoData } =>
                new DomainPolled(domain.ToPersistence(), PersistedDomainPollOutcome.NoData, null, now,
                    PollWorkerState.SuspendedRecheckInterval),
            FetchDomainFailed { Reason: PollFailureReason.RateLimited } =>
                new DomainPolled(domain.ToPersistence(), PersistedDomainPollOutcome.Failed, null, now,
                    FailureBackoff.RateLimited(failures + 1, cap), failures + 1),
            _ =>
                new DomainPolled(domain.ToPersistence(), PersistedDomainPollOutcome.Failed, null, now,
                    FailureBackoff.Delay(failures + 1, cap), failures + 1),
        };
    }

    private static PollWorkerOutcome ChooseOutcome(PersistedDomainPollOutcome outcome) => outcome switch
    {
        PersistedDomainPollOutcome.Changed => PollWorkerOutcome.Changed,
        PersistedDomainPollOutcome.Unchanged => PollWorkerOutcome.Unchanged,
        PersistedDomainPollOutcome.Failed => PollWorkerOutcome.Failed,
        PersistedDomainPollOutcome.NoData => PollWorkerOutcome.Failed,
        _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Unknown persisted domain poll outcome"),
    };

    private void ScheduleAllDomains()
    {
        foreach (var domain in _enabledDomains)
        {
            ScheduleDomain(domain);
        }
    }

    private void ScheduleDomain(DomainKind domain)
    {
        if (_state is not { Active: true, Target: not null } || _inFlight.Contains(domain))
        {
            return;
        }

        var ds = _state.GetDomain(domain);
        if (ds.NextPollAt is not { } nextPoll)
        {
            return;
        }

        var delay = nextPoll - _timeProvider.GetUtcNow();
        if (delay <= TimeSpan.Zero)
        {
            Timers.Cancel(TimerKey(domain));
            Self.Tell(new PollDomain(domain));
            return;
        }

        Timers.StartSingleTimer(TimerKey(domain), new PollDomain(domain), delay);
    }

    private void Report(PollWorkerOutcome outcome)
    {
        if (_state.Target is not { } target)
        {
            return;
        }

        if (!Context.TryGetActor<IPollManager>(out var manager))
        {
            _log.Warning("Poll manager is not registered; {Outcome} report for {Target} not sent", outcome, target);
            return;
        }

        manager.Tell(new PollWorkerReport(target, outcome, _state.ToPollStateEntry()));
    }

    private void MaybeSnapshot(long previousSequenceNr)
    {
        if (LastSequenceNr / SnapshotInterval > previousSequenceNr / SnapshotInterval)
        {
            SaveSnapshot(_state.GetPersistenceState());
        }
    }

    private void LogDomainOutcome(DomainKind domain, FetchDomainResponse reply)
    {
        if (_state.Target is not { } target)
        {
            return;
        }

        var ds = _state.GetDomain(domain);
        switch (reply)
        {
            case FetchDomainCompleted completed when completed.Hash != ds.LastHash:
                _log.Debug("Data changed for {Location}/{Domain} - phase={Phase}, interval={Interval}",
                    target.Location, domain, ds.Phase, ds.EffectiveInterval);
                break;
            case FetchDomainCompleted:
                _log.Debug("Hash unchanged for {Location}/{Domain} - phase={Phase}, interval={Interval}",
                    target.Location, domain, ds.Phase, ds.EffectiveInterval);
                break;
            case FetchDomainFailed { Reason: PollFailureReason.Transport } failed:
                _log.Warning("Fetch failed for {Location}/{Domain} (transport) - details={Details}",
                    target.Location, domain, failed.Detail);
                break;
            case FetchDomainFailed { Reason: PollFailureReason.NoData }:
                _log.Info("No data available for {Location}/{Domain} - suspended, recheck in 24h",
                    target.Location, domain);
                break;
            case FetchDomainFailed { Reason: PollFailureReason.RateLimited }:
                _log.Warning("Fetch rate-limited for {Location}/{Domain}",
                    target.Location, domain);
                break;
            case FetchDomainFailed failed:
                _log.Warning("Fetch failed for {Location}/{Domain} ({Reason}: {Detail}) - retry scheduled",
                    target.Location, domain, failed.Reason, failed.Detail);
                break;
            case FetchDomainRejected rejected:
                _log.Warning("Fetch rejected for {Location}/{Domain} ({Reason})",
                    target.Location, domain, rejected.Reason);
                break;
        }
    }

    private static string TimerKey(DomainKind domain) => $"poll-{domain}";

    private static string ReplyTimerKey(DomainKind domain) => $"fetch-reply-{domain}";
}
