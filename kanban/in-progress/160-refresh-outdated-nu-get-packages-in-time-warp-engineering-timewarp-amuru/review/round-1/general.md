# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** branch vs `master`: `Directory.Packages.props`, `source/Directory.Build.props`, kitchen `task.md`

## Summary

The change moves exactly the four pins the task names: `TimeWarp.Build.Tasks` 2.0.1-beta.1 → 2.0.1-beta.2, `TimeWarp.Terminal` 2.0.0-beta.2 → 2.0.0-beta.3, and the `.githooks` self pins `TimeWarp.Amuru` / `TimeWarp.Amuru.Tools` 3.0.0-beta.10 → 3.0.0-beta.11. It also sets `<Version>` to `3.0.0-beta.12` with a `-beta.N` suffix. No other `PackageVersion` moved. Both packable `PublicAPI.Unshipped.txt` files (`source/timewarp-amuru/public-api/`, `source/timewarp-amuru-tools/public-api/`) contain only `#nullable enable`, so there is nothing to promote. Risk is low. The only behavior change is the library's public dependency on Terminal beta.3, and the implementer records a clean build plus the two runfiles that exercise `ITerminal` / `TimeWarpTerminal.Default`.

The goal restatement matches the task. No misread.

Recorded gates: `## Results` and `### How to validate` cover build (0 warnings, beta.12 nupkgs), the two Terminal-touching runfiles, `check-version`, and `ganda repo audit` (exit 0). That covers this diff. Master is two commits ahead, and both touch only kanban `task.md`, so nothing conflicts with the product change.

## Issues

None.
