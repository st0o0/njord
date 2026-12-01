## Why

A codebase audit found that `OpenMeteoGateway.PostStop` calls `_stopped.Cancel()` but never `Dispose()` on the `CancellationTokenSource`. Best practice for CTS lifecycle is Cancel + Dispose to release the kernel timer and callback registrations immediately rather than relying on the finalizer.

## What Changes

- Add `_stopped.Dispose()` after `_stopped.Cancel()` in `OpenMeteoGateway.PostStop`.

## Non-goals

- Changing `FetchDomainFailed` from `string? Detail` to `Exception Cause`. This is a deliberate design choice: the failure originates in a stream stage where the exception is already handled and converted to a descriptive string. Carrying the original exception would require restructuring the stream error handling for no practical benefit.
- No API budget impact.

## Capabilities

### New Capabilities

- `cts-lifecycle`: Ensure CancellationTokenSource instances in actors follow the Cancel + Dispose pattern in PostStop.

### Modified Capabilities

(none)

## Impact

- `Njord.OpenMeteo/Gateway/OpenMeteoGateway.cs` -- one line change in PostStop
