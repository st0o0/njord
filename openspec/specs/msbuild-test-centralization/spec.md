## ADDED Requirements

### Requirement: Test project boilerplate is centralized

Directory.Build.props SHALL define OutputType, IsTestProject, common test PackageReferences, Using Xunit, and xunit.runner.json Content for projects whose name contains "Tests" but does not end with ".Shared".

#### Scenario: Test runner project inherits boilerplate

- **WHEN** a test runner project (e.g. Njord.Core.Tests) is built
- **THEN** it SHALL receive OutputType=Exe, IsTestProject=true, xunit.v3.mtp-v2, CodeCoverage, Using Xunit, and xunit.runner.json from Directory.Build.props
- **THEN** its .csproj SHALL NOT contain these items

#### Scenario: Shared test library is excluded

- **WHEN** Njord.Tests.Shared is built
- **THEN** it SHALL NOT receive OutputType=Exe or IsTestProject=true from the centralized block

### Requirement: Solution has no unnecessary platform configs

#### Scenario: Only AnyCPU platform

- **WHEN** the .slnx solution is loaded
- **THEN** only "Any CPU" SHALL be listed as a platform

### Requirement: No legacy empty folder includes

#### Scenario: Host project has no Folder include

- **WHEN** Njord.csproj is loaded
- **THEN** it SHALL NOT contain `<Folder Include="data\" />`
