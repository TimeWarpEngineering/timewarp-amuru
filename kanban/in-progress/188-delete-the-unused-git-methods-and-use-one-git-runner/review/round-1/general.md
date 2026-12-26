# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 4a44bcb4fb1d95b10e33df79e74bf4230a703357..0cf2a4cebf362a2de8618bf29a7bf50b7cfb9cb7
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru-analyzers/git-helper-table.cs:69

Opportunity. ArgumentSlot.Shaped still takes a prefix, but the only row that needed one (BranchExistsAsync, refs/heads/) is deleted here. Trigger (produced): the one remaining Shaped row, GetCommitsAheadAsync, passes string.Empty. Impact: a parameter, a field and one StartsWith check that never decide anything; behavior is correct. Fix: drop prefix from Shaped and from ArgumentSlot, and keep ShellArgument.Prefix, which the leading '-' check uses. Recurrence: none worth adding. Wontfix rationale: no effect on behavior, and not worth a separate fix pass.

### M2 — Severity: nit — Status: wontfix

- Location: tests/timewarp-amuru/single-file-tests/git-commands/git.get-worktree-path.cs:9

Opportunity. The test's Design region still says 'A missing branch returns null'. The method now returns a successful GitWorktreePathResult with a null Path, and the file also has a new failed-list test that the region does not mention. Trigger (produced): reading the region after this change. Impact: a slightly stale description; the assertions are correct. Fix: say that a missing branch succeeds with a null Path and that a failed list stops UpdateBranchAsync with git's error. Recurrence: none cheap. Wontfix rationale: wording only, and the source file's own Design region states the contract correctly.

## Reviewer notes

I reviewed the full diff against the task, the implementer restatement and the original task 173 findings (RR-gitrepo-05, 09, 10, 13 and RR-docs-14). The restatement matches the task, so there is no misread to record.

Correctness: every git call in git-commands now uses GitBuilder, and the changed failure paths use ErrorTextOr. The parser still handles bare, detached and final entries without the two dead branches, and the list test covers all three. GetWorktreePathAsync compares the full refs/heads/<branch> name and returns a failed list as a failure. UpdateBranchAsync returns that failure before any fetch, and a strict-mock test covers it. WorktreeRemoveAsync makes the path absolute before both uses, and a real worktree test covers a relative path from another folder.

Public API: each new *REMOVED* line has a matching line in the Shipped file, and the new result members are listed.

Analyzer: the upstream check and its helper code were used only by the deleted row. All remaining rows name existing Git methods. The deleted test cases covered only deleted behavior, and the linked-worktree pull is still tested through UpdateBranchAsync.

Docs: the examples in git-commands.md, readme.md and the tw-amuru skill match the current API. The release notes for 2.0.0 still name the old methods, which is correct history.

Consumers: I searched the C# files in the master checkouts of the other TimeWarpEngineering repositories on this machine. Only timewarp-ganda calls the affected methods, and it calls none of the deleted ones. It does read the removed Porcelain property, so it needs a small edit when it takes this version.

Merge: a trial merge with master conflicts only in the tools PublicAPI.Unshipped.txt, and both sides should be kept.

Conclusion: approved with two wontfix nits. I ran no targeted test command, because no suspected bug needed one.
