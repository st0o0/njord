## Context

`OpenMeteoGateway` creates a `CancellationTokenSource` (`_stopped`) to signal stream cancellation when the actor stops. PostStop currently only cancels it.

## Goals / Non-Goals

**Goals:**
- Add Dispose() call after Cancel() in PostStop.

**Non-Goals:**
- Refactoring to a using pattern (the CTS must live across the actor's lifetime, not a single method scope).

## Decisions

**Convert expression-bodied PostStop to block body**: The single-expression `=> _stopped.Cancel()` becomes a block with two statements. This is the minimal change.

## Risks / Trade-offs

No risks. Cancel + Dispose is strictly better than Cancel alone. Dispose after Cancel is safe per .NET documentation.
