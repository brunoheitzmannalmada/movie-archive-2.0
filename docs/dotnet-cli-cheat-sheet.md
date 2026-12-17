# .NET CLI Cheat Sheet

Movie Archive 2.0 · .NET 10 · xUnit · Bash (Linux/macOS)

Run the following commands from the repository root unless otherwise noted.

## 1. Environment and solution

```bash
dotnet --info
dotnet --list-sdks
dotnet --list-runtimes
dotnet new list
dotnet sln MovieArchive.slnx list
dotnet nuget list source
```

## 2. Restore, build and run

```bash
dotnet restore MovieArchive.slnx
dotnet build MovieArchive.slnx
dotnet build MovieArchive.slnx --no-restore
dotnet run --project backend/src/MovieArchive.Api/MovieArchive.Api.csproj
```

If package restoration stalls due to IPv6 connectivity issues, the following process-scoped workaround can be used for troubleshooting. It does not change the operating system's network configuration.

```bash
DOTNET_SYSTEM_NET_DISABLEIPV6=1 dotnet restore MovieArchive.slnx
DOTNET_SYSTEM_NET_DISABLEIPV6=1 dotnet restore MovieArchive.slnx --verbosity normal --tl:off
```

## 3. Testing (xUnit / VSTest)

```bash
# Run all tests
dotnet test MovieArchive.slnx --no-restore

# Run tests in a specific project
dotnet test backend/tests/MovieArchive.Domain.Tests/MovieArchive.Domain.Tests.csproj --no-restore

# Run tests whose fully qualified name contains MovieTests
dotnet test MovieArchive.slnx --no-restore --filter 'FullyQualifiedName~MovieTests'

# List discovered tests
dotnet test MovieArchive.slnx --no-restore --list-tests

# Rerun tests without rebuilding (also skips restore)
dotnet test MovieArchive.slnx --no-build

# Collect code coverage using coverlet.collector
dotnet test MovieArchive.slnx --no-restore --collect 'XPlat Code Coverage'
```

## 4. Create a project and add it to the solution

Example: create a test project for the Application layer.

```bash
dotnet new xunit \
  -n MovieArchive.Application.Tests \
  -o backend/tests/MovieArchive.Application.Tests \
  --framework net10.0 --no-restore

dotnet sln MovieArchive.slnx add \
  backend/tests/MovieArchive.Application.Tests/MovieArchive.Application.Tests.csproj
```

Example: set up a standalone coding kata in a separate directory using the .NET 10 SDK.

```bash
dotnet new sln -n Kata
dotnet new classlib -n Kata.Core --framework net10.0 --no-restore
dotnet new xunit -n Kata.Tests --framework net10.0 --no-restore
dotnet sln Kata.slnx add Kata.Core/Kata.Core.csproj Kata.Tests/Kata.Tests.csproj
dotnet add Kata.Tests/Kata.Tests.csproj reference Kata.Core/Kata.Core.csproj
dotnet test Kata.slnx
```

## 5. Project references

Syntax: `dotnet add <CONSUMING_PROJECT> reference <REFERENCED_PROJECT>`.

```bash
dotnet add \
  backend/tests/MovieArchive.Application.Tests/MovieArchive.Application.Tests.csproj \
  reference \
  backend/src/MovieArchive.Application/MovieArchive.Application.csproj
```

The first project depends on the second. Adding a project to a solution and adding a project reference are separate operations.

Alternative noun-first syntax available in .NET 10:

```bash
dotnet reference add \
  backend/src/MovieArchive.Application/MovieArchive.Application.csproj \
  --project backend/tests/MovieArchive.Application.Tests/MovieArchive.Application.Tests.csproj
```

## 6. NuGet packages

```bash
# Example: add Moq to the Application test project
dotnet add backend/tests/MovieArchive.Application.Tests/MovieArchive.Application.Tests.csproj package Moq

# List packages in the solution
dotnet list MovieArchive.slnx package
```

## 7. Useful options

| Option | Description |
|---|---|
| `-n` | Project or solution name when creating a template |
| `-o` | Output directory |
| `--framework net10.0` | Target framework |
| `--no-restore` | Skip implicit package restoration |
| `--no-build` | Skip building; for `dotnet test`, also implies `--no-restore` |
| `--filter` | Select tests to run |
| `--verbosity normal` | Display normal-verbosity diagnostic output |
| `--tl:off` | Disable the Terminal Logger |

## 8. Git commands

```bash
git status
git branch --show-current
git log -5 --oneline
git diff --stat
git diff --cached --stat
```

## References

- [.NET CLI documentation](https://learn.microsoft.com/dotnet/core/tools/)

The Application test project, Moq installation and standalone kata commands are illustrative examples, not prerequisites for building the existing solution. Run a restore after creating projects or changing dependencies before using `--no-restore`.

## JWT Authentication (Local Development)

### Create an administrator JWT

```bash
dotnet user-jwts create \
  --project backend/src/MovieArchive.Api/MovieArchive.Api.csproj \
  --name Bruno \
  --role Admin \
  --audience movie-archive-api \
  --valid-for 1h
```

### Create a regular user JWT

```bash
dotnet user-jwts create \
  --project backend/src/MovieArchive.Api/MovieArchive.Api.csproj \
  --name Visitor \
  --role User \
  --audience movie-archive-api \
  --valid-for 1h
```

### List generated JWTs

```bash
dotnet user-jwts list \
  --project backend/src/MovieArchive.Api/MovieArchive.Api.csproj
```

These tokens are intended for local development and testing only.
Never commit JWTs or signing keys to the repository.


## NuGet Dependency Management and Security Auditing

### Inspect a package dependency graph

Identify why a direct or transitive package is included in a project.

```bash
dotnet nuget why \
  backend/src/MovieArchive.Api/MovieArchive.Api.csproj \
  Microsoft.Bcl.Cryptography
```

### List direct and transitive dependencies

```bash
dotnet list MovieArchive.slnx package \
  --include-transitive
```

### Audit packages for known vulnerabilities

```bash
dotnet list MovieArchive.slnx package \
  --vulnerable --include-transitive
```

### Force a restore with security auditing enabled

```bash
DOTNET_SYSTEM_NET_DISABLEIPV6=1 \
  dotnet restore MovieArchive.slnx \
  --force \
  --no-http-cache \
  -p:NuGetAudit=true \
  -p:NuGetAuditMode=all
```

