## 1. Remove duplicate TimeProvider registration

- [x] 1.1 In `src/Njord.Grpc/Configuration/GrpcSetup.cs`, remove the `services.TryAddSingleton(TimeProvider.System);` line. Also remove the `using Microsoft.Extensions.DependencyInjection.Extensions;` if no longer needed.

## 2. HttpMetricsHandler DI registration

- [x] 2.1 In `src/Njord.OpenMeteo/Configuration/OpenMeteoSetup.cs`, add `services.AddTransient<HttpMetricsHandler>();` before the `AddDomainClient` calls.
- [x] 2.2 In the `AddDomainClient` method, change `builder.AddHttpMessageHandler(() => new HttpMetricsHandler());` to `builder.AddHttpMessageHandler<HttpMetricsHandler>();`.

## 3. Validation

- [x] 3.1 Build: `dotnet build Njord.slnx`
- [x] 3.2 Run all test suites
- [x] 3.3 Format check: `dotnet format Njord.slnx --verify-no-changes`
