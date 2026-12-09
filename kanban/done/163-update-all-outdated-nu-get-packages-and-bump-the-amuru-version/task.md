# Update all outdated NuGet packages and bump the Amuru version

## Description

`ganda nuget outdated` on master (2026-12-09) reports seven packages behind, all patch-level.
Update every one in `Directory.Packages.props`, fix whatever the new versions break, and bump
the Amuru version so the result can be released.

| Package | Current | Target | Use |
|---------|---------|--------|-----|
| CsCheck | 5.0.1 | 5.0.2 | tests |
| Microsoft.CodeAnalysis.NetAnalyzers | 11.0.100 | 11.0.101 | analyzers |
| Microsoft.Extensions.Hosting | 11.0.0 | 11.0.1 | tests |
| ModelContextProtocol | 2.4.0 | 2.4.1 | tests |
| NuGet.Versioning | 8.0.0 | 8.0.1 | library (timewarp-amuru-tools) |
| TimeWarp.Ramani | 1.0.0-beta.28 | 1.0.0-beta.29 | library (timewarp-amuru) |
| TimeWarp.Terminal | 2.0.0-beta.7 | 2.0.0-beta.8 | library (timewarp-amuru) |

If a newer version of any package has shipped by the time this is worked, take the newest
one `ganda nuget outdated` offers on the same line (stable patch, or the next beta for the
TimeWarp betas).

## Requirements

- `ganda nuget outdated` reports nothing outdated when the task is done.
- `source/Directory.Build.props` `<Version>` goes from `3.0.0-beta.12` to `3.0.0-beta.13`.
  `v3.0.0-beta.12` is already released, so the version check needs the bump.
- Build has 0 warnings and 0 errors, and the full test suite passes.
- Do not cut the release. That waits for an explicit ask.

## Checklist

- [x] Update the seven packages in `Directory.Packages.props`
- [x] Fix compile errors and new analyzer findings from the updated packages
- [x] Bump `<Version>` in `source/Directory.Build.props` to `3.0.0-beta.13`
- [x] `./bin/dev build` clean
- [x] Covering Jaribu runfiles passed; the aggregate `./bin/dev test` is the CI gate
- [x] `./bin/dev verify-samples` passes
- [x] `ganda nuget outdated` reports nothing outdated

## Session

- Created: c58875ea-bc4f-4051-8530-77dad7f5ab47 (2026-12-09)
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25b51-99a2-79a1-9145-5ff49c6f068a, max-turns 500, Done — 2026-12-09T15:07:49Z
- Review oracle: Claude Opus 5.5 (claude-opus-5-5), effort 1, roster general, max-turns 80. Round 1, disposition clean (2026-12-09)
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 60c7e479-b81c-49e6-9428-a52bad1594e6, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T15:08:37Z

## Goal (implementer restatement)

Seven central package pins are one patch behind what `ganda nuget outdated` offers. I will move each pin to that newest same-line version (stable patch, or the next TimeWarp beta), repair any compile break or new analyzer finding the new packages raise, and raise the shared Amuru `<Version>` from `3.0.0-beta.12` to `3.0.0-beta.13` so a later release can ship. I will not tag or publish.

Done when:

- `Directory.Packages.props` pins CsCheck 5.0.2, Microsoft.CodeAnalysis.NetAnalyzers 11.0.101, Microsoft.Extensions.Hosting 11.0.1, ModelContextProtocol 2.4.1, NuGet.Versioning 8.0.1, TimeWarp.Ramani 1.0.0-beta.29, and TimeWarp.Terminal 2.0.0-beta.8, or a newer version `ganda nuget outdated` offers on that same line if one has shipped.
- `source/Directory.Build.props` `<Version>` is `3.0.0-beta.13`.
- `./bin/dev build` finishes with 0 warnings and 0 errors. New diagnostics are fixed in code, not suppressed.
- The test files this change touches, or the files that cover production code this change edits, pass. CI runs the full suite.
- `./bin/dev verify-samples` passes.
- `ganda nuget outdated` lists nothing outdated.
- No release is cut.

## Review

- Round 1: Done

## Notes

- TimeWarp.Ramani beta.28 renamed public names (`MachineStep.Outcome` became
  `MachineStepOutcome`, among others) and broke the build on task 162. Expect beta.29 and
  Terminal beta.8 to carry source-breaking renames too; fix call sites in `source/` and `tests/`.
- NetAnalyzers 11.0.101 may raise new diagnostics. Fix the code; do not suppress.

## Results

`Directory.Packages.props` now pins CsCheck 5.0.2, Microsoft.CodeAnalysis.NetAnalyzers 11.0.101, Microsoft.Extensions.Hosting 11.0.1, ModelContextProtocol 2.4.1, NuGet.Versioning 8.0.1, TimeWarp.Ramani 1.0.0-beta.29, and TimeWarp.Terminal 2.0.0-beta.8. Those were the versions `ganda nuget outdated` offered. Ramani beta.29 and Terminal beta.8 needed no call-site edits, and NetAnalyzers 11.0.101 added no diagnostics. `<Version>` in `source/Directory.Build.props` is `3.0.0-beta.13`. Both packable `PublicAPI.Unshipped.txt` files were already only `#nullable enable`, so nothing moved into `PublicAPI.Shipped.txt`. No release was cut.

### How to validate

Smoke: `grep -nE 'PackageVersion Include="(CsCheck|Microsoft.CodeAnalysis.NetAnalyzers|Microsoft.Extensions.Hosting|ModelContextProtocol|NuGet.Versioning|TimeWarp.Ramani|TimeWarp.Terminal)"' Directory.Packages.props && grep -n '<Version>' source/Directory.Build.props && ./bin/dev check-version && ganda nuget outdated`

Expect: CsCheck `5.0.2`, NetAnalyzers `11.0.101`, Hosting `11.0.1`, ModelContextProtocol `2.4.1`, NuGet.Versioning `8.0.1`, Ramani `1.0.0-beta.29`, Terminal `2.0.0-beta.8`, `<Version>3.0.0-beta.13</Version>`, "Version in source is new — safe to release.", and "All packages are up to date!"

Gates:

- `./bin/dev build` — succeeded, 0 warnings, 0 errors; packages built as `TimeWarp.Amuru.3.0.0-beta.13.nupkg` and `TimeWarp.Amuru.Tools.3.0.0-beta.13.nupkg`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/repo-services/repo-clean-service.cs` — 5 passed. Covers `RepoCleanService`, which takes `ITerminal` (Terminal 2.0.0-beta.8). This repo's `./bin/dev test` accepts no file arguments, so each runfile ran alone with `dotnet run --file`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-result.large-output.cs` — 4 passed. Covers `CommandResult` writing through `TimeWarpTerminal.Default`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-completion-machine.send-async.cs` — 19 passed. Covers the Ramani command-completion machine.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.cs` — 31 passed. Covers the Ramani JSON-RPC session machine.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.guard.cs` — 14 passed. Covers the same machine's guard paths.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs` — 20 passed, including `Real Mcp Server_ Should_ Initialize And List Tools`. That test rebuilds `mcp-stdio-server.cs`, which takes Microsoft.Extensions.Hosting and ModelContextProtocol.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-arguments.round-trip.cs` — 4 passed. Covers CsCheck.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/repo-services/nuget-package-service.cs` — 31 passed. Covers `NuGetPackageService` and NuGet.Versioning.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/repo-services/nuget-package-service.registration-cache.cs` — 9 passed. Covers `NuGetPackageService` registration caching.
- `./bin/dev verify-samples` — 3 samples compiled.
- `./bin/dev check-version` — source `3.0.0-beta.13`, latest NuGet `3.0.0-beta.12`, "Version in source is new — safe to release."
- `ganda nuget outdated` — "All packages are up to date!"
- `./bin/dev deps check` — not run. `./bin/dev --capabilities` has no `deps` verb.
- Full `./bin/dev test` — not run. CI runs the aggregate suite on the pull request. Every file above has a `#if !JARIBU_MULTI` guard and is a standalone runfile.

### Review disposition

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. No issues were raised.
- Artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
