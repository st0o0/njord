## 1. Centralize test boilerplate

- [x] 1.1 Extend the test block in `src/Directory.Build.props` with OutputType, IsTestProject, common PackageReferences, Using Xunit, and xunit.runner.json. Exclude `.Shared` suffix.
- [x] 1.2 Remove centralized items from all 11 test .csproj files.

## 2. Solution and host cleanup

- [x] 2.1 Remove x64 and x86 Platform entries from `src/Njord.slnx`.
- [x] 2.2 Remove `<Folder Include="data\" />` from `src/Njord/Njord.csproj`.

## 3. Validation

- [x] 3.1 Build: `dotnet build Njord.slnx`
- [x] 3.2 Run all test suites
- [x] 3.3 Format check: `dotnet format Njord.slnx --verify-no-changes`
