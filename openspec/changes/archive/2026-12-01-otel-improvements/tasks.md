## 1. Implementation

- [x] 1.1 In `src/Njord/Configuration/TelemetrySetup.cs`, add `service.instance.id` attribute to the `.AddService()` call using `Environment.MachineName`.

## 2. Validation

- [x] 2.1 Build: `dotnet build Njord.slnx`
- [x] 2.2 Run all test suites
- [x] 2.3 Format check: `dotnet format Njord.slnx --verify-no-changes`
