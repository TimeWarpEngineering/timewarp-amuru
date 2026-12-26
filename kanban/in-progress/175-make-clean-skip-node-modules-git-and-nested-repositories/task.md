# Make clean skip node_modules, .git and nested repositories

## Description

`RepoCleanService.CleanAsync` deletes every untracked folder named `bin` or `obj` in a repository. That includes the `bin` folders inside `node_modules`, so a clean damages installed npm packages. Make the clean stay out of `node_modules`, `.git` and nested repositories.

**amuru uses no npm itself.** The defect hits other repos that use this service through their dev CLI and also have JavaScript tools.

This is the main part of recommendation T3 of the [repository review 173](../../in-progress/173-repository-review-of-timewarp-amuru/repo-review/recommendations.md), finding `RR-gitrepo-01`.

## Evidence

Read on master on 2026-12-25:

- `FindDirectories` in `source/timewarp-amuru-tools/repo/repo-clean-service.cs` walks every folder that is not a link and collects each one named `bin` or `obj`.
- The only other guard is `git ls-files`. It prints nothing for an ignored folder, so `node_modules/<package>/bin` counts as build output and is deleted.
- The CI workflows of timewarp-ramani and timewarp-taratibu run `npm ci --prefix tests/mermaid-parse`. The review found that their dev pipeline then runs this clean before it builds and tests.

Those checks only import the libraries, so nothing has failed so far. A step that runs an npm command after the clean would fail with a missing file.

Two more cases have the same cause. No org repo is known to hit them:

- A branch named `bin/x` is stored in `.git/refs/heads/bin/`, and the clean would delete it.
- The outer repository does not list the files of a nested repository, so a tracked `bin` folder in there would be deleted.

## Requirements

- `FindDirectories` does not enter `.git`, `node_modules`, or a folder below the root that contains `.git`. A worktree or submodule has a `.git` file instead of a folder, so check for both.
- Real build output is still deleted, and the existing guards for links and tracked files stay.
- Add the new rule to the safety rules in the file's Design region.

## Checklist

- [x] Add a failing test in a temporary repository with `node_modules/x/bin`, a branch `bin/x`, and a nested repository with a tracked `bin` file
- [x] Skip those folders in `FindDirectories`
- [x] Test that normal `bin` and `obj` folders are still deleted
- [x] Update the Design region

## Notes

- Tests: `tests/timewarp-amuru/single-file-tests/repo-services/repo-clean-service.cs`. One test there cleans the real checkout; do not copy it. Use a temporary repository, as `CleanAsync_RootBin_…` in the same file does.
- The review's T3 also holds findings `RR-gitrepo-02`, `04`, `12` and `14`. They are not part of this task and not decided yet.
- Other repos get the fix when they update `TimeWarp.Amuru.Tools`.

## Session

- Created: c83e423b-394b-4f0a-9583-af70dfdd65e9 (2026-12-25)
