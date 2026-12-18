# ADR-0001: Target framework and minimum platforms

- Status: Accepted
- Date: 2026-12-18
- Issue: P0-01 Solution skeleton and project layout

## Context

AugerShell is a C# and Avalonia desktop app for macOS and Windows, with Linux as a stretch goal. The plan defaulted to .NET 10 (LTS) unless .NET 11 was confirmed to work for Avalonia and every dependency.

Checked on 2026-12-18:

- .NET 11 SDK 11.0.100 is released. .NET 11 is a Standard Term Support release.
- Avalonia 12.2.2 ships a `net10.0` build, which runs on .NET 11. The whole solution builds and its tests pass on `net11.0`.
- LibGit2Sharp 0.32.0 ships a `net8.0` build, which runs on .NET 11.
- Avalonia 12 lists Windows 11 and macOS 14 or newer as supported.

## Decision

- Every project targets **`net11.0`**. The SDK is pinned in `global.json` (11.0.100, rolling forward to later feature bands).
- The framework is set once in the root `Directory.Build.props`. Package versions are pinned in `Directory.Packages.props`.
- Minimum supported platforms:
  - **macOS 14 Sonoma** or newer, Apple Silicon and Intel.
  - **Windows 11 22H2** or newer, x64 and Arm64. Windows 10 is not supported.
  - Linux x64 is best effort.
- Git: the latest git release is expected. The exact minimum version and its check are set in P1-02.

## Consequences

- .NET 11 is STS, so support is shorter than an LTS release. Plan to move to .NET 12 (LTS, due November 2027) through a dedicated issue, with this ADR superseded.
- Avalonia and other dependencies that target an older .NET still run on .NET 11. A dependency that cannot run on .NET 11 must be raised as a question, not worked around.
- Platform projects use plain `net11.0` for now so that all projects build on every OS. OS-specific target frameworks can be introduced in P1-05 if native interop needs them.
