# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 21ad539331259c116879daf654fa48b0b8746e3f..2b44fbf39f79f83f7a7241e78c379fa23f3b3628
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
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: documentation/developer/reference/git-commands.md:240

Opportunity. Documentation gap: the Behavior list for GetCommitsAheadOfDefaultBranchAsync says it counts commits using GetCommitsAheadAsync() but not that the comparison is now against origin/<name>. Trigger (produced): a reader with unpushed commits on local master, or with a stale fetch, cannot tell from the page which copy of the branch is counted. Impact: reader confusion only; the code is correct and its Design region states the rule. Fix: say in step 2 that the count is against origin/<default branch> as of the last fetch. Recurrence: none needed. Wontfix rationale: task 188 (RR-docs-14) depends on 179 and replaces this file with short examples, so a fix pass here would edit text that is about to be removed.

## Reviewer summary

The change is correct and matches the task. GetCommitsAheadOfDefaultBranchAsync now counts against origin/<default branch> instead of the local copy. The default branch resolver only succeeds from origin refs, so the new range uses the same source as the detection. Explicit GetCommitsAheadAsync comparisons are unchanged. The skipped real-repository test is replaced by one that runs against a temporary clone and covers both a stale and a deleted local master. The mocked test now expects origin/main..HEAD.

I reviewed by reading the diff and the recorded results. I ran no build, tests or audit. The implementer recorded a clean build, both focused tests passing and a clean audit; no full test suite run is recorded, so CI covers that.

There is one nit, marked wontfix: the git reference page does not say the count is against the remote-tracking branch. Task 188 depends on this task and replaces that page. I added the review disposition (accepted-exceptions) to work.md and left it unstaged for the host.
