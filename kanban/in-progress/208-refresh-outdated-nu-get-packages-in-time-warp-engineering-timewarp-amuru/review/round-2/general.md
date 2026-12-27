# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: b83a58ff9fcea25c8012df6c620aa225a7316a43..03db1f56a08c3f92b1a77f3ad9e40ee9c248edce
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt:2

Violation. The version-bump pull request left the public API baseline unpromoted in both packable projects, although AGENTS.md and documentation/developer/guides/releasing.md require the promotion in that pull request. Trigger (produced): <Version> moved to 3.0.0-beta.20 while both PublicAPI.Unshipped.txt files still held changes already released in beta.19. Impact: beta.20 would ship with a wrong baseline. Fix: move the added lines into PublicAPI.Shipped.txt, delete the entries matching each *REMOVED* line, and reset Unshipped to the header. Fixed in e1138922: both Shipped files equal the old entries minus the removals plus the additions, with no duplicate or *REMOVED* lines, and both Unshipped files contain only '#nullable enable'. The recorded post-fix build passed with zero warnings and errors. Recurrence: a proposed ganda repo audit or dev release check that fails when <Version> changes while a packable project's Unshipped file has more than its header.

## Reviewer notes

Reviewed the delta b83a58ff..03db1f56, whose only product changes are the four PublicAPI files. Rebuilt each expected Shipped file from the pre-fix Shipped and Unshipped files and compared it as a sorted set with the current file: exact match in both projects (328 entries in Amuru, 829 in Amuru.Tools). Every *REMOVED* line had a match, and no duplicates or *REMOVED* lines remain. Both Unshipped files are header only. Rechecked the full branch diff: the three pins and the version match the task and the restatement, so there is no misread. The only non-API change under source/ since v3.0.0-beta.19 is the version line. No stale references to the old pins or version remain outside historical release notes. The beta.20 nuspecs on disk show the expected dependencies. The recorded validation covers the post-fix build, one test file, package inspection and the audit; the full test suite rests on CI. M1 is fixed and there are no new findings.
