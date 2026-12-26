# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 21ad539331259c116879daf654fa48b0b8746e3f..2b44fbf39f79f83f7a7241e78c379fa23f3b3628
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: documentation/developer/reference/git-commands.md:240

Opportunity. Documentation gap: the Behavior list for GetCommitsAheadOfDefaultBranchAsync says it counts commits using GetCommitsAheadAsync() but not that the comparison is now against origin/<name>. Trigger (produced): a reader with unpushed commits on local master, or with a stale fetch, cannot tell from the page which copy of the branch is counted. Impact: reader confusion only; the code is correct and its Design region states the rule. Fix: say in step 2 that the count is against origin/<default branch> as of the last fetch. Recurrence: none needed. Wontfix rationale: task 188 (RR-docs-14) depends on 179 and replaces this file with short examples, so a fix pass here would edit text that is about to be removed.

## Reviewer notes

Reviewed the diff from origin/master to 2b44fbf, the default branch resolver, both count overloads, in-repo references, the test fixture, the git reference page, the tw-amuru skill example, and the originating finding RR-gitrepo-03 in task 173.

Correctness: GetDefaultBranchAsync resolves the name only from refs/remotes/origin/HEAD or an existing refs/remotes/origin/<main|master|dev>, then drops the origin/ prefix. Adding the prefix back at the one call site gives the ref that was detected. Failure paths still return a failed result with an error message. The public API is unchanged, so no PublicAPI entry is needed.

Tests: the new real-repository test fetches a newer base commit without moving local master, expects a count of 1, then deletes local master and expects 1 again. The old code would count 2 in the first case and fail in the second, so the test guards both triggers. The fixture throws when git fails and pins the initial branch to master. Changing the mocked range to origin/main..HEAD is the intended contract change, not a weakened check. The removed real-repository test was marked Skip and never ran.

Record: the implementer's restatement matches the task, with no misread. Results, How to validate and the gates cover the change; the recorded test run is the focused file only. No targeted command was needed.

Conclusion: no bugs. One documentation nit, wontfix because task 188 replaces the page.
