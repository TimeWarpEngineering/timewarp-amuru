# Review round 3 — merged

Written by the host from review/round-3/verdict.json.

- Scope reviewed: c63f4252dd6eb351c914d7b1ae8d0da0c825aaf2..c15748d65b2647fc43366e07614b17e2ccaaeb41
- Round: 3
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt:2

Violation. The version-bump pull request left the public API baseline unpromoted in both packable projects, although AGENTS.md and documentation/developer/guides/releasing.md require the promotion in that pull request. Trigger (produced): <Version> moved to 3.0.0-beta.20 while both PublicAPI.Unshipped.txt files still held changes already released in beta.19. Impact: beta.20 would ship with a wrong baseline. Fix: move the added lines into PublicAPI.Shipped.txt, delete the entries matching each *REMOVED* line, and reset Unshipped to the header. Fixed in e1138922 and verified in round 2. The round 3 delta does not touch the public API files. Recurrence: a proposed ganda repo audit or dev release check that fails when <Version> changes while a packable project's Unshipped file has more than its header.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/timewarp-amuru/command-completion/command-completion-context.cs:6

Opportunity. The context's Design region was not updated with the fix. Trigger (produced): 1c4bb6da removed the timeout throw from RememberTimeout and the throwing Canceled entry, but lines 6, 7, 11 and 12 still describe the throws and ZeroExitValidation as facts the machine's behaviors use. Run.SendAsync in the test now reads ZeroExitValidation and raises both exceptions. Impact: a reader of this one file could look for the throws in the machine; no test or product behavior is affected. Fix: say that Run.SendAsync reads ZeroExitValidation and IsTty and raises the exceptions after the transition commits. Recurrence: none worth automating. Wontfix rationale: the described run-level outcomes are still true, and the Design regions of the machine file and the test file already state the new rule, so this does not justify another fix pass. Correct it the next time the file is edited.

## Reviewer summary

Round 3 review of task 208 at c15748d6: the CI fix is correct, M1 stays fixed, and no findings are open. I recorded one new nit, M2, as wontfix, so the disposition is accepted-exceptions.

CI run 52181153879 failed 5 of 865 tests, all in the command completion test machine. Ramani beta.38 rolls a transition back when an entry behavior throws, and that machine threw from its Canceled and TimedOut entries. Commit 1c4bb6da moves those throws into the test's Run.SendAsync helper, after the transition is taken. Every state, exit code, LastOutput and refusal assertion is unchanged, and the reason is stated in the Design regions and work.md. This is a stated adaptation, not a weakened test.

I also checked whether the same Ramani change could break shipped code. JsonRpcSessionMachine is the only Ramani machine in the source packages. It has no entry behaviors, and its effects cannot throw today because the outbound channel is unbounded and never completed. No product change is needed.

I ran no build, tests or audit. The implementer recorded a clean build on fix pass 3 and all 19 tests passing in the affected file. No full suite run is recorded after the fix, so that still depends on CI.

CI has not run on the fix yet. PR 202 at 1c4bb6da shows as conflicting with master and has no checks. The only conflict is this task's work.md. Local HEAD c15748d6 merges cleanly with the origin/master I have locally, so pushing the landed branch should clear the conflict and let CI start. If the host lands kitchen files on master again first, check that the PR is still mergeable. Do not merge until that CI run is green.

I added the round 3 result and disposition to work.md and left it unstaged for the host.
