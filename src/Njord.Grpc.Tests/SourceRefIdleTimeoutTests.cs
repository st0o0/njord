using Akka;
using Akka.Hosting;
using Akka.Streams;
using Akka.Streams.Dsl;
namespace Njord.Grpc.Tests;

// Akka.Streams IdleTimeout and KeepAlive compute their deadlines from DateTime.UtcNow (Throttle from a real tick
// clock) and only use the scheduler to wake up, so akka.scheduler.implementation = TestScheduler cannot advance
// them. These tests therefore run on real time with the smallest intervals that stay robust (keep-alive is one
// tenth of the idle timeout) and assert on events instead of waiting out a fixed ExpectNoMsg window.
public sealed class SourceRefIdleTimeoutTests : Akka.Hosting.TestKit.TestKit
{
    private static readonly TimeSpan _keepAlive = TimeSpan.FromMilliseconds(30);
    private static readonly TimeSpan _idleTimeout = TimeSpan.FromMilliseconds(300);
    private static readonly TimeSpan _throttlePeriod = TimeSpan.FromMilliseconds(600);
    private static readonly TimeSpan _eventTimeout = TimeSpan.FromSeconds(5);

    // Enough keep-alives to span twice the idle timeout.
    private static readonly int _keepAlivesToSurvive = (int)(2 * _idleTimeout / _keepAlive) + 1;

    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider) { }

    [Fact(Timeout = 10_000)]
    public async Task Producer_side_idle_timeout_fires_during_demand_stall()
    {
        var ct = TestContext.Current.CancellationToken;
        var mat = Sys.Materializer();

        var streamTask = Source.Never<string>()
            .KeepAlive<string, string, NotUsed>(_keepAlive, () => "hb")
            .Buffer(16, OverflowStrategy.Backpressure)
            .IdleTimeout(_idleTimeout)
            .SelectAsync(1, async e =>
            {
                await new TaskCompletionSource<string>().Task.WaitAsync(ct);
                return e;
            })
            .RunWith(Sink.Ignore<string>(), mat);

        var ex = await Assert.ThrowsAnyAsync<Exception>(
            () => streamTask.WaitAsync(_eventTimeout, ct));
        Assert.Contains("No elements passed", ex.GetBaseException().Message);
    }

    [Fact(Timeout = 10_000)]
    public async Task Consumer_side_idle_timeout_survives_upstream_silence()
    {
        var ct = TestContext.Current.CancellationToken;
        var mat = Sys.Materializer();

        var sourceRef = await Source.Never<string>()
            .KeepAlive<string, string, NotUsed>(_keepAlive, () => "hb")
            .RunWith(StreamRefs.SourceRef<string>(), mat);

        var heartbeats = CreateTestProbe();
        var terminal = CreateTestProbe();
        sourceRef.Source
            .IdleTimeout(_idleTimeout)
            .AlsoTo(Sink.ActorRef<string>(heartbeats.Ref, "hb-stream-completed", ex => ex))
            .Where(static e => e != "hb")
            .Buffer(16, OverflowStrategy.Backpressure)
            .RunWith(Sink.ActorRef<string>(terminal.Ref, "completed", ex => ex), mat);

        // keep-alives keep arriving past twice the idle timeout, so the timeout was reset each time
        for (var i = 0; i < _keepAlivesToSurvive; i++)
        {
            await heartbeats.ExpectMsgAsync("hb", _eventTimeout, cancellationToken: ct);
        }

        await terminal.ExpectNoMsgAsync(TimeSpan.Zero, ct);
    }

    [Fact(Timeout = 10_000)]
    public async Task Consumer_side_idle_timeout_detects_silent_producer()
    {
        var ct = TestContext.Current.CancellationToken;
        var mat = Sys.Materializer();

        var sourceRef = await Source.Never<string>()
            .RunWith(StreamRefs.SourceRef<string>(), mat);

        var streamTask = sourceRef.Source
            .IdleTimeout(_idleTimeout)
            .Buffer(16, OverflowStrategy.Backpressure)
            .RunWith(Sink.Ignore<string>(), mat);

        var ex = await Assert.ThrowsAnyAsync<Exception>(
            () => streamTask.WaitAsync(_eventTimeout, ct));
        Assert.Contains("No elements passed", ex.GetBaseException().Message);
    }

    [Fact(Timeout = 10_000)]
    public async Task Consumer_side_keepalives_reset_timeout_under_backpressure()
    {
        var ct = TestContext.Current.CancellationToken;
        var mat = Sys.Materializer();

        var sourceRef = await Source.Never<string>()
            .KeepAlive<string, string, NotUsed>(_keepAlive, () => "hb")
            .RunWith(StreamRefs.SourceRef<string>(), mat);

        var heartbeats = CreateTestProbe();
        var terminal = CreateTestProbe();
        sourceRef.Source
            .IdleTimeout(_idleTimeout)
            .AlsoTo(Sink.ActorRef<string>(heartbeats.Ref, "hb-stream-completed", ex => ex))
            .Where(static e => e != "hb")
            .Buffer(16, OverflowStrategy.Backpressure)
            .Throttle(1, _throttlePeriod, 1, ThrottleMode.Shaping)
            .RunWith(Sink.ActorRef<string>(terminal.Ref, "completed", ex => ex), mat);

        // keep-alives keep arriving past twice the idle timeout, despite the throttled consumer
        for (var i = 0; i < _keepAlivesToSurvive; i++)
        {
            await heartbeats.ExpectMsgAsync("hb", _eventTimeout, cancellationToken: ct);
        }

        await terminal.ExpectNoMsgAsync(TimeSpan.Zero, ct);
    }
}
