## Goal (implementer restatement)

Delete the unused Git methods and use one git runner
- **RR-gitrepo-10:** Delete `BranchExistsAsync`, `SetUpstreamAsync`, `IsWorktree`, `UpdateWorktreeAsync`, `UpdateDefaultWorktreeAsync`, `GetDefaultWorktreePathAsync` and `ParseWorktreeList`, with their analyzer rows, tests and public API lines. Keep `WorktreeAddNewBranchAsync`: Steven chose to keep it and do task 166.
- **RR-gitrepo-13:** Use one git runner and one worktree parser. Use `GitBuilder` and `ErrorTextOr` everywhere, have the list method return the parsed entries, look up the branch in them, and delete the two dead branches.
- **RR-gitrepo-05:** `WorktreeRemoveAsync` reads a relative path against two different folders. `worktreePath = Path.GetFullPath(worktreePath)` as the first line.
- **RR-gitrepo-09:** Let `GetWorktreePathAsync` tell a failed `git worktree list` from "not checked out" (`source/timewarp-amuru-tools/git-commands/git.get-worktree-path.cs:32-35`).
- **RR-docs-14:** After those deletions, replace `git-commands.md` with one short example for each group that is left. Drop the copied signatures and record definitions.

## Session

- 2026-12-26. Fix pass 3 merged origin/master at e2db2a10 into the task branch. Verified all 722 lines from master and 97 additional Git entries appear exactly once in the Tools API file.

- 2026-12-26. Checked task 173 decisions, T15, disposition and boundary findings against the claim. Task 166 added noTrack, which stays.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:48:44Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 1868b69c-efbe-4167-8164-3aa947ae1fef, max-turns 200, artifacts verdict.json — 2026-12-26T06:51:01Z

- 2026-12-26. Fix pass 2 merged origin/master at d85c1210 into the claim. Verified the resolved Tools API file matches the task version plus both Gh.Command declarations from master.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:54:20Z
- Conflict: ci found origin/master (d85c12108) conflicting in source/timewarp-amuru-tools/public-api/PublicAPI.Unshipped.txt; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T06:51:20Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T07:02:39Z
- Conflict: ci found origin/master (ede7e0c99) conflicting in source/timewarp-amuru-tools/public-api/PublicAPI.Unshipped.txt; implement merges that commit and resolves (try 2 of 2) — 2026-12-26T06:59:01Z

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

### Fix pass 2 validation

- Smoke — build and run the following files in sequence.
- Expect — the public API analyzer accepts both sets of changes, Gh.Command emits the expected telemetry and Git worktree lookups retain their error handling.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.telemetry.cs` passed (14 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed (19 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.get-worktree-path.cs` passed (3 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.worktree-list-porcelain.cs` passed (3 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.update-branch.cs` passed (4 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.fetch.cs` passed (3 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.configure-fetch-refspec.cs` passed (2 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.set-remote-head-auto.cs` passed (2 tests).
- `ganda repo audit --fix` passed (44 checks passed, zero failures, one advisory for the separate live task 185).

### Fix pass 3 validation

- Smoke — build the combined API and run these files sequentially.
- Expect — the public API analyzer accepts the Git and DotNet changes, builder mappings match the public surface and worktree lookups distinguish absent branches from errors.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed (20 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs` passed (8 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.cli-smoke.cs` passed (12 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.new.cs` passed (7 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs` passed (6 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.tool.cs` passed (17 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.user-secrets.cs` passed (5 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.validation.cs` passed (8 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.get-worktree-path.cs` passed (3 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.worktree-list-porcelain.cs` passed (3 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.worktree-add-new-branch.cs` passed (5 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.update-branch.cs` passed (4 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.fetch.cs` passed (3 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.configure-fetch-refspec.cs` passed (2 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.set-remote-head-auto.cs` passed (2 tests).

- `ganda repo audit --fix` passed (45 checks, zero failures or warnings).

### Migration

Read `GitWorktreeListResult.Entries` directly. Check `GitWorktreePathResult.Success` before reading `Path`. The new lookup uses one optional repository path to avoid introducing two overloads with optional parameters. Pass a token by name when omitting that path.

### Review disposition

- Round 1, effort 3, roster `general`, commit `0cf2a4cebf362a2de8618bf29a7bf50b7cfb9cb7`. Outcome: accepted-exceptions, 0 open.
- Counts: 0 bugs, 0 suggestions, 2 nits (both wontfix).
- M1 (wontfix): `ArgumentSlot.Shaped` keeps a `prefix` parameter that every remaining row passes as empty. It has no effect on behavior.
- M2 (wontfix): the Design region of the `git.get-worktree-path.cs` test still says a missing branch returns null. The assertions are correct.
- The restatement matches the task, so no misread is recorded.
- The review read the diff and the recorded gates. It ran no build, test or audit.
- Before merge: `PublicAPI.Unshipped.txt` conflicts with master at `3c1ea695`. Keep both sides (the two `Gh.Command` lines from master and this task's Git lines).
- Follow-up in timewarp-ganda when it takes this version: `source/timewarp-zana/git/worktree-service.cs:197` reads `GitWorktreeListResult.Porcelain`, which is gone. `Entries` carries every field that code uses.
- Round 2, roster `general`, commit `49dcefdaf01e6e99627c040b37fed5bf913a79af`. Scope: the merge of master at `d85c1210`. Outcome: accepted-exceptions, 0 open, no new findings. M1 and M2 stay wontfix.
- The round 1 `PublicAPI.Unshipped.txt` conflict is resolved: both `Gh.Command` lines and every Git line are present, with no duplicates. The task's product diff against master is the same as in round 1.
- Round 3, roster `general`, commit `623094500d9f0ce7055fbd174e28a0fd22e7d023`. Scope: the merge of master at `e2db2a10`. Outcome: accepted-exceptions, 0 open, no new findings. M1 and M2 stay wontfix.
- The second `PublicAPI.Unshipped.txt` conflict is resolved: all 722 lines from master and this task's 97 Git lines are present, with no duplicates. The task's product diff against master is the same as in round 2.
- Files: `review/review-framework.md`, `review/round-1/`, `review/round-2/`, `review/round-3/`.

## Review

- Round 1: Done
- Round 2: Done
- Round 3: Done
