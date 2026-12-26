# Review round 3 — merged

Written by the host from review/round-3/verdict.json.

- Scope reviewed: e2db2a101c6e18c8bccab5826e541ec6fa3b54d5..623094500d9f0ce7055fbd174e28a0fd22e7d023
- Round: 3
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

Opportunity. ArgumentSlot.Shaped still takes a prefix, but the only row that needed one (BranchExistsAsync, refs/heads/) is deleted by this task. Trigger (produced): the one remaining Shaped row, GetCommitsAheadAsync, passes string.Empty. Impact: a parameter, a field and one StartsWith check that never decide anything; behavior is correct. Fix: drop prefix from Shaped and from ArgumentSlot, and keep ShellArgument.Prefix, which the leading '-' check uses. Recurrence: none worth adding. Wontfix rationale: no effect on behavior, and not worth a separate fix pass. Round 3: unchanged by the merge.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/git-commands/git.get-worktree-path.cs:9

Opportunity. The test's Design region still says 'A missing branch returns null'. The method now returns a successful GitWorktreePathResult with a null Path, and the file also has a failed-list test that the region does not mention. Trigger (produced): reading the region after this change. Impact: a slightly stale description; the assertions are correct. Fix: say that a missing branch succeeds with a null Path and that a failed list stops UpdateBranchAsync with git's error. Recurrence: none cheap. Wontfix rationale: wording only, and the source file's own Design region states the contract correctly. Round 3: unchanged by the merge.

## Reviewer summary

Round 3 found no new problems. The second merge of master is correct and nothing is open. M1 and M2 from round 1 stay wontfix, so the disposition is still accepted-exceptions.

The only change since round 2 is the merge of master at e2db2a10 (commit 8eda55a8), which brings in task 185's DotNet builder removals, plus kitchen files.
- The one product conflict was in the Tools PublicAPI.Unshipped.txt. The resolved file has all 722 lines from master and this task's 97 Git lines, with no duplicates or leftover markers.
- Outside the kanban folder, the task's added and removed lines against master are the same as in round 2.
- No code, test, tool, sample or skill uses a deleted Git member. The names remain only in the 2.0.0 release notes and the public API files, where they belong.

I ran no build, tests or audit. work.md records a passing build, 15 single test files and the audit after this merge. It lists no full test run; CI covers that.

PR #189 (https://github.com/TimeWarpEngineering/timewarp-amuru/pull/189):
1. GitHub now shows it as mergeable. The local head 62309450 also merges cleanly with current master (00b2173d), which has only gained kanban changes since the merge.
2. CI on the pushed head 8eda55a8 was still running when I last checked, so it is not green yet. The two earlier CI runs on this branch passed. The local head adds only a work.md commit.

The timewarp-ganda follow-up from round 1 still applies: source/timewarp-zana/git/worktree-service.cs:197 reads the removed Porcelain property and must switch to Entries when ganda takes this version.

I added the round 3 disposition to work.md and left it unstaged.
