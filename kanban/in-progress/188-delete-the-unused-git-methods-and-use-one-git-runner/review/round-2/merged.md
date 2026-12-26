# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: d85c12108b64e57a00e1c7ed17c8f864270b2f07..49dcefdaf01e6e99627c040b37fed5bf913a79af
- Round: 2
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

Opportunity. ArgumentSlot.Shaped still takes a prefix, but the only row that needed one (BranchExistsAsync, refs/heads/) is deleted by this task. Trigger (produced): the one remaining Shaped row, GetCommitsAheadAsync, passes string.Empty. Impact: a parameter, a field and one StartsWith check that never decide anything; behavior is correct. Fix: drop prefix from Shaped and from ArgumentSlot, and keep ShellArgument.Prefix, which the leading '-' check uses. Recurrence: none worth adding. Wontfix rationale: no effect on behavior, and not worth a separate fix pass. Round 2: unchanged by the merge.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/git-commands/git.get-worktree-path.cs:9

Opportunity. The test's Design region still says 'A missing branch returns null'. The method now returns a successful GitWorktreePathResult with a null Path, and the file also has a failed-list test that the region does not mention. Trigger (produced): reading the region after this change. Impact: a slightly stale description; the assertions are correct. Fix: say that a missing branch succeeds with a null Path and that a failed list stops UpdateBranchAsync with git's error. Recurrence: none cheap. Wontfix rationale: wording only, and the source file's own Design region states the contract correctly. Round 2: unchanged by the merge.

## Reviewer summary

Round 2 found no new problems. The merge of master is correct and nothing is open. M1 and M2 from round 1 stay wontfix, so the disposition is still accepted-exceptions.

The only change since round 1 is the merge of master at d85c1210 (commit b1594571), plus kitchen files.
- The one conflict was in the Tools PublicAPI.Unshipped.txt. The resolution keeps both Gh.Command lines from master and all of this task's Git lines, with no duplicates or leftover markers.
- Outside the kanban folder, the task's added and removed lines against master are the same as in round 1.
- The code that came in from master uses none of the deleted Git members.

I ran no build, tests or audit. work.md records a passing build, eight single test files and the audit after the merge. It does not list typed-builder-table.cs, which master changed in this merge. That change only exempts Gh.Command and does not touch the Git rows.

Before merging PR #189 (https://github.com/TimeWarpEngineering/timewarp-amuru/pull/189):
1. GitHub shows the PR as conflicting, because its pushed head is still b1594571. The conflict is only in this task's work.md. The local commit 49dcefda merges cleanly with current master (729fc46e), so pushing the host's kitchen commit should clear it. No code fix is needed.
2. CI on b1594571 was still running when I last checked, so it is not green yet.

The timewarp-ganda follow-up from round 1 still applies: source/timewarp-zana/git/worktree-service.cs:197 reads the removed Porcelain property and must switch to Entries when ganda takes this version.

I added the round 2 disposition to work.md and left it unstaged.
