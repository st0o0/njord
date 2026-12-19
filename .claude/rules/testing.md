---
paths:
  - "src/Njord.*Tests/**"
  - "src/Njord.Tests.Shared/**"
---

# Testing

### Tests (Njord-specific extensions)

Base assertion and test philosophy rules: see Anvil Testing conventions. Njord-specific patterns:

- Layout mirrors production 1:1: `Foo.cs` -> `FooTests.cs`, `FooState.cs` -> `FooStateTests.cs`.
  Topic splits (`FooRetryTests`) only when one file gets large. Names are `Snake_case_sentences`.
- Actor tests derive from `Akka.Hosting.TestKit.TestKit`. Collaborators are `CreateTestProbe()` probes
  registered in `ActorRegistry.For(Sys).Register<IMarker>(probe)` (register every marker the actor
  resolves). Create the actor with
  `Sys.ActorOf(Props.Create(() => new X(...)))`; never `resolver.Props<T>()`, never an `ActorSystem` by hand.
  Never reuse an actor name after `GracefulStop`.
- State records are tested as plain xUnit `<Name>StateTests` (3-5 facts: Apply, ProcessCommand,
  snapshot round trip); actors test message routing and lifecycle only.
- Retry-backoff tests pass a short `BackoffPolicy`.
- `FakeTimeProvider` or a fixed timestamp, never `DateTime.UtcNow`.
- NSubstitute only for plain interfaces (never actors, use probes): `Received(1)` with `Arg.Is`.
- No `!.` except `JsonNode` indexers. Pass `TestContext.Current.CancellationToken` (xUnit1051 is an error).
- No data-only, constructor, property or DI-wiring tests.
- `Njord.IntegrationTests` use a fixture with probes. `Njord.Tests.Shared` stays small
  (options monitor, builders, fakes). Verify snapshots only for persistence records.
- After any change run ALL test projects (snapshot tests catch breaks elsewhere).
