## Goal (implementer restatement)

- Count commits ahead against the remote default branch.
"Commits ahead of the default branch" counts against the local copy of that branch. The number is wrong when that copy is behind, and the call fails when there is none.
- **RR-gitrepo-03:** "Commits ahead of the default branch" counts against the local copy of that branch. Count against `origin/<name>` in `GetCommitsAheadOfDefaultBranchAsync`. Other ganda code already compares with `origin/{defaultBranch}` (`attest-kitchen-scope.cs:66`, `branch-build-diff.cs:47`).

## Session

2026-12-26. Verified task 173 T5 and RR-gitrepo-03 against the current default branch resolver, count helper and mocked range.

## Results

GetCommitsAheadOfDefaultBranchAsync now counts from the remote-tracking branch resolved through origin. A stale local default branch no longer inflates the count, and a missing local branch no longer causes a revision error. Explicit branch comparisons are unchanged.

### How to validate

- Smoke — Run the focused test below. It fetches a new base commit into a temporary clone, adds one feature commit, then deletes local master between counts.
- Expect — Both counts succeed and return one. The mocked main lookup runs `git rev-list --count origin/main..HEAD`.

### Gates

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.get-commits-ahead-of-default-branch.cs` passed both tests after correcting TWA0023 variable names.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.
