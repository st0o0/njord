## Why

Every test project repeats the same 5 items (OutputType, IsTestProject, xunit/MTP packages, Using Xunit, xunit.runner.json). Centralizing them in Directory.Build.props removes ~15 lines from each of 11 test projects. The .slnx carries unnecessary x86/x64 platform configs, and the host project has a legacy empty Folder include.

## What Changes

- Extend the existing `Contains('Tests')` block in `Directory.Build.props` to set `OutputType`, `IsTestProject`, common test `PackageReference`s, `Using Include="Xunit"`, and `xunit.runner.json` Content. Exclude `Njord.Tests.Shared` (not a test runner).
- Remove the centralized items from all 11 test .csproj files.
- Remove the `x64` and `x86` Platform entries from `Njord.slnx`.
- Remove `<Folder Include="data\" />` from `Njord/Njord.csproj`.

## Non-goals

- Centralizing project-specific packages (Akka.Hosting.TestKit, Verify.XunitV3, etc.).
- No API budget impact.

## Capabilities

### New Capabilities

- `msbuild-test-centralization`: Centralize test project boilerplate in Directory.Build.props.

### Modified Capabilities

(none)

## Impact

- `src/Directory.Build.props` -- extended test block
- 11 test `.csproj` files -- remove boilerplate
- `src/Njord.slnx` -- remove platform configs
- `src/Njord/Njord.csproj` -- remove empty Folder include
