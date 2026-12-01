## Context

The OTel resource currently sets `service.name` and `service.version` but no `service.instance.id`. In Docker, `Environment.MachineName` returns the container ID (short hostname), which is unique per replica.

## Goals / Non-Goals

**Goals:**
- Add `service.instance.id` using `Environment.MachineName`.

**Non-Goals:**
- Migrating static Meter to IMeterFactory (not feasible with Akka actor telemetry pattern).
- Adding distributed tracing (separate feature).

## Decisions

**Use `Environment.MachineName`**: Returns the container hostname in Docker, the machine name on bare metal. This is the OTel SDK's recommended default for `service.instance.id`. No additional dependency needed.

## Risks / Trade-offs

None. Additive metadata change.
