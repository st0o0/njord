## 1. CTS Dispose

- [x] 1.1 In `src/Njord.OpenMeteo/Gateway/OpenMeteoGateway.cs`, change PostStop from expression-bodied `=> _stopped.Cancel()` to a block that calls `_stopped.Cancel()` then `_stopped.Dispose()`.

## 2. Validation

- [x] 2.1 Build: `dotnet build Njord.slnx`
- [x] 2.2 Run all test suites
- [x] 2.3 Format check: `dotnet format Njord.slnx --verify-no-changes`
