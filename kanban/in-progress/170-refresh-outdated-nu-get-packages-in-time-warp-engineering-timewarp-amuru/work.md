# Work — task 170

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru (filter: TimeWarp*).
- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only).
- TimeWarp.Ramani 1.0.0-beta.32 -> 1.0.0-beta.34 (library).
- TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (library).
- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only).
- Bump the dev-only pins in this same task, so one release carries them.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix only ids with no code fix and leftover sites; never name an id whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.
- Set <Version> in source/Directory.Build.props from 3.0.0-beta.16 to 3.0.0-beta.17 (suffix -beta.N, never +beta.N).

## Review

- Round 1: Done

## Notes

- New diagnostic after the bump: TWA0023 only (type-stem rule, now applied to lambda parameters by TimeWarp.SourceGenerators 1.0.0-beta.23).
- `ganda repo fix TWA0023 --dry-run` over the whole repo did not finish in 20 minutes (it opens 159 runfiles). Narrowed to `--path source/timewarp-amuru`, it reported `TWA0023: no code fix in the project's analyzer packages; 55 remain`. All sites were hand-fixed, each lambda parameter renamed to end with its type stem (prefixed where an outer name already uses the bare stem, e.g. `pipeCancellationToken`, `tagKeyValuePair`, `spanActivity`).
- Sites: 55 in source/timewarp-amuru, 20 in source/timewarp-amuru-tools, 58 in tests/timewarp-amuru (found by compiling the multi-file runner `tests/timewarp-amuru/multi-file-runners/run-tests.cs`), 8 in tools/dev-cli.
- tools/dev-cli also compiles TimeWarp.Nuru.DevCli content sources. DevCli 4.0.0-beta.26 content had 26 TWA0023 sites; 4.0.0-beta.27 ships those renames. See Spec corrections.
- `gh.telemetry.cs` fails 9/11 when run standalone inside the walk shell, the same with the base (pre-bump) package pins. With `OTEL_EXPORTER_OTLP_*` and `TRACEPARENT` unset it passes 11/11. Master CI passes it. The walk environment's telemetry variables cause it, not this change.

## Spec corrections

- Original: `TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9`.
  Change: 2.0.0-beta.10. `ganda repo audit --fix` set it (a newer release than the wave plan saw); audit fixes are the intended baseline.
- Original: the Outdated list names four packages (Build.Tasks, Ramani, Terminal, SourceGenerators).
  Change: also bump TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.26 -> 4.0.0-beta.27 (TimeWarp* filter; published after the wave plan). Required because DevCli beta.26 content sources fail TWA0023 under SourceGenerators beta.23, which breaks the dev-cli runfile CI runs (`dotnet run --file tools/dev-cli/dev.cs -- workflow`). Keeps the task's goal: refresh outdated TimeWarp* packages.

## Results

Refreshes the TimeWarp* NuGet pins and sets the package version to 3.0.0-beta.17. TimeWarp.Build.Tasks goes to 2.0.1-beta.4, TimeWarp.Ramani to 1.0.0-beta.34, TimeWarp.Terminal to 2.0.0-beta.10 (`ganda repo audit --fix` raised the planned beta.9 to beta.10), and TimeWarp.SourceGenerators to 1.0.0-beta.23. TimeWarp.Nuru and TimeWarp.Nuru.DevCli go to 4.0.0-beta.27, because the dev-cli runfile compiles DevCli content that fails the new TWA0023 rule at beta.26. SourceGenerators beta.23 extends TWA0023 (an identifier must end with its type stem) to lambda parameters. `ganda repo fix` has no code fix for that id, so 141 sites across source, tests and tools/dev-cli are renamed by hand. Behavior is unchanged.

### How to validate

Smoke: `./bin/dev build`, then `dotnet build tests/timewarp-amuru/multi-file-runners/run-tests.cs` and `dotnet build tools/dev-cli/dev.cs`.
Expect: all three compile with 0 warnings and 0 errors (no TWA0023).

Gates run on the committed tree:

- `./bin/dev build` — exit 0, 0 warnings, 0 errors.
- `dotnet build tests/timewarp-amuru/multi-file-runners/run-tests.cs` — exit 0 (compile check of every single-file test).
- `dotnet build tools/dev-cli/dev.cs` — exit 0; `dotnet run --file tools/dev-cli/dev.cs -- self-install` — exit 0.
- `dotnet build` of samples/*.cs, samples/json-rpc/aot-json-rpc-example.cs, mcp-stdio-server.cs, argv-echo.cs — exit 0 each.
- `ganda repo audit --fix` — first run raised TimeWarp.Terminal 2.0.0-beta.9 -> 2.0.0-beta.10 (committed); rerun clean, 45 passed, 0 failed, 0 warnings.
- Build, runner compile and dev-cli compile above were rerun after the Terminal beta.10 change: exit 0 each.
- `./bin/dev test` has no files parameter; test files were run one at a time with `dotnet run --file` on the final tree (Terminal beta.10), with OTEL_EXPORTER_OTLP_* and TRACEPARENT unset:
  - tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs — pass 24/24
  - tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs — pass 7/7
  - tests/timewarp-amuru/single-file-tests/core/command-result.large-output.cs — pass 4/4
  - tests/timewarp-amuru/single-file-tests/core/shell-builder.stream-async.cs — pass 4/4
  - tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.build-telemetry.cs — pass 14/14
  - tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.ms-build.cs — pass 15/15
  - tests/timewarp-amuru/single-file-tests/fzf-command/fzf-extensions.select-with-fzf.cs — pass 3/3
  - tests/timewarp-amuru/single-file-tests/gh-commands/gh.telemetry.cs — pass 11/11 (2/11 with the walk shell's OTEL variables set, the same with the base pins; see Notes)
  - tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs — pass 20/20
  - tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.cs — pass 31/31
  - tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.guard.cs — pass 14/14
  - tests/timewarp-amuru/single-file-tests/native/text/direct.replace-in-files.cs — pass 23/23
  - tests/timewarp-amuru/single-file-tests/native/text/direct.select-string.cs — pass 17/17
  - tests/timewarp-amuru/single-file-tests/repo-services/nuget-package-service.cs — pass 31/31
  - tests/timewarp-amuru/single-file-tests/repo-services/nuget-package-service.registration-cache.cs — pass 9/9
  - tests/timewarp-amuru/single-file-tests/repo-services/repo-check-version-service.cs — pass 13/13
  - tests/timewarp-amuru/command-completion/command-completion-machine.cs — helper, no `#if !JARIBU_MULTI` guard; covered by tests/timewarp-amuru/single-file-tests/core/command-completion-machine.send-async.cs — pass 19/19
  - Covering tests for edited production code: core/command-output.get-lines.cs 7/7, core/command-output.properties.cs 4/4, core/shell-builder.standard-output-tee.cs 13/13, core/shell-builder.with-timeout.cs 16/16, core/shell-builder.with-timeout.modes.cs 14/14, core/command-mock.cs 20/20, gh-commands/gh.arguments.cs 18/18, gh-commands/gh.typed-results.cs 8/8 — all pass.

### Review

Round 1 (general, effort 2) was clean. There were 0 bugs, 0 suggestions and 0 nits, with 0 open, fixed or wontfix findings. The six central pins and shared beta.17 version match the documented corrections. The lambda renames preserve the guards, cancellation tokens and test assertions. Review used the recorded builds, targeted tests and audit. The telemetry test needed the documented environment cleanup on both sets of pins.

See [framework](review/review-framework.md), [merged review](review/round-1/merged.md) and [verdict](review/round-1/verdict.json).

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 4c8b1b06-a479-4e6e-9c02-454caf33082e, max-turns 500, Done — 2026-12-21T23:22:20Z
- Round 1 general reviewer, Codex, effort 2, session 01a29aea-1c0c-7290-9e2b-ad5c8cec5526, uncapped. Read-only package search by pins (gpt-6-luna).
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 120), artifacts verdict.json — 2026-12-21T23:23:25Z
