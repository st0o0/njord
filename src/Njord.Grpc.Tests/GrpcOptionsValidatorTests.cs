using Njord.Grpc.Configuration;
using Njord.Tests.Shared;

namespace Njord.Grpc.Tests;

public sealed class GrpcOptionsValidatorTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Should_reject_a_keep_alive_interval_that_is_not_positive(int seconds)
    {
        var result = new GrpcOptionsValidator().Validate(null,
            new GrpcOptions { KeepAliveInterval = TimeSpan.FromSeconds(seconds) });

        Assert.Contains("KeepAliveInterval must be positive", ValidationAssert.SingleFailure(result));
    }

    [Fact]
    public void Should_reject_a_keep_alive_interval_that_reaches_the_stream_idle_timeout()
    {
        var result = new GrpcOptionsValidator().Validate(null,
            new GrpcOptions { KeepAliveInterval = NjordGrpcService.StreamIdleTimeout });

        Assert.Contains("shorter than the stream idle timeout", ValidationAssert.SingleFailure(result));
    }

    [Fact]
    public void Should_accept_the_default_keep_alive_interval()
    {
        var result = new GrpcOptionsValidator().Validate(null, new GrpcOptions());

        Assert.True(result.Succeeded);
    }
}
