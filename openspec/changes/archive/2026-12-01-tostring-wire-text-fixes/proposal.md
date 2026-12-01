## Why

The project convention states "wire text for closed sets comes from explicit mappings, never `ToString()`." Three production sites use `ToString()` to produce wire/message text from enums or records, violating this rule and risking silent breakage if enum member names are ever refactored.

## What Changes

- Add `ToWireName()` exhaustive switch extension for `FeatureCategory` in `Njord.Core`.
- Add `ToWireName()` exhaustive switch extension for `DomainKind` in `Njord.Core`.
- Replace `Category.ToString().ToLowerInvariant()` with `Category.ToWireName()` in `ManifestMappingExtensions`.
- Replace `d.Domain.ToString()` with `d.Domain.ToWireName()` in `PollWorkerMessageMappingExtensions`.
- Replace `t.ToString()` with `t.Location.Name` in `PollManager.OnTriggerImmediatePoll`.
- Add Theory tests for both new mapping extensions.

## Non-goals

- Not changing `PollingOptions.ResolvedInterval` which uses `domain.ToString()` for config key lookup -- this is a config-binding boundary where the string must match the appsettings.json key name.
- No API budget impact: no polling changes.

## Capabilities

### New Capabilities

- `wire-text-mappings`: Explicit exhaustive switch mappings for enum-to-wire-text conversions replacing ToString() calls.

### Modified Capabilities

(none)

## Impact

- `Njord.Core/Domain/FeatureCategoryMappingExtensions.cs` -- new file
- `Njord.Core/DomainKindWireMappingExtensions.cs` -- new file
- `Njord.Grpc/Mapping/ManifestMappingExtensions.cs` -- use ToWireName()
- `Njord.Polling/PollWorkerMessageMappingExtensions.cs` -- use ToWireName()
- `Njord.Polling/PollManager.cs` -- use Location.Name
- `Njord.Core.Tests/` -- new mapping tests
