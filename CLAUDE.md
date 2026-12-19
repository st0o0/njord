# CLAUDE.md

@AGENTS.md

## Workflow

Changes go through OpenSpec: `/opsx:explore` to think - `/opsx:propose` to create
a change (proposal/design/specs/tasks) - `/opsx:apply` to implement - `/opsx:archive`.
Implementation is TDD.

## Language

All code, specs, docs, and communication in English.

## Skill routing

### Project skills (njord-specific)

- `e2e-test` - Full-stack check (njord + ha-njord + Home Assistant) via Docker Compose.
- `soak-test` - Stability run against the Docker stack (4h accelerated or 48h real-cycle) with container restart.

### Akka.NET conventions

The Anvil pages for actor design, state, messaging, persistence, streams, supervision and cluster are binding
(see AGENTS.md, Conventions reference). If the `anvil` Claude Code plugin is installed it hands the page over on the first edit per
topic; otherwise read it yourself. Njord overrides are in `.claude/rules/backend-conventions.md`, section Akka.

### Plugin skills

- Akka.NET: `dotnet-skills:akka-best-practices`, `dotnet-skills:akka-hosting-actor-patterns`,
  `dotnet-skills:akka-testing-patterns`, `dotnet-skills:akka-net-specialist` (agent).
  Where a plugin skill disagrees with AGENTS.md (entity actors, actor creation), AGENTS.md wins.
- Actor patterns: `dotnet-skills:csharp-concurrency-patterns`,
  `dotnet-skills:dotnet-concurrency-specialist` (agent)
- C# coding: `dotnet-skills:csharp-coding-standards`, `dotnet-skills:csharp-type-design-performance`
- Testing: `dotnet-skills:testcontainers`, `dotnet-skills:snapshot-testing` (Verify)
- Project structure: `dotnet-skills:project-structure`, `dotnet-skills:package-management`
- DI / Config: `dotnet-skills:microsoft-extensions-dependency-injection`,
  `dotnet-skills:microsoft-extensions-configuration`
- Serialization: `dotnet-skills:serialization`
- OpenTelemetry: `dotnet-skills:opentelementry-dotnet-instrumentation`
