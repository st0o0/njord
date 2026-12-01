## Context

Mechanical MSBuild cleanup: centralizing repeated test boilerplate and removing obsolete configuration.

## Goals / Non-Goals

**Goals:**
- Remove ~15 duplicated lines from each of 11 test .csproj files by moving them to Directory.Build.props.
- Remove stale x86/x64 platform configs from .slnx.
- Remove legacy empty Folder include from host .csproj.

**Non-Goals:**
- Centralizing project-specific packages.

## Decisions

**Condition for test runner projects**: Use `$(MSBuildProjectName.Contains('Tests')) AND !$(MSBuildProjectName.EndsWith('.Shared'))` to exclude Njord.Tests.Shared, which is a shared library, not a test runner.

## Risks / Trade-offs

Low risk. If a future non-test project accidentally contains "Tests" in its name, it would inherit test boilerplate. The `.Shared` exclusion handles the known case.
