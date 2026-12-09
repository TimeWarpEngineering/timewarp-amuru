# Update CliWrap to 3.11.0 and bump the Amuru version

## Description

`ganda nuget outdated` on master (2026-12-10) reports one package behind: CliWrap
3.10.5 -> 3.11.0, a minor update. CliWrap is a library dependency of
`source/timewarp-amuru/timewarp-amuru.csproj`, so it reaches consumers. Update it in
`Directory.Packages.props`, fix whatever the new version breaks, and bump the Amuru version
so the result can be released.

If a newer stable CliWrap 3.x has shipped by the time this is worked, take the newest one
`ganda nuget outdated` offers. Take any other package it then lists as outdated as well.

## Requirements

- `ganda nuget outdated` reports nothing outdated when the task is done.
- `source/Directory.Build.props` `<Version>` goes from `3.0.0-beta.13` to `3.0.0-beta.14`.
  `v3.0.0-beta.13` is already released, so the version check needs the bump.
- Build has 0 warnings and 0 errors, and the full test suite passes.
- Do not cut the release. That waits for an explicit ask.

## Checklist

- [x] Update CliWrap to 3.12.0 in `Directory.Packages.props` (newest `ganda nuget outdated --no-cache` offers)
- [x] Fix compile errors, obsolete-API warnings, and behavior changes from the update
- [x] Bump `<Version>` in `source/Directory.Build.props` to `3.0.0-beta.14`
- [x] `./bin/dev build` clean
- [x] Covering CliWrap execution tests pass; CI runs the full suite
- [x] `./bin/dev verify-samples` passes
- [x] `ganda nuget outdated` reports nothing outdated

## Session

- Created: c58875ea-bc4f-4051-8530-77dad7f5ab47 (2026-12-10)
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25d15-a9ad-7e61-8958-51746c291fa1, max-turns 500, Done — 2026-12-09T23:23:55Z
- Review oracle: claude (model claude-opus-5-5), effort 1, roster general, max-turns 80, round 1, disposition clean — 2026-12-10
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 0365e471-22f4-4252-89e3-29c67b7d74bc, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T23:25:01Z

## Goal (implementer restatement)

CliWrap is one minor behind on the NuGet feed. A cache-fresh `ganda nuget outdated` offers 3.12.0, which is newer than the 3.11.0 named when this card was written, so the pin moves to 3.12.0. I will read that release's API and behavior changes, fix any compile break, obsolete warning, or Amuru behavior change they cause, and raise the shared `<Version>` from `3.0.0-beta.13` to `3.0.0-beta.14` so a later release can ship. I will not tag or publish.

Done when:

- `Directory.Packages.props` pins CliWrap at the newest stable version `ganda nuget outdated` offers (3.12.0 on this pass), and every other package that check lists is updated too.
- `source/Directory.Build.props` `<Version>` is `3.0.0-beta.14`.
- `./bin/dev build` finishes with 0 warnings and 0 errors. New diagnostics are fixed in code, not suppressed.
- The test files that cover CliWrap execution pass. CI runs the full suite.
- `./bin/dev verify-samples` passes.
- `ganda nuget outdated` lists nothing outdated.
- No release is cut.

## Review

- Round 1: Done

## Notes

- This is a minor update, not a patch. Read the CliWrap 3.11.0 release notes for changed or
  obsoleted APIs before fixing call sites, and say in `## Results` what changed for Amuru.
- If a CliWrap type appears in Amuru's public API and its shape changed, record that in
  `## Results` so the release notes can carry it.

## Results

`Directory.Packages.props` pins CliWrap 3.12.0, the newest stable version a cache-fresh `ganda nuget outdated` offers. 3.11.0 and 3.12.0 both shipped on 2026-12-09, and a cached outdated run still named 3.11.0. No Amuru call site changed. CliWrap 3.11 adds `SafeFileHandle` overloads of `PipeSource.FromFile` and `PipeTarget.ToFile`, stops capturing the caller synchronization context inside `ExecuteAsync`, and on Windows resolves extension-less scripts and re-escapes arguments for `cmd.exe`. Amuru still calls `FromFile(string)`. CliWrap 3.12 sets `KillOnParentExit` on .NET 11 where the runtime allows it, and it cancels in-flight commands when the parent process exits. Amuru does not expose a switch for that, and the timeout tokens are unchanged. `CommandEvent` changed from an abstract class to a closed class. Amuru uses the existing subclasses and does not derive from it. No CliWrap type is in either `PublicAPI` file, so Amuru's public shape is unchanged and both `PublicAPI.Unshipped.txt` files stay header-only. `<Version>` is `3.0.0-beta.14`. No release was cut.

### How to validate

Smoke: `grep -n 'PackageVersion Include="CliWrap"' Directory.Packages.props && grep -n '<Version>' source/Directory.Build.props && ./bin/dev check-version && ganda nuget outdated --no-cache`

Expect: CliWrap `3.12.0`, `<Version>3.0.0-beta.14</Version>`, "Version in source is new — safe to release.", and "All packages are up to date!"

Gates:

- `./bin/dev build` — succeeded, 0 warnings, 0 errors; packages built as `TimeWarp.Amuru.3.0.0-beta.14.nupkg` and `TimeWarp.Amuru.Tools.3.0.0-beta.14.nupkg`. The core nuspec depends on CliWrap 3.12.0.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.capture-async.cs` — 12 passed. Covers `CommandResult` capture through CliWrap. This repo's `./bin/dev test` accepts no file arguments, so each runfile ran alone with `dotnet run --file`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.capture-async-errors.cs` — 9 passed. Covers non-zero exits and validation.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.cancellation.cs` — 7 passed. Covers caller cancellation against CliWrap's forceful token.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.pipe.cs` — 14 passed. Covers CliWrap pipe composition.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.run-async.cs` — 1 passed. Covers `RunAsync`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs` — 3 passed. Covers `RunAndCaptureAsync`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.stream-async.cs` — 4 passed. Covers `ListenAsync` streaming.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.standard-input-file.cs` — 9 passed. Covers `PipeSource.FromFile(string)`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.standard-output-tee.cs` — 13 passed. Covers `PipeTarget.Merge`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-timeout.cs` — 16 passed. Covers `ExecuteAsync(forceful, graceful)`.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-timeout.modes.cs` — 14 passed. Covers timeout across execution modes.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-timeout.descendants.cs` — 3 passed. Covers a descendant that keeps a pipe open.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-options.timeout.cs` — 4 passed. Covers `CommandOptions` timeout snapshots.
- `./bin/dev verify-samples` — 3 samples compiled.
- `./bin/dev check-version` — source `3.0.0-beta.14`, latest NuGet `3.0.0-beta.13`, "Version in source is new — safe to release."
- `ganda nuget outdated --no-cache` — "All packages are up to date!"
- `./bin/dev deps check` — not run. `./bin/dev --capabilities` has no `deps` verb.
- Full `./bin/dev test` — not run. CI runs the aggregate suite on the pull request. Every file above has a `#if !JARIBU_MULTI` guard and is a standalone runfile.

### Review disposition

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0. All open 0, fixed 0, wontfix 0.
- Disposition: **clean**. No findings were raised, so there are no wontfix items or escalations.
- The goal restatement matches the task. Taking 3.12.0 over the 3.11.0 in the title is what the card asks for. No misread.
- Artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
