# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Build.Tasks 2.0.1-beta.1 -> 2.0.1-beta.2 (dev-only: PrivateAssets=all on Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.2 -> 2.0.0-beta.3 (library: source/timewarp-amuru/timewarp-amuru.csproj has no PrivateAssets=all; a dev-only reference does not relax this pin)
  TimeWarp.Amuru 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: this repo produces this package)
  TimeWarp.Amuru.Tools 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: this repo produces this package)
Bump the dev-only pins in this same task, so one release carries them.
Edit Directory.Packages.props in this repo only.

Version: set <Version> in source/Directory.Build.props from 3.0.0-beta.11 to 3.0.0-beta.12 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Goal (implementer restatement)

Move the four outdated TimeWarp pins onto the packages already published on NuGet, and cut the next prerelease so the wave can release this repo after merge.

Acceptance:

- `Directory.Packages.props` pins `TimeWarp.Build.Tasks` at `2.0.1-beta.2`, `TimeWarp.Terminal` at `2.0.0-beta.3`, and the hook self pins `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` at the published `3.0.0-beta.11`. No other package pin moves.
- `<Version>` in `source/Directory.Build.props` is `3.0.0-beta.12`, with a `-beta.N` suffix.
- Both packable `PublicAPI.Unshipped.txt` files are already only `#nullable enable`, so this version-bump pull request has no unshipped lines to promote into `PublicAPI.Shipped.txt`.
- The library still builds against Terminal `2.0.0-beta.3`, the runfiles that call Terminal still pass, and `ganda repo audit` passes.

## Checklist

- [x] `TimeWarp.Build.Tasks` is `2.0.1-beta.2`, `TimeWarp.Terminal` is `2.0.0-beta.3`, and the self pins are `3.0.0-beta.11`
- [x] `<Version>` is `3.0.0-beta.12`
- [x] Public API unshipped files were already header-only, so nothing was promoted
- [x] Build, covering runfiles, and `ganda repo audit` pass

## Results

`Directory.Packages.props` pins `TimeWarp.Build.Tasks` at `2.0.1-beta.2` (was `2.0.1-beta.1`), `TimeWarp.Terminal` at `2.0.0-beta.3` (was `2.0.0-beta.2`), and the hook self pins `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` at `3.0.0-beta.11` (were `3.0.0-beta.10`). NuGet already lists each of those versions. No other `PackageVersion` moved. The self pins stay on the published beta.11 packages the git hooks restore. The version being cut is beta.12, which is not on NuGet yet.

`<Version>` in `source/Directory.Build.props` is `3.0.0-beta.12`. Both packable `PublicAPI.Unshipped.txt` files were already only `#nullable enable`, so no lines moved into `PublicAPI.Shipped.txt`.

### How to validate

Smoke: `grep -nE 'TimeWarp\.(Build\.Tasks|Terminal|Amuru|Amuru\.Tools)' Directory.Packages.props && grep -n '<Version>' source/Directory.Build.props && ./bin/dev check-version`

Expect: Build.Tasks `2.0.1-beta.2`, Terminal `2.0.0-beta.3`, Amuru and Amuru.Tools `3.0.0-beta.11`, `<Version>3.0.0-beta.12</Version>`, and "Version in source is new — safe to release."

Gates:

- `./bin/dev build` — succeeded, 0 warnings, 0 errors; packages built as `TimeWarp.Amuru.3.0.0-beta.12.nupkg` and `TimeWarp.Amuru.Tools.3.0.0-beta.12.nupkg`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/repo-services/repo-clean-service.cs` — 5 passed. This runfile covers `RepoCleanService`, which takes `ITerminal`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-result.large-output.cs` — 4 passed. This runfile covers `CommandResult` writing through `TimeWarpTerminal.Default`.
- `./bin/dev check-version` — source `3.0.0-beta.12`, latest NuGet `3.0.0-beta.11`, "Version in source is new — safe to release."
- `ganda repo audit` — pass, 42 passed, 0 failed, 1 warning: `vscode-window-icon` (pre-existing advisory). Exit 0.

### Review

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: `clean`.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Session

- Minted by ganda task wave run 20261128T223459Z-6b848e
- Four TimeWarp pins and `<Version>` updated in this walk. Unshipped public API files were already header-only.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-29T00:01:07Z
- Review oracle: claude (claude-opus-5-5), effort 1, roster general, max-turns 80, round 1 disposition clean — 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session d34de398-4e88-479c-b1c8-f95955347c9f, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-29T00:02:11Z

## Review

- Round 1: Done
