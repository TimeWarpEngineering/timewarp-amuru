# Adopt TimeWarp.SourceGenerators 1.0.0-beta.21 with TWA0023, TWA0053 and TWA0054 off until the cleanup task

## Description

This repo pins `TimeWarp.SourceGenerators` 1.0.0-beta.17. 1.0.0-beta.21 is on nuget.org, so
`ganda repo audit` fails `package-pin-currency` on every branch and nothing here can merge
through a wave.

1.0.0-beta.21 turns three rules on by default that beta.17 left off:

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

Where it bit: release-pending wave `20261206T211935Z-5dd746` parked timewarp-mediator 048 at
audit on 2026-12-06. The bump failed the build at about 140 places, and that park blocked
contracts, state, nuru and architecture.

Decision (Steven, 2026-12-07): "follow the nuru route with dedicated cleanup task for all repos
in the wave". The nuru route is in timewarp-nuru `.editorconfig`: take the bump, switch the
three rules off, name the task that removes the lines.

Do this:

1. Bump `TimeWarp.SourceGenerators` to 1.0.0-beta.21, or the latest on nuget.org if newer.
2. In `.editorconfig`, add this block. Task 162 is the cleanup task in this repo.

```
# TimeWarp.SourceGenerators 1.0.0-beta.21 turned TWA0023, TWA0053 and TWA0054 on by default
# (beta.17 left them off). Off here until task 162 fixes the repo and removes these three lines.
dotnet_diagnostic.TWA0023.severity = none # task 162 removes: type-stem identifiers
dotnet_diagnostic.TWA0053.severity = none # task 162 removes: comments outside context regions
dotnet_diagnostic.TWA0054.severity = none # task 162 removes: dated text in regions
```

3. If `.editorconfig` already sets one of these severities, keep one line per rule in the block
   above and delete the older line.
4. Do not fix the findings here. That is task 162.

The `.editorconfig` change is the approved exception for this task. It is not an audit
downgrade to argue about.

## Goal (implementer restatement)

Move the repo's `TimeWarp.SourceGenerators` pin from 1.0.0-beta.17 to 1.0.0-beta.21 (the latest on
nuget.org) so the `package-pin-currency` audit check stops failing. beta.21 turns on TWA0023,
TWA0053 and TWA0054 by default; switch those three off in `.editorconfig` with the exact block from
the description, each line naming task 162, and fix none of their findings here.

Acceptance:
- `Directory.Packages.props` pins `TimeWarp.SourceGenerators` 1.0.0-beta.21.
- `.editorconfig` has the three `none` lines under `[*.cs]`, one per rule, each naming task 162, and
  no older severity line for those rules.
- `./bin/dev build` passes with no source edits for these rules; the covering tests pass.

## Checklist

- [x] `TimeWarp.SourceGenerators` is pinned at 1.0.0-beta.21 or later
- [x] `.editorconfig` has the three `none` lines, each naming task 162
- [x] `./bin/dev build` and the tests pass with no source changes for these three rules
- [ ] `ganda repo audit` passes, with `package-pin-currency` green (host audit step)

## Results

Moves `TimeWarp.SourceGenerators` from 1.0.0-beta.17 to 1.0.0-beta.21, the latest on nuget.org.
TWA0023, TWA0053 and TWA0054 are off in `.editorconfig` under `[*.cs]` until task 162 removes
those lines, as the description specifies. beta.21 also widened two rules that are not part of
that block. TW0007 now flags file-level usings in every project that has a `global-usings.cs`,
in shared test files, and in `#:include`d files. TWA0055 flags overrides that do not call their
base. Those are fixed in code, with no suppressions. File-level usings moved into each
project's `global-usings.cs`: a new one in `source/timewarp-amuru-analyzers`, a new one in the
test oracle folder `tests/timewarp-amuru/command-completion` (the existing glob compiles it into
every runfile), and the existing ones in `timewarp-amuru`, `timewarp-amuru-tools` and
`tools/dev-cli`. The JSON-RPC fake seam, which is `#:include`d, names its two types in full
instead. For TWA0055, `GhJsonCommandBuilder.AppendSharedArguments` now calls its empty base, so
the output does not change. The test-only `CapturedOutput` stream in `commands.tail.follow.cs` drops
its `Write(ReadOnlySpan<byte>)` override, because a base call there would write the bytes twice.
`Stream`'s default span `Write` already goes through the locked `Write(byte[], int, int)`. The
dev CLI compiles `TimeWarp.Nuru.DevCli` content from the NuGet cache, where the repo
`.editorconfig` cannot reach. With 4.0.0-beta.18 that content failed beta.21 at 307 places
(TW0007, TWA0023). `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` therefore move to 4.0.0-beta.20,
the latest, whose content builds clean, as the Notes allow for stale pins. `workflow-command.cs`
picks up that release's renamed `PackagesArtifactOutcome` members (`PackagesArtifactStatus`,
`RunArtifact`).

The host audit's `analyzer-suppressions` check counted the three `.editorconfig` lines as new suppressions. Following the nuru route (timewarp-nuru 609, commit 3643b85f), TWA0023, TWA0053 and TWA0054 are added by hand to `.timewarp/suppression-baseline.json` under `.editorconfig`, one each. When task 162 removes the lines, `ganda repo audit --fix` lowers the baseline again.

### How to validate

Gates run in this pass:

- `./bin/dev build`: pass (0 warnings, 0 errors), rerun after the dev CLI self-install
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (one time, `tools/dev-cli/` changed): pass. `dotnet build tools/dev-cli/dev.cs`: pass, no warnings
- `./bin/dev test` takes no file arguments, so each covering runfile ran alone with `dotnet run --file`, one after another:
  - `tests/timewarp-amuru/single-file-tests/gh-commands/gh.arguments.cs`: 18/18 passed
  - `tests/timewarp-amuru/single-file-tests/gh-commands/gh.typed-results.cs`: 8/8 passed
  - `tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs`: 24/24 passed
  - `tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs`: 20/20 passed
  - `tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.cs`: 31/31 passed
  - `tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.guard.cs`: 14/14 passed
  - `tests/timewarp-amuru/single-file-tests/native/text/commands.tail.follow.cs`: 6/6 passed
  - `tests/timewarp-amuru/single-file-tests/native/text/bash-aliases.cs`: 7/7 passed
  - `tests/timewarp-amuru/single-file-tests/native/text/direct.select-string.cs`: 17/17 passed
  - `tests/timewarp-amuru/single-file-tests/repo-services/repo-check-version-service.cs`: 13/13 passed
  - `tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.fake-seam.cs`: not a standalone runfile (no `#if !JARIBU_MULTI` guard). It compiles through the two send-async runfiles above. CI runs it
- `dotnet build tests/timewarp-amuru/multi-file-runners/run-tests.cs` (compile only, not the suite): pass, 0 warnings, 0 errors
- `./bin/dev verify-samples`: pass, 3/3 samples compile
- Audit fix pass (baseline entries only, no code change): `./bin/dev build`: pass (0 errors)
- `./bin/dev deps check`: not available, because this dev CLI has no `deps` command

Smoke: `./bin/dev build`, then `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.arguments.cs`
and `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.cs`.

Expect: the build succeeds with no TW0007, TWA0023, TWA0053, TWA0054 or TWA0055 errors, and both
runfiles report every test passed. `ganda repo audit` reports `package-pin-currency` green for
`TimeWarp.SourceGenerators`, `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli`.

### Review

Round 1, effort 1, roster: general. Counts: bug 0 open / 0 fixed / 0 wontfix, suggestion 0/0/0, nit 0/0/0. Disposition: clean. No wontfix and no escalation. The implementer restatement matches the original task, so there is no misread under Learnings. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session e00f10e9-39fc-4195-8931-de4b16e5d629, max-turns 500, Done — 2026-12-07T00:26:26Z
- Review oracle: Grok 4.7 in Cursor, general reviewer, effort 1, turn cap 80 (harness max-turns uncapped), no separate vendor session id on this node (2026-12-07)
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 650285ad-911a-4f4b-a62d-2515711cf920, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-07T00:30:27Z

## Review

- Round 1: Done

## Notes

Other stale pins the audit names can be bumped in the same change when they build clean.
