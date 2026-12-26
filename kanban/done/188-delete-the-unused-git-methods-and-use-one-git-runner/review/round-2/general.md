# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: d85c12108b64e57a00e1c7ed17c8f864270b2f07..49dcefdaf01e6e99627c040b37fed5bf913a79af
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru-analyzers/git-helper-table.cs:69

Opportunity. ArgumentSlot.Shaped still takes a prefix, but the only row that needed one (BranchExistsAsync, refs/heads/) is deleted by this task. Trigger (produced): the one remaining Shaped row, GetCommitsAheadAsync, passes string.Empty. Impact: a parameter, a field and one StartsWith check that never decide anything; behavior is correct. Fix: drop prefix from Shaped and from ArgumentSlot, and keep ShellArgument.Prefix, which the leading '-' check uses. Recurrence: none worth adding. Wontfix rationale: no effect on behavior, and not worth a separate fix pass. Round 2: unchanged by the merge.

### M2 — Severity: nit — Status: wontfix

- Location: tests/timewarp-amuru/single-file-tests/git-commands/git.get-worktree-path.cs:9

Opportunity. The test's Design region still says 'A missing branch returns null'. The method now returns a successful GitWorktreePathResult with a null Path, and the file also has a failed-list test that the region does not mention. Trigger (produced): reading the region after this change. Impact: a slightly stale description; the assertions are correct. Fix: say that a missing branch succeeds with a null Path and that a failed list stops UpdateBranchAsync with git's error. Recurrence: none cheap. Wontfix rationale: wording only, and the source file's own Design region states the contract correctly. Round 2: unchanged by the merge.

## Reviewer notes

I reviewed the delta since round 1: merge commit b1594571, which brings in master at d85c1210, and the kitchen commits around it.

Merge resolution: replaying the merge shows one conflict, in the Tools PublicAPI.Unshipped.txt. The resolution only removes the markers and keeps both sides. The file has no duplicate lines, and every *REMOVED* line matches a line in the Shipped file. The only other hand edit in the merge is to this task's work.md.

Task change preserved: outside kanban, the added and removed lines against master are identical to those reviewed in round 1.

Overlap with master: the merge brings in Gh.Command and the tail rework. No C# source, test, tool or sample, and no current doc, mentions a deleted Git member. Master's edit to typed-builder-table.cs only exempts Gh.Command and leaves the Git rows alone.

Record: work.md lists a passing build, eight targeted test files and the audit after the merge, which covers the resolved file. The restatement still matches the task, so there is no misread to record.

Pull request: the pushed head b1594571 conflicts with master at 729fc46e only in this task's work.md. A trial merge of the local head 49dcefda is clean, so the host's push should clear it. CI on the pushed head was still running.

Conclusion: approved with no new findings. M1 and M2 stay wontfix. I ran no targeted test command, because no suspected bug needed one.
