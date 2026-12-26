## Goal (implementer restatement)

- Count commits ahead against the remote default branch.
"Commits ahead of the default branch" counts against the local copy of that branch. The number is wrong when that copy is behind, and the call fails when there is none.
- **RR-gitrepo-03:** "Commits ahead of the default branch" counts against the local copy of that branch. Count against `origin/<name>` in `GetCommitsAheadOfDefaultBranchAsync`. Other ganda code already compares with `origin/{defaultBranch}` (`attest-kitchen-scope.cs:66`, `branch-build-diff.cs:47`).

## Session

2026-12-26. Verified task 173 T5 and RR-gitrepo-03 against the current default branch resolver, count helper and mocked range.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:36:29Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 288be43a-c688-43df-88c4-7a4fa6c2f9ca, max-turns 80, artifacts verdict.json — 2026-12-26T05:40:46Z

## Results

GetCommitsAheadOfDefaultBranchAsync now counts from the remote-tracking branch resolved through origin. A stale local default branch no longer inflates the count, and a missing local branch no longer causes a revision error. Explicit branch comparisons are unchanged.

### How to validate

- Smoke — Run the focused test below. It fetches a new base commit into a temporary clone, adds one feature commit, then deletes local master between counts.
- Expect — Both counts succeed and return one. The mocked main lookup runs `git rev-list --count origin/main..HEAD`.

### Gates

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/git-commands/git.get-commits-ahead-of-default-branch.cs` passed both tests after correcting TWA0023 variable names.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

### Review

- Round 1, effort 1, roster `general`, reviewed commit 2b44fbf.
- Final counts: 0 open, 0 fixed, 1 wontfix (nit).
- Disposition: `accepted-exceptions`. M1: `documentation/developer/reference/git-commands.md:238-240` does not say the count is against `origin/<name>`. Left as is because task 188 (RR-docs-14, depends on 179) replaces that file.
- The restatement matches the task. No misread.
- Files: `review/review-framework.md`, `review/round-1/`.

## Review

- Round 1: Done

## Parked

2026-12-26 at merge: gh pr merge failed: GraphQL: Base branch was modified. Review and try the merge again. (mergePullRequest)

No failing command output.
