## Session

2026-12-26 · Implementer · Codex · uncapped
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:36:22Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f704763a-00bf-4a20-bf23-4643b2acd228, max-turns 200, artifacts verdict.json — 2026-12-26T06:38:43Z

## Goal (implementer restatement)

- Delete the DotNet builders without a caller
- **RR-dotnet-09:** Delete `dot-net.workload.cs`, `dot-net.watch.cs`, `dot-net.sln.cs`, `dot-net.reference.cs`, `dot-net.package-search.cs`, `dot-net.list-packages.cs` and `dot-net.remove-package.cs`, with their tests and analyzer rows. `DotNet.Builder().WithArguments(…)` still reaches every command.
- Delete the unused members of the builders that stay: `NuGet()` `Delete`, `Verify`, `Why` and the source commands, `Tool()` `Update`, `List` and `Search`, `New()` `Search` and `Update`, and every `UserSecrets()` member except `List`. Search the org checkouts again first.
- Move `workload`, `watch`, `sln`, `solution`, `reference`, `list` and `remove` to `DotNetGapVerbs` in the same change. Without that the analyzer gives wrong advice for them.
- Closes RR-dotnet-01, RR-dotnet-02 and RR-dotnet-05, which are in the deleted files.

## Review

- Round 1: Blocked — open M1, M2, M3, M4

## Notes

Task 173's decision 2 answers the T12 question about partial builders. Before removal, a search across 37 org master/main checkouts and linked worktrees found no external C# callers of the removed APIs. The separate timewarp-software copy of the Amuru skill still has old examples.

## Results

Removed seven unused DotNet command families and the unused NuGet, Tool, New and UserSecrets subcommands. This breaks source compatibility for those APIs. Use `DotNet.Builder().WithArguments(...)` for the same CLI commands. Updated the public API removal manifest, analyzer guidance, examples and tests. Validation tests now exercise retained commands.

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
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs` passed (7 tests).
- `ganda repo audit --fix` flagged four stale file length entries. Removed the entries and reran the audit successfully (44 passed, one unrelated warning for active task 187).
