# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: c63f4252dd6eb351c914d7b1ae8d0da0c825aaf2..c15748d65b2647fc43366e07614b17e2ccaaeb41
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt:2

Violation. The version-bump pull request left the public API baseline unpromoted in both packable projects, although AGENTS.md and documentation/developer/guides/releasing.md require the promotion in that pull request. Trigger (produced): <Version> moved to 3.0.0-beta.20 while both PublicAPI.Unshipped.txt files still held changes already released in beta.19. Impact: beta.20 would ship with a wrong baseline. Fix: move the added lines into PublicAPI.Shipped.txt, delete the entries matching each *REMOVED* line, and reset Unshipped to the header. Fixed in e1138922 and verified in round 2. The round 3 delta does not touch the public API files. Recurrence: a proposed ganda repo audit or dev release check that fails when <Version> changes while a packable project's Unshipped file has more than its header.

### M2 — Severity: nit — Status: wontfix

- Location: tests/timewarp-amuru/command-completion/command-completion-context.cs:6

Opportunity. The context's Design region was not updated with the fix. Trigger (produced): 1c4bb6da removed the timeout throw from RememberTimeout and the throwing Canceled entry, but lines 6, 7, 11 and 12 still describe the throws and ZeroExitValidation as facts the machine's behaviors use. Run.SendAsync in the test now reads ZeroExitValidation and raises both exceptions. Impact: a reader of this one file could look for the throws in the machine; no test or product behavior is affected. Fix: say that Run.SendAsync reads ZeroExitValidation and IsTty and raises the exceptions after the transition commits. Recurrence: none worth automating. Wontfix rationale: the described run-level outcomes are still true, and the Design regions of the machine file and the test file already state the new rule, so this does not justify another fix pass. Correct it the next time the file is edited.

## Reviewer notes

Reviewed the delta 03db1f56..c15748d6. Its only non-kanban changes are three command completion test files. The five failures in CI run 52181153879 match the Ramani beta.38 change: the generated step now restores the prior state when a behavior throws, as shown in the generator's rollback emitter and Ramani's refusals documentation. The fix raises OperationCanceledException and the strict TimeoutException in Run.SendAsync only after a Taken step. Refused signals in terminal states therefore still return their reasons, and a TTY timeout still does not throw. All assertions are kept and the reason for the change is stated, so no check was weakened. No direct machine SendAsync call remains in the test outside the helper. Checked the shipped JsonRpcSessionMachine for the same exposure: it has no entry behaviors, its effects use TrySetResult, dictionary operations behind guards, and TryWrite on an unbounded channel that is never completed, so none can throw today. MachineStepOutcome values are unchanged between beta.36 and beta.38. The restatement still matches the task, so there is no misread. The recorded validation covers the fix with a clean build and 19 of 19 passing in the affected file; the full suite rests on CI, which has not run on the fix because the pushed PR head conflicts with master in this task's work.md. Local HEAD merges cleanly with the local origin/master ref. M1 stays fixed. One nit, M2, is recorded as wontfix for Design text left stale in the context file.
