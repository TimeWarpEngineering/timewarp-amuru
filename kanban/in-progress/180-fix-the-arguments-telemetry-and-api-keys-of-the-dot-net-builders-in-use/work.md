## Session

2026-12-26 · Task 180 implementation
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:22:08Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 762187ea-7e8f-49cb-8813-2787e8ce7319, max-turns 120, artifacts verdict.json — 2026-12-26T05:24:25Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T05:28:23Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T05:58:00Z
- Conflict: ci found origin/master (a08201ef8) conflicting in source/timewarp-amuru-tools/public-api/PublicAPI.Unshipped.txt; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T05:49:58Z

## Goal (implementer restatement)

Fix the arguments, telemetry and API keys of the DotNet builders in use
- **RR-dotnet-03:** `Tool().Run()` loses a tool's `-h` or `--help`. Emit `--` before the tool's arguments when there are any, as `DotNet.Run()` does. ganda then drops its own.
- **RR-dotnet-07:** The `build.*` tags describe only the last of several commands. Add one `ActivityEvent` per command that carries the three values, and keep the tags for commands that run one builder. This needs no `ActivitySource`, which the Design rules out. Skip msbuild calls that only query.
- **RR-dotnet-04:** Three `Run` options are passed to the program instead of to `dotnet run`. Delete all three methods. A method that is documented to send a stray argument has no correct use.
- **RR-dotnet-08:** Pass NuGet API keys through the environment, not the command line. The pinned SDK's help says push and delete read `NUGET_API_KEY`, and push also reads `NUGET_SYMBOL_API_KEY`. Have `WithApiKey` and `WithSymbolApiKey` set those variables on the child process. Callers need no change.

- No push to a real feed as a test. Prove from the pinned SDK's help or source, or against a local fake feed, that it reads `NUGET_API_KEY` for the way we call it.
- `timewarp-ganda` must drop its own `--` when it takes the new package.

## Review

- Round 1: Blocked — open M1, M2, M3

- Fix pass 2 covers M1 child environment tests, M2 telemetry documentation and M3 builder Design notes.
- Round 2: Done
- Round 3: Done
## Notes

- When timewarp-ganda adopts this package, remove its explicit `--` from `tools/dev-cli/endpoints/test-coverage-session.cs` or the tool will receive a second separator.
- Checked task 173 decisions, T6, disposition and boundary findings against the current builders. SDK 11.0.101 resolves under global.json. Both `dotnet nuget push --help` and `dotnet nuget delete --help` say that omitting `--api-key` reads `NUGET_API_KEY`. Push also reads `NUGET_SYMBOL_API_KEY` when `--symbol-api-key` is omitted. No feed was contacted for this check.
- Events are recorded at Build(), matching the existing tag timing. MSBuild target results require target execution. Only property and item queries without targets, target results or restore skip telemetry.

## Results

Tool runs separate tool arguments from SDK options. DotNet.Run removes WithForce, WithNoDependencies and WithNoLogo because they sent stray arguments to programs. Build commands each add an event to the current activity and keep span tags only for a single command. NuGet push and delete pass keys in the child environment so they stay out of command strings. Child-process tests verify the exact keys, and the telemetry guides explain where to find each build on a multi-command span.

### How to validate

- Smoke with `dotnet tool run amuru-180-missing -- --help`. Expect a missing-tool diagnostic. Observed “Cannot find a tool” on SDK 11.0.101.
- Expect the focused tests to preserve both publish and build events, skip query-only MSBuild, separate tool arguments and omit keys from command strings.
- `./bin/dev build` passed with zero warnings and errors after correcting a TWA0023 local name.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.build-telemetry.cs` passed all 16 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.tool.cs` passed all 28 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.run.cs` passed all 13 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs` passed all 16 tests.
- `ganda repo audit --fix` passed 44 checks with zero failures and one notice for the live task 184 worktree.

### Fix pass 2

- Smoke with the NuGet runfile below. Expect the stand-in dotnet to match both push keys and the delete key without contacting a feed.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs` passed all 18 tests on Linux.
- `ganda repo audit --fix` passed 44 checks with zero failures and one notice for the live task 184 worktree.

### Fix pass 3

Merged origin/master at 7b9e697 into the task branch. Kept the three DotNetRunBuilder removals and both entries for the Git.WorktreeAddNewBranchAsync signature change.

- Smoke with the runfiles below. Expect the Run options to match the API baseline and both tracked and untracked worktree commands to map to the Git helper.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.run.cs` passed 13 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.worktree-add-new-branch.cs` passed 5 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 24 tests after shortening Design comments to resolve TWA0038.
- `ganda repo audit --fix` passed 44 checks with zero failures and one notice for the live task 186 worktree.

### Review

- Round 1 (effort 2, roster `general`, commit 05a5586): not disposed, fix pass needed. Open: M1 bug (no test proves the API keys reach the child process), M2 suggestion (telemetry docs do not mention the events or the cleared tags), M3 nit (Design regions miss the query skip and the key variables). Wontfix: M4 nit (constructed, an empty key sets an empty variable). Findings are in `review/round-1/`.
- Round 2 (effort 2, roster `general`, commit e90b0bc): disposition `accepted-exceptions`, 0 open. Fixed: M1 bug, M2 suggestion, M3 nit. Wontfix: M4 nit, because no org caller was found that passes a blank key. No new findings. The result is in `review/round-2/`.
- Round 3 (roster `general`, commit 35baa01): disposition `accepted-exceptions`, 0 open. The delta is the merge of master at 7b9e697. Both sets of `PublicAPI.Unshipped.txt` entries are kept, and only Design comments were shortened in `shell-builder-analyzer.cs`. M1, M2 and M3 stay fixed; M4 stays wontfix. No new findings. The result is in `review/round-3/`.

## Parked

2026-12-26 at merge: gh pr merge failed: GraphQL: Base branch was modified. Review and try the merge again. (mergePullRequest)

No failing command output.
