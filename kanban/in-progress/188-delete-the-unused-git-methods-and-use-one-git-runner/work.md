## Goal (implementer restatement)

Delete the unused Git methods and use one git runner
- **RR-gitrepo-10:** Delete `BranchExistsAsync`, `SetUpstreamAsync`, `IsWorktree`, `UpdateWorktreeAsync`, `UpdateDefaultWorktreeAsync`, `GetDefaultWorktreePathAsync` and `ParseWorktreeList`, with their analyzer rows, tests and public API lines. Keep `WorktreeAddNewBranchAsync`: Steven chose to keep it and do task 166.
- **RR-gitrepo-13:** Use one git runner and one worktree parser. Use `GitBuilder` and `ErrorTextOr` everywhere, have the list method return the parsed entries, look up the branch in them, and delete the two dead branches.
- **RR-gitrepo-05:** `WorktreeRemoveAsync` reads a relative path against two different folders. `worktreePath = Path.GetFullPath(worktreePath)` as the first line.
- **RR-gitrepo-09:** Let `GetWorktreePathAsync` tell a failed `git worktree list` from "not checked out" (`source/timewarp-amuru-tools/git-commands/git.get-worktree-path.cs:32-35`).
- **RR-docs-14:** After those deletions, replace `git-commands.md` with one short example for each group that is left. Drop the copied signatures and record definitions.

## Session

- 2026-12-26. Checked task 173 decisions, T15, disposition and boundary findings against the claim. Task 166 added noTrack, which stays.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:48:44Z

## Results

Removed seven unused Git helpers and their obsolete result types and analyzer rules. Git commands now share one runner and worktree parser. Worktree listing returns parsed entries, and a failed lookup stops a branch update before it can fetch. Relative removal paths resolve from the caller's directory. Updated the Git reference, README and skill examples.

### How to validate

- Smoke — run the commands below in order. The dev CLI has no test file parameter, so run each file separately.
- Expect — a checked-out branch yields its path, an absent branch succeeds with a null path, and a failed listing preserves Git's error without fetching. Removal from a nested directory finds the intended worktree. Analyzer suggestions match the remaining helpers.

### Gates

- `./bin/dev build` passed with zero warnings and errors after fixing RS0026 and TWA0023.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.git.cs` passed (5 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed (19 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.get-worktree-path.cs` passed (3 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.worktree-add.cs` passed (2 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.worktree-list-porcelain.cs` passed (3 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.worktree-remove.cs` passed (2 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.update-branch.cs` passed (4 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.clone-bare.cs` passed (2 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.get-repository-name.cs` passed (3 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.worktree-add-new-branch.cs` passed (5 tests).

- `ganda repo audit --fix` passed (45 checks, zero warnings).

### Migration

Read `GitWorktreeListResult.Entries` directly. Check `GitWorktreePathResult.Success` before reading `Path`. The new lookup uses one optional repository path to avoid introducing two overloads with optional parameters. Pass a token by name when omitting that path.
