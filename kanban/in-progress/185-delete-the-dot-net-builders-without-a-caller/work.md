## Session

2026-12-26 · Implementer · Codex · uncapped
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:36:22Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f704763a-00bf-4a20-bf23-4643b2acd228, max-turns 200, artifacts verdict.json — 2026-12-26T06:38:43Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:42:47Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:47:31Z
- Conflict: verify found origin/master (dde0c4dc0) conflicting in overview.md; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T06:42:51Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:52:26Z
- Conflict: ci found origin/master (a38636eba) conflicting in source/timewarp-amuru-tools/public-api/PublicAPI.Unshipped.txt; implement merges that commit and resolves (try 2 of 2) — 2026-12-26T06:49:24Z

## Goal (implementer restatement)

- Delete the DotNet builders without a caller
- **RR-dotnet-09:** Delete `dot-net.workload.cs`, `dot-net.watch.cs`, `dot-net.sln.cs`, `dot-net.reference.cs`, `dot-net.package-search.cs`, `dot-net.list-packages.cs` and `dot-net.remove-package.cs`, with their tests and analyzer rows. `DotNet.Builder().WithArguments(…)` still reaches every command.
- Delete the unused members of the builders that stay: `NuGet()` `Delete`, `Verify`, `Why` and the source commands, `Tool()` `Update`, `List` and `Search`, `New()` `Search` and `Update`, and every `UserSecrets()` member except `List`. Search the org checkouts again first.
- Move `workload`, `watch`, `sln`, `solution`, `reference`, `list` and `remove` to `DotNetGapVerbs` in the same change. Without that the analyzer gives wrong advice for them.
- Closes RR-dotnet-01, RR-dotnet-02 and RR-dotnet-05, which are in the deleted files.

- Round 1 fixes (M1–M4) cover obsolete line limits, nested DotNet builder drift, removed documentation links and the gap verb list.

## Review

- Round 1: Blocked — open M1, M2, M3, M4
- Round 2: Done
- Round 3: Done
## Notes

Task 173's decision 2 answers the T12 question about partial builders. Before removal, a search across 37 org master/main checkouts and linked worktrees found no external C# callers of the removed APIs. The separate timewarp-software copy of the Amuru skill still has old examples.

## Results

Removed seven unused DotNet command families and the unused NuGet, Tool, New and UserSecrets subcommands. This breaks source compatibility for those APIs. Use `DotNet.Builder().WithArguments(...)` for the same CLI commands. Updated the public API removal manifest, analyzer guidance, examples and tests. Validation tests now exercise retained commands. The analyzer test compares NuGet, Tool and UserSecrets subcommands and replacement text with the public builder methods.

### How to validate

Smoke by running the commands below in order. Expect the packages to build, the seven removed verbs to produce AMURU0002 with generic builder advice, retained commands to pass SDK and validation checks, and the audit to pass.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed (20 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.cli-smoke.cs` passed (12 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.new.cs` passed (7 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs` passed (6 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.tool.cs` passed (17 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.user-secrets.cs` passed (5 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.validation.cs` passed (8 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs` passed (8 tests after M2).
- `ganda repo audit --fix` flagged four stale file length entries. Removed the entries and reran the audit successfully (44 passed, one unrelated warning for active task 187).

### Round 1 fixes

M1 restored the default 500-line limit for four paths. M2 checks for missing and stale subcommands in both directions. M3 removed three links for retired builders. M4 sorted the gap verbs and documented decision 2.

The build, analyzer table, CLI smoke and New results above include the fix pass. Expect the table test to fail if a group gains a sub-builder without a row or a row names a missing method. The fix pass audit flagged four documentation baseline entries removed upstream. Applied the matching document and baseline deletions from task 183 (e408692f). The audit rerun passed all 45 checks without warnings.

### Verify conflict fix

Merged origin/master at dde0c4dc0 into task 185. Task 183 retired the root overview, so its obsolete ListPackages example stays deleted. Kept the later task log with the round 1 fixes and eight analyzer table tests.

- `./bin/dev build` passed with zero warnings and errors on the merged tree.
- Smoke check passed. The root overview is absent and no current Markdown guidance outside kanban references `DotNet.ListPackages`. No test covers the retired page or task log, and this fix touched no test files.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

### Review disposition

Clean after 3 rounds (effort 3, general reviewer). Round 2 reviewed 9c3c8a73. Round 3 reviewed the origin/master merge (7209c426) at ab777992. Neither raised new findings.

- Final counts: 0 open, 4 fixed (M1 and M2 suggestions, M3 and M4 nits), 0 wontfix.
- The full `./bin/dev test` run is not recorded here, so CI covers it.
- Files: `review/review-framework.md`, `review/round-1/`, `review/round-2/` and `review/round-3/`.

### CI conflict fix (round 3)

Merged origin/master (3c1ea695) into task 185. Smoke check the Tools unshipped API against both parents. Expect their exact union with no duplicates. All 722 lines matched, preserving the DotNet removals and both Gh.Command API additions.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs` passed 8 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 20 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.telemetry.cs` passed 14 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.cli-smoke.cs` passed 12 tests.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.
