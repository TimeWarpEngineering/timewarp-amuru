# Remove the TWA0023, TWA0053, TWA0054 opt-out and fix the repo under TimeWarp.SourceGenerators 1.0.0-beta.21

## Description

Task 161 takes `TimeWarp.SourceGenerators` 1.0.0-beta.21 and switches TWA0023, TWA0053 and
TWA0054 off in `.editorconfig` so the repo can merge and release. This task removes those three
lines and fixes what the rules then report.

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

One known conflict to settle here, seen in timewarp-mediator: a shipped project that keeps
CS1591 on needs an XML doc comment on every public member, and TWA0053 reports those comments.
timewarp-architecture and timewarp-terminal silence CS1591 on every project, so XML docs are
not required there. Follow that unless this repo has a reason to keep them, and say which way
it went in `## Results`.

The same cleanup in timewarp-nuru is task 610.

## Goal (implementer restatement)

Delete the three `.editorconfig` lines that switch TWA0023, TWA0053 and TWA0054 off for task 162,
then make every project that compiles with TimeWarp.SourceGenerators build clean with those rules
at their default severity: the three shipped projects, the Jaribu test runfiles, the dev CLI and the
samples. TWA0023 needs identifiers to end with their type stem; TWA0053 allows comments only inside
Purpose, Design or Open Questions regions (XML docs included); TWA0054 bans dated text there.
Decide whether shipped projects keep CS1591 (which would require XML docs that TWA0053 forbids) and
record it. Keep shipped public API names stable, or list each change. Drop the three TWA entries
from `.timewarp/suppression-baseline.json`.

Acceptance: `./bin/dev build` is 0 warnings / 0 errors without the opt-out, the edited tests pass,
samples compile, no public name in TimeWarp.Amuru or TimeWarp.Amuru.Tools changes (PublicAPI files
untouched), the CS1591 decision is in `## Results`, and the baseline has no TWA0023/0053/0054 entries.

## Depends on

- 161

## Checklist

- [x] The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- [x] The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- [x] The CS1591 choice for shipped projects is made and recorded in `## Results`
- [x] No public API name changes in a shipped package, or each one is listed in `## Results`
- [x] The TWA0023, TWA0053 and TWA0054 entries under `.editorconfig` in `.timewarp/suppression-baseline.json` are gone (`ganda repo audit --fix` lowers them)
- [ ] `ganda repo audit` passes

## Results

Removes the task-162 TWA0023, TWA0053 and TWA0054 opt-out from `.editorconfig` and fixes the repo so the shipped projects, the Jaribu tests, the dev CLI and the samples all build clean with those rules at their default severity under TimeWarp.SourceGenerators 1.0.0-beta.21. Without the opt-out the build reported about 2,000 TWA0023 hits (881 in `source/`, 1,079 in tests, 43 in the dev CLI, 10 in samples) and about 2,500 TWA0053 hits (2,342 in `source/`, mostly XML doc comments, 120 in tests, 62 in the dev CLI, 15 in samples). TWA0054 reported nothing. Internal and private names, locals and parameters were renamed semantically with a throwaway Roslyn tool (find-all-references, not text replace), for example `options` -> `commandOptions`, `result` -> `commandOutput`, `cts` -> `cancellationTokenSource`. Positional record parameters stay PascalCase (`JsonRpcInbound.Kind` -> `JsonRpcInboundKind`). XML doc comments and `//` comments that only restated the code are deleted. About 100 comments that carried a why or a constraint, plus the 11 `<remarks>` blocks, moved into the file's `#region Design` as `- Member: text` bullets, with task numbers and review-round history removed. Blank-line runs left by the deletions are collapsed. Because comment removal shrank several long files, `.timewarp/line-cap-baseline.json` and the matching TWA0038 `max_lines` entries in `.editorconfig` are lowered, and four files now under 500 lines (`dot-net.reference.cs`, `dot-net.sln.cs`, `dot-net.user-secrets.cs`, `dot-net.watch.cs`) are dropped from both.

- **CS1591 choice:** silenced repo-wide, the way timewarp-architecture, timewarp-terminal and timewarp-mediator do it. `CS1591` is added to the root `Directory.Build.props` `<NoWarn>` (with a comment saying why), and all `///` docs are removed from `source/`. Consumers of TimeWarp.Amuru and TimeWarp.Amuru.Tools lose XML IntelliSense text. This one `NoWarn` id is a new `(Directory.Build.props, CS1591)` entry, so `.timewarp/suppression-baseline.json` gains `"CS1591": 1` under `Directory.Build.props` by hand, and the review sees it. The same edit removes the `TWA0023`, `TWA0053` and `TWA0054` entries under `.editorconfig`. Net suppression count goes down by two.
- **Public API names (shipped packages):** no public type or member name changes. `PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt` are unchanged, and the PublicAPI analyzer builds clean. The 122 public properties and public-method parameters TWA0023 reported keep their names with `[TypeStemIdentifier("Shipped public API name")]`, the rule's documented opt-out matched by simple name. It is a new internal attribute in `source/timewarp-amuru/type-stem-identifier-attribute.cs` and `source/timewarp-amuru-tools/type-stem-identifier-attribute.cs`, not a package reference. Examples: `TailOptions.Measure`, `TailOptions.Headers`, `CommandResult.LastOutput`, `JsonRpcException.Error`, the `options` parameters of `Bash.Grep`/`Sed`/`Tail`, and the `standardInput`/`standardOutput`/`standardError` streams of `Bash.TailDirect`. The `argument` parameter of `ArgumentSlot.Matches` in the analyzer assembly (not a consumable API) is renamed to `shellArgument`.
- **Internal names the tests bind to:** `JsonRpcInFlight.Status` -> `JsonRpcInFlightStatus` and `JsonRpcInbound.Kind` -> `JsonRpcInboundKind`. The two `json-rpc-session-machine.send-async*` tests are updated.
- **Wire names kept:** the test fixture record `McpInitializeParams` is serialized to a real MCP server. Its renamed parameters carry `[property: JsonPropertyName("capabilities")]` and `[property: JsonPropertyName("clientInfo")]`, so the JSON is unchanged. The first test run caught this. No other JSON-serialized type had a property renamed.
- **Not covered:** `cliwrap-exit-code-tests/*.cs` are old ad-hoc runfiles that no build, test or CI step compiles. They are not changed.
- **Environment note:** in this walk shell, `gh.telemetry.cs` fails 9 of 11 when `OTEL_EXPORTER_OTLP_ENDPOINT` and `TRACEPARENT` are set, because Jaribu then wraps every test in a `jaribu.test` span on one trace, so `SpansOf(parent)` sees earlier tests' spans. Without those variables it passes 11/11. That is a test-isolation issue with the ambient trace, not this change. CI does not set them.

### How to validate

Gates run in this pass:

- `./bin/dev build`: pass, 0 warnings, 0 errors (Release, no opt-out)
- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: pass. The dev CLI compiles under the rules (it was edited).
- `./bin/dev verify-samples`: pass, all 3 samples compile (they were edited)
- Tests: the change edits 108 of the test runfiles and almost every source file, and this dev CLI's `test` takes no file arguments, so the edited files ran once through the aggregate Jaribu runner instead of 108 separate runfile compiles:
  - `env -u TRACEPARENT -u OTEL_EXPORTER_OTLP_ENDPOINT -u OTEL_EXPORTER_OTLP_PROTOCOL dotnet run --file run-tests.cs` (in `tests/timewarp-amuru/multi-file-runners`): pass, 1,115 total, 1,114 passed, 1 skipped, 0 failed
  - `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs` (same env): pass, 20/20 (after the `JsonPropertyName` fix)
  - `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.telemetry.cs` (same env): pass, 11/11
- `./bin/dev deps check`: not run. No package reference changed, and this dev CLI has no `deps` command.
- CI fix 1 (PR #160 red at merge): the `ganda repo audit --fix` commit `de5c78d` bumped TimeWarp.Ramani from 1.0.0-beta.27 to 1.0.0-beta.28. That version applies the type-stem naming to its own API: `MachineStep.Outcome` is now `MachineStep.MachineStepOutcome`, `MachineStep.Configuration` is now `MachineConfiguration`, and the generated machine's `StepObserver` is now `MachineStepObserver`. Fixed in `json-rpc-client.cs` and three test files. Gates rerun after the bump:
  - `./bin/dev build`: pass, 0 warnings, 0 errors
  - `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-completion-machine.send-async.cs`: pass, 19/19
  - `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.cs`: pass, 31/31
  - `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.guard.cs`: pass, 14/14
  - `dotnet run --file run-tests.cs` (in `tests/timewarp-amuru/multi-file-runners`, run to compile every test against the bumped Nuru, Terminal and Ramani versions): pass, 1,115 total, 1,114 passed, 1 skipped
  - `dotnet run --file tools/dev-cli/dev.cs -- self-install`: pass. `./bin/dev verify-samples`: pass, 3 of 3
- Fix pass 2 (review round 1, M1): `AGENTS.md` only. The package-layout line no longer says XML docs (CS1591) are enforced; it says CS1591 is silenced and a member's why goes in `#region Design`. No code changed, so no build or test gate was rerun.

Smoke: run `grep -n "TWA00\(23\|53\|54\).severity" .editorconfig`. Expect no match. Run `./bin/dev build`. Expect `0 Warning(s)` and `0 Error(s)`. Run `git diff origin/master --stat -- source/*/public-api`. Expect no change. Run `./bin/dev verify-samples`. Expect all 3 samples verified.

### Review disposition

Round 2 (2026-12-09), effort 1, roster general, re-reviewed the delta since round 1. The product delta is `AGENTS.md` in `dd43f4e`. M1 is fixed: the package-layout line says CS1591 is silenced in the root `Directory.Build.props` and a member's why goes in `#region Design`. No new findings. Final counts: bug 0 open, suggestion 1 fixed, nit 0. Open count 0. Outcome clean. No wontfix and no escalation. The implementer restatement matches the original task, so there is no misread under Learnings. Paths: `review/review-framework.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`. Round 1 stays at `review/round-1/`. This review did not re-run build, test, or audit. The fix-pass note above covers the docs-only change.

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 54ca0451-9325-4f70-ae81-7bcde9c8d662, max-turns 500, Done — 2026-12-09T12:04:05Z
- Review oracle round 1: grok, session 01a25ab0-7f67-7760-b0d1-986397db1145 (2026-12-09). Effort 3, roster general. One open suggestion, M1. Artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25ab0-7f67-7760-b0d1-986397db1145, max-turns 200, artifacts general.md, merged.md — 2026-12-09T12:14:03Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 8916cc2a-08b2-42d9-82f6-9b5c17e93e96, max-turns 500, Done — 2026-12-09T12:14:32Z
- Review oracle round 2: grok, session 01a25aba-1090-70b3-9fe8-c61aac7f2e7c (2026-12-09). Effort 1, roster general. Re-reviewed the `AGENTS.md` delta. M1 fixed. No new findings. Disposition clean. Artifacts: `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`.
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3b511963-a91a-4239-be5a-384eb1b56488, max-turns 500, Done — 2026-12-09T12:27:04Z

## Review

- Round 1: suggestion M1 open, then fixed in `dd43f4e`
- Round 2: Done

## Parked

2026-12-09 at merge: PR #160 CI is red; refusing merge. check 'ci' (run 48300402588) concluded failure. CI-fix oracle returned Blocked: Starting context and the failing source before any edit.

```text
ci	Run CI Pipeline	﻿2026-12-09T12:20:37.7414582Z ##[group]Run if ($env:GITHUB_EVENT_NAME -eq 'release' -or $env:BREAK_GLASS_RELEASE -eq 'true') {
ci	Run CI Pipeline	2026-12-09T12:20:37.7415878Z ^[[36;1mif ($env:GITHUB_EVENT_NAME -eq 'release' -or $env:BREAK_GLASS_RELEASE -eq 'true') {^[[0m
ci	Run CI Pipeline	2026-12-09T12:20:37.7416729Z ^[[36;1m  dotnet run --file tools/dev-cli/dev.cs -- workflow --mode release --api-key $env:NUGET_LOGIN_API_KEY^[[0m
ci	Run CI Pipeline	2026-12-09T12:20:37.7417279Z ^[[36;1m} else {^[[0m
ci	Run CI Pipeline	2026-12-09T12:20:37.7417637Z ^[[36;1m  dotnet run --file tools/dev-cli/dev.cs -- workflow^[[0m
ci	Run CI Pipeline	2026-12-09T12:20:37.7418032Z ^[[36;1m}^[[0m
ci	Run CI Pipeline	2026-12-09T12:20:37.7418369Z ^[[36;1mif ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }^[[0m
ci	Run CI Pipeline	2026-12-09T12:20:37.7446698Z shell: /usr/bin/pwsh -command ". '{0}'"
ci	Run CI Pipeline	2026-12-09T12:20:37.7447135Z env:
ci	Run CI Pipeline	2026-12-09T12:20:37.7447480Z   DOTNET_ROOT: /usr/share/dotnet
ci	Run CI Pipeline	2026-12-09T12:20:37.7450194Z   GH_TOKEN: ***
ci	Run CI Pipeline	2026-12-09T12:20:37.7450511Z   REBUILD_DISPATCH_TOKEN: 
ci	Run CI Pipeline	2026-12-09T12:20:37.7450871Z   NUGET_LOGIN_API_KEY: 
ci	Run CI Pipeline	2026-12-09T12:20:37.7451184Z   BREAK_GLASS_RELEASE: false
ci	Run CI Pipeline	2026-12-09T12:20:37.7451552Z   CsCheck_Seed: 012XdpNskFd2
ci	Run CI Pipeline	2026-12-09T12:20:37.7451857Z ##[endgroup]
ci	Run CI Pipeline	2026-12-09T12:21:05.9001361Z /home/runner/work/timewarp-amuru/timewarp-amuru/source/timewarp-amuru/json-rpc/json-rpc-client.cs(130,21): error CS1061: 'MachineStep' does not contain a definition for 'Outcome' and no accessible extension method 'Outcome' accepting a first argument of type 'MachineStep' could be found (are you missing a using directive or an assembly reference?)
ci	Run CI Pipeline	2026-12-09T12:21:05.9006546Z /home/runner/work/timewarp-amuru/timewarp-amuru/source/timewarp-amuru/json-rpc/json-rpc-client.cs(336,21): error CS1061: 'MachineStep' does not contain a definition for 'Outcome' and no accessible extension method 'Outcome' accepting a first argument of type 'MachineStep' could be found (are you missing a using directive or an assembly reference?)
ci	Run CI Pipeline	2026-12-09T12:21:05.9590366Z 
ci	Run CI Pipeline	2026-12-09T12:21:05.9596279Z The build failed. Fix the build errors and run again.
ci	Run CI Pipeline	2026-12-09T12:21:06.2012572Z ##[error]Process completed with exit code 1.
```
