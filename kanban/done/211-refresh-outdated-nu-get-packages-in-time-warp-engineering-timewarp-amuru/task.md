# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru.
Filter: TimeWarp.Ramani*
Outdated:
  TimeWarp.Ramani 1.0.0-beta.39 -> 1.0.0-beta.40 (library: source/timewarp-amuru/timewarp-amuru.csproj has no PrivateAssets=all)
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

Version: set <Version> in source/Directory.Build.props from 3.0.0-beta.22 to 3.0.0-beta.23 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

- Minted by ganda task wave run 20261230T180851Z-555488
- Wave plan: release 3.0.0-beta.23
