# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 4a44bcb4fb1d95b10e33df79e74bf4230a703357..0cf2a4cebf362a2de8618bf29a7bf50b7cfb9cb7
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 2 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru-analyzers/git-helper-table.cs:69

Opportunity. ArgumentSlot.Shaped still takes a prefix, but the only row that needed one (BranchExistsAsync, refs/heads/) is deleted here. Trigger (produced): the one remaining Shaped row, GetCommitsAheadAsync, passes string.Empty. Impact: a parameter, a field and one StartsWith check that never decide anything; behavior is correct. Fix: drop prefix from Shaped and from ArgumentSlot, and keep ShellArgument.Prefix, which the leading '-' check uses. Recurrence: none worth adding. Wontfix rationale: no effect on behavior, and not worth a separate fix pass.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/git-commands/git.get-worktree-path.cs:9

Opportunity. The test's Design region still says 'A missing branch returns null'. The method now returns a successful GitWorktreePathResult with a null Path, and the file also has a new failed-list test that the region does not mention. Trigger (produced): reading the region after this change. Impact: a slightly stale description; the assertions are correct. Fix: say that a missing branch succeeds with a null Path and that a failed list stops UpdateBranchAsync with git's error. Recurrence: none cheap. Wontfix rationale: wording only, and the source file's own Design region states the contract correctly.

## Reviewer summary

The change does what task 188 asks, and I found no bugs. I recorded two nits as wontfix, so nothing is open and the disposition is accepted-exceptions.

All five checklist items are done:
- The seven unused Git methods are gone, along with their analyzer rows, tests and public API lines. WorktreeAddNewBranchAsync stays.
- Every git call in git-commands goes through GitBuilder, and there is one worktree parser.
- A failed worktree list now stops UpdateBranchAsync before it fetches, and git's own error is kept.
- WorktreeRemoveAsync resolves a relative path once, as its first line.
- The git reference is now one short example per group.

I ran no build, tests or audit. This review rests on reading the diff, its callers and the gates recorded in work.md. That record lists the build, ten single test files and the audit as passing. It does not list a full test run or typed-builder-table.cs, the test that checks analyzer rows against real Git methods. I compared those rows with the source by hand and they match.

Two things to handle:
1. The branch conflicts with master at 3c1ea695, only in source/timewarp-amuru-tools/public-api/PublicAPI.Unshipped.txt. Keep both sides: the two Gh.Command lines from master and this task's Git lines.
2. timewarp-ganda will stop compiling when it takes this version. source/timewarp-zana/git/worktree-service.cs:197 reads GitWorktreeListResult.Porcelain, which this task removes. Entries carries every field that code uses. Ganda is pinned to 3.0.0-beta.18, so nothing breaks today.

I added the review disposition to work.md and left it unstaged.
