## Why

Phase 1 gives njord real confidence signals; Phase 2 gives composite scores with time windows. But the user still has to figure out *how* to wire these into HA automations. The last-mile problem: njord delivers excellent signals, but most HA users won't discover `attribute.confidence` or `attribute.best_start` on their own. HA Blueprints are pre-built automation templates that users import with one click and configure with their own entity IDs. Shipping blueprints that showcase njord's unique signals (confidence-gated alerts, window-based scheduling, composite scores) closes the loop from "data" to "action".

Depends on: `forecast-confidence-and-stability` (Phase 1) and `composite-assessment-scores` (Phase 2).

## What Changes

- Create a set of **HA automation blueprints** in the njord docs site that users can import into their Home Assistant instance.
- Blueprints demonstrate patterns that only njord enables:
  1. **Confidence-gated alert**: Trigger an action only when an alert is active AND confidence is above a user-chosen threshold.
  2. **Weather window scheduler**: Schedule an action (e.g. "run sprinklers", "open windows") during the best window identified by a composite score.
  3. **Forecast stability guard**: Delay an automation when forecast stability is Volatile (wait for the next poll before acting).
  4. **Composite day planner**: Send a morning notification summarizing the day's outdoor/garden/exercise scores with best windows.
- Blueprints live in `docs/blueprints/` as YAML files and are documented on the VitePress docs site.
- ha-njord exposes the blueprint-relevant attributes (confidence, best_start, best_hours, stability) on its entities. This may require ha-njord entity attribute mapping updates.
- No njord service code changes (all signals already delivered via gRPC from Phase 1+2).

## Capabilities

### New Capabilities
- `automation-blueprints`: HA automation blueprint YAML files with documentation, covering confidence-gated alerts, window scheduling, stability guards, and day planning notifications.
- `ha-njord-attributes`: Ensure ha-njord maps confidence, stability, and window attributes from njord gRPC entities to HA entity attributes.

### Modified Capabilities
(none)

## Impact

- `docs/blueprints/`: new directory with blueprint YAML files.
- `docs/`: VitePress pages documenting blueprints and usage patterns.
- `ha-njord` (D:\GIT\ha-njord): entity attribute mapping for confidence, stability, best_start, best_hours.
- No njord service changes.
- No proto changes.

## Non-goals

- njord-native action entities (deferred to a potential future change).
- Dynamic blueprint generation (blueprints are static YAML).
- HA add-on packaging (blueprints are standalone importable files).
- No budget impact.
