# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: b83a58ff9fcea25c8012df6c620aa225a7316a43..03db1f56a08c3f92b1a77f3ad9e40ee9c248edce
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt:2

Violation. The version-bump pull request left the public API baseline unpromoted in both packable projects, although AGENTS.md and documentation/developer/guides/releasing.md require the promotion in that pull request. Trigger (produced): <Version> moved to 3.0.0-beta.20 while both PublicAPI.Unshipped.txt files still held changes already released in beta.19. Impact: beta.20 would ship with a wrong baseline. Fix: move the added lines into PublicAPI.Shipped.txt, delete the entries matching each *REMOVED* line, and reset Unshipped to the header. Fixed in e1138922: both Shipped files equal the old entries minus the removals plus the additions, with no duplicate or *REMOVED* lines, and both Unshipped files contain only '#nullable enable'. The recorded post-fix build passed with zero warnings and errors. Recurrence: a proposed ganda repo audit or dev release check that fails when <Version> changes while a packable project's Unshipped file has more than its header.

## Reviewer summary

Round 2 review of task 208 at 03db1f56: M1 is fixed, there are no new findings, and the disposition is clean.

The fix commit e1138922 changes only the four public API files and work.md. I rebuilt the expected PublicAPI.Shipped.txt for each project from b83a58ff (old entries, minus the *REMOVED* entries, plus the added entries) and compared it with the current file. Both match exactly. Amuru had 205 removals and 46 additions, leaving 328 entries. Amuru.Tools had 1,232 removals and 118 additions, leaving 829. Every removal had a matching old entry, and there are no duplicate or *REMOVED* lines. Both Unshipped files now hold only "#nullable enable".

The three package pins and version 3.0.0-beta.20 still match the task, and the implementer's restatement matches it too. The only non-API change under source/ since tag v3.0.0-beta.19 is the version line. The two beta.20 packages on disk list Ramani beta.38 and Terminal beta.11 as expected, and SourceGenerators does not leak into either one.

I did not run a build, test suite or audit. The implementer recorded a clean build after the promotion, 23 of 23 passing in command-mock.cs, and an audit with zero failures and two warnings.

Remaining risk: no full test run is recorded, so the full suite depends on CI for the pull request. The branch is 4 commits behind master, and those commits touch only this task's kanban files.

I updated the review section of work.md with the round 2 result and disposition and left it unstaged for the host.
