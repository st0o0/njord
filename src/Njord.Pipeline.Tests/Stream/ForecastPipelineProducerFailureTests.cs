using Akka.Actor;
using Akka.Hosting;
using Akka.Streams;
using Akka.Streams.Dsl;
using Microsoft.Extensions.Time.Testing;
using Njord.Messages.Stream;
using Njord.Pipeline.Stream;
using Njord.Tests.Shared;

namespace Njord.Pipeline.Tests.Stream;

// A producer that fails its stream is recovered from silently by design (the hubs stay up); the failure must still be logged.
public sealed class ForecastPipelineProducerFailureTests : Akka.Hosting.TestKit.TestKit
{
    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider) { }

    [Fact(Timeout = 30_000)]
    public async Task A_failing_producer_is_logged_as_an_error()
    {
        var ct = TestContext.Current.CancellationToken;
        var time = new FakeTimeProvider(TestTimeConstants.PipelineEpoch);
        var rules = FeatureServices.AllFeatureRules();
        var pipeline = Sys.ActorOf(Props.Create(() => new ForecastPipeline(time, rules)), $"pipeline-{Guid.NewGuid():N}");
        var response = await pipeline.Ask<RequestForecastSinkResponse>(new RequestForecastSink(1), TimeSpan.FromSeconds(10), ct);
        var sink = Assert.IsType<RequestForecastSinkCompleted>(response).SinkRef;

        await EventFilter.Error(contains: "producer-sink").ExpectAsync(1, TimeSpan.FromSeconds(10), () =>
        {
            Source.Failed<DomainDataReceived>(new InvalidOperationException("producer failed"))
                .To(sink.Sink)
                .Run(Sys.Materializer());
            return Task.CompletedTask;
        }, ct);
    }
}
