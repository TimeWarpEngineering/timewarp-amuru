# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru.
Filter: (all)
Outdated:
  ModelContextProtocol 2.4.1 -> 2.5.0 (dev-only: tests/timewarp-amuru/single-file-tests/json-rpc/mcp-stdio-server/mcp-stdio-server.cs)
  TimeWarp.Jaribu 1.0.0-beta.23 -> 1.0.0-beta.25 (dev-only: tests/timewarp-amuru/Directory.Build.props)
  TimeWarp.Ramani 1.0.0-beta.34 -> 1.0.0-beta.36 (library: source/timewarp-amuru/timewarp-amuru.csproj has no PrivateAssets=all)
  TimeWarp.Nuru 4.0.0-beta.27 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.27 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  Roslynator.Analyzers 5.0.1 -> 5.1.0 (dev-only: PrivateAssets=all on Directory.Build.props)
  Roslynator.CodeAnalysis.Analyzers 5.0.1 -> 5.1.0 (dev-only: PrivateAssets=all on Directory.Build.props)
  Roslynator.Formatting.Analyzers 5.0.1 -> 5.1.0 (dev-only: PrivateAssets=all on Directory.Build.props)
  Microsoft.CodeAnalysis.CSharp.CodeStyle 5.12.0 -> 5.13.0 (dev-only: PrivateAssets=all on Directory.Build.props)
  Microsoft.CodeAnalysis.CSharp 5.12.0 -> 5.13.0 (dev-only: PrivateAssets=all on source/timewarp-amuru-analyzers/timewarp-amuru-analyzers.csproj)
Bump the dev-only pins in this same task, so one release carries them.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

Version: set <Version> in source/Directory.Build.props from 3.0.0-beta.17 to 3.0.0-beta.18 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

- Minted by ganda task wave run 20261223T000515Z-1aec6b
- Wave plan: release 3.0.0-beta.18

## Resume note

2026-12-23

```text
Resume this parked task after SDK Roslyn ceiling 172 merged in PR 167. Merge latest origin/master into this same claimed branch without rebasing. Explicitly restore Microsoft.CodeAnalysis.CSharp and Microsoft.CodeAnalysis.CSharp.CodeStyle to 5.12.0; the ceiling does not undo old staged pins. Keep the other eligible dependency upgrades, including Ramani and other wave pins, and preserve ganda repo audit --fix baseline. Keep product version 3.0.0-beta.18 as planned by wave 20261223T000515Z-1aec6b. Verify a fresh scoped dry run holds both pins, then build, run applicable tests and audit, record outcomes, and walk through review, CI and merge. No release, no wave resume, no duplicate walk.
```
