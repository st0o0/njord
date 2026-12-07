## Context

After Phase 1 and 2, njord delivers confidence signals, forecast stability, and composite scores with time windows via gRPC. ha-njord maps these to HA entities. The last step is making these signals easy to use through HA automation blueprints -- pre-built templates users import and configure with their own entity IDs.

### Applicable Anvil pages

- No Anvil C# conventions apply (this change is YAML blueprints and Python ha-njord mapping, not C#).

## Goals / Non-Goals

**Goals:**
- 4 HA automation blueprints demonstrating njord's unique capabilities.
- ha-njord attribute mapping for confidence, stability, and window fields.
- Documentation on the njord docs site for each blueprint.

**Non-Goals:**
- njord-native action entities (this uses HA-native blueprints instead).
- HA add-on or HACS integration for blueprints (users import YAML directly).
- Blueprint exchange / community listing (future).

## Decisions

### D1: Blueprints as static YAML in docs/blueprints/

**Choice:** Blueprint YAML files live in the njord repo under `docs/blueprints/`. They are static files, not generated.

**Alternatives considered:**
- *In ha-njord repo*: Blueprints are HA-native, not Python code. They reference njord entity patterns, so they belong with njord docs.
- *Blueprint exchange*: Requires a separate submission process. Start local, publish later.

**Rationale:** Blueprints are documentation artifacts. They describe how to use njord's signals. The docs site can render them alongside usage guides.

### D2: ha-njord attribute mapping via entity_attributes

**Choice:** ha-njord already maps gRPC entity state to HA entities. The confidence, stability, and window fields arrive as part of the gRPC EntityStateUpdate. ha-njord needs to extract these into HA entity attributes.

The gRPC proto delivers these fields in the typed value oneofs (AlertValue.confidence, ScoreValue.best_start, TrendValue.overall etc.). ha-njord's entity mapping layer reads the proto fields and sets them as HA entity extra_state_attributes.

**Rationale:** No new protocol needed. The proto already carries all the data; ha-njord just needs to surface it.

### D3: Blueprint inputs use HA native input types

**Choice:** Blueprints use HA's `input` section with `selector` for entity picking, number for thresholds, and action for configurable responses. This is standard HA blueprint practice.

**Rationale:** Maximum compatibility and user familiarity.

## Risks / Trade-offs

**[Risk] Blueprint YAML syntax evolves across HA versions** → Mitigation: Target HA 2024.1+ blueprint format which is stable. Document minimum HA version.

**[Risk] ha-njord attribute naming must match what blueprints reference** → Mitigation: Define attribute names in the ha-njord-attributes spec. Blueprints and ha-njord are co-designed.

**[Risk] Users may not discover blueprints** → Mitigation: Document in njord docs, link from ha-njord README, and add a "Blueprints" section to the VitePress site navigation.

## Open Questions

- Should blueprints be importable via URL (hosted on the docs site) or only via copy-paste? URL import is more convenient but requires the docs site to serve raw YAML. Recommend URL import with a fallback copy-paste section.
