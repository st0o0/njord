using Microsoft.Extensions.Options;
using Terp.Options;

namespace Njord.Grpc.Configuration;

public sealed class GrpcOptionsValidator : IValidateOptions<GrpcOptions>
{
    public ValidateOptionsResult Validate(string? name, GrpcOptions options)
    {
        var failures = new ValidationFailures();

        failures.Require(options.KeepAliveInterval > TimeSpan.Zero,
            $"Grpc.KeepAliveInterval must be positive, got {options.KeepAliveInterval}");

        failures.Require(options.KeepAliveInterval < NjordGrpcService.StreamIdleTimeout,
            $"Grpc.KeepAliveInterval must be shorter than the stream idle timeout ({NjordGrpcService.StreamIdleTimeout}), got {options.KeepAliveInterval}");

        return failures.ToResult();
    }
}
