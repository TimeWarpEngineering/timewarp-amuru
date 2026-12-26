# WorktreeAddNewBranchAsync can create a branch with no tracking

## Description

`Git.WorktreeAddNewBranchAsync(repositoryPath, worktreePath, newBranchName, startPoint)` runs `git worktree add -b <branch> <path> [<start>]`. With git's default `branch.autoSetupMerge`, a branch cut from a remote-tracking start point such as `origin/master` tracks that start point.

timewarp-ganda cuts task branches from `origin/<home>` and then writes the branch's own upstream (`origin/<branch>`). Between the add and that write, the branch tracks home, and a repo audit in that window fails `task-branch-upstream`. timewarp-ganda task 877 fixed this by running `git worktree add --no-track -b …` through `Shell.Builder`, because this helper has no way to pass `--no-track`.

Add a way to create the branch with no tracking, so timewarp-ganda can go back to the helper.

## Requirements

1. `WorktreeAddNewBranchAsync` can pass `--no-track` (for example a `bool noTrack = false` parameter placed before `cancellationToken`, or a new overload). The default keeps today's command line.
2. The git helper table in `source/timewarp-amuru-analyzers/git-helper-table.cs` matches the `--no-track` command shape too, so a raw `Shell.Builder("git")` call with `worktree add --no-track -b` is pointed at the helper.

## Checklist

- [x] Test: with `branch.autoSetupMerge=true` and start point `origin/main`, the no-track call leaves `branch.<b>.merge` unset; the default call still sets it
- [x] Add the no-track option (requirement 1)
- [x] Extend the analyzer helper table (requirement 2)
- [x] Record Results and How to validate

## Session

- Created: 1005362 (2026-12-17)

## Notes

- Filed from timewarp-ganda task 877 (requirement 4). After this releases, timewarp-ganda can replace `WorktreeService.WorktreeAddNewBranchNoTrackAsync` in `source/timewarp-zana/git/worktree-service.cs` with the helper.
