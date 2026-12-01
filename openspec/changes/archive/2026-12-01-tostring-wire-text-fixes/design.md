## Context

Three production sites use `ToString()` on enums/records for wire text, violating the project convention of explicit switch mappings.

## Goals / Non-Goals

**Goals:**
- Replace all enum-to-wire ToString() calls with exhaustive switch mappings.
- Replace PollTarget.ToString() with the meaningful property access.

**Non-Goals:**
- Not touching `PollingOptions.ResolvedInterval` -- config key lookup via ToString() is correct at that boundary.
- Not consolidating with the existing `DomainKindMappingExtensions.ToTelemetryTag()` in OpenMeteo -- different concern (telemetry tags use hyphens, wire names don't).

## Decisions

**Separate wire name extensions from telemetry tag extensions**: `DomainKindMappingExtensions` in OpenMeteo maps to telemetry tags ("air-quality" with hyphens). The new wire name mapping in Core uses plain lowercase ("airquality"). Different formats serve different consumers. Naming: `DomainKindWireMappingExtensions` in Core to avoid a name collision with the OpenMeteo class.

**Extension methods in Core**: Both `FeatureCategory` and `DomainKind` are defined in Core, so their wire mappings belong there too. Consumers in Grpc and Polling reference Core.

## Risks / Trade-offs

No risks. Mechanical replacement with the same string values currently produced by ToString().ToLowerInvariant() / ToString().
