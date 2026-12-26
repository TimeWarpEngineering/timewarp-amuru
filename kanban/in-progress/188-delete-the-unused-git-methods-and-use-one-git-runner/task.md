# Delete the unused Git methods and use one git runner

## Description

Seven public `Git` methods have no caller. The rest start git in several different ways and parse the worktree list twice.

## Depends on

- 179
- 183
- 166

## Checklist

- [x] **RR-gitrepo-10:** Delete `BranchExistsAsync`, `SetUpstreamAsync`, `IsWorktree`, `UpdateWorktreeAsync`, `UpdateDefaultWorktreeAsync`, `GetDefaultWorktreePathAsync` and `ParseWorktreeList`, with their analyzer rows, tests and public API lines. Keep `WorktreeAddNewBranchAsync`: Steven chose to keep it and do task 166.
- [x] **RR-gitrepo-13:** Use one git runner and one worktree parser. Use `GitBuilder` and `ErrorTextOr` everywhere, have the list method return the parsed entries, look up the branch in them, and delete the two dead branches.
- [x] **RR-gitrepo-05:** `WorktreeRemoveAsync` reads a relative path against two different folders. `worktreePath = Path.GetFullPath(worktreePath)` as the first line.
- [x] **RR-gitrepo-09:** Let `GetWorktreePathAsync` tell a failed `git worktree list` from "not checked out" (`source/timewarp-amuru-tools/git-commands/git.get-worktree-path.cs:32-35`).
- [x] **RR-docs-14:** After those deletions, replace `git-commands.md` with one short example for each group that is left. Drop the copied signatures and record definitions.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T15 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T15 in `repo-review/recommendations.md`, and RR-gitrepo-10, RR-gitrepo-13, RR-gitrepo-05, RR-gitrepo-09, RR-docs-14 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
