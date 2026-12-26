# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: a9cb499149696cd1d196dae56c2ca3fa67e954ab..9cd818f702527cb91b870bd7aa81b77caf136257
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru/core/command-result.cs:635

Violation, constructed. TtyPassthroughAsync with a zero grace period can report the child's SIGINT exit instead of a timeout. Trigger (constructed): WithTimeout plus WithTimeoutGracePeriod(TimeSpan.Zero) on a TTY run whose child dies from SIGINT. The graceful callback sends SIGINT, and the child can exit before the separate forceful timer cancels the wait. The wait then succeeds, timedOut stays false, and the result is exit 130 with TimedOut false. Before this change, GraceElapsed was read after the wait and its zero-grace clause covered this case. Impact: it breaks the zero-grace rule in the GraceElapsed and NoteChildExit Design bullets of command-result.timeout.cs and in command-execution.md:47 (exit 124 even if the signal also ends the child). The CliWrap runner still follows that rule, so the two runners now disagree. Evidence: one targeted command, a 60-run probe of `sleep 20` with a timeout near 100 ms and zero grace, run on exported copies because reading the code suggested this race. Before the change: 60 of 60 timed out. After: 59 of 60, with one exit 130. Fix: when grace is zero and the graceful signal was sent while the child was still running, set timedOut on the successful-wait path too. Do not re-read the clock for a positive grace period. For zero grace, an exit just before the signal should still keep the child's code. Recurrence: a repeated zero-grace TTY test. Rationale for wontfix: constructed trigger. A search of the org's master checkouts found no use of a timeout grace period outside timewarp-amuru, and none of its tests combine TTY with zero grace. Recorded once; does not block.

### M2 — Severity: suggestion — Status: open

- Location: documentation/developer/reference/command-execution.md:53

Opportunity, documentation drift caused by this change. The page says 'Zero-exit validation on either stage makes the pipeline strict' and that Pipe without an options argument keeps the upstream validation. ThrowIfStrictNonZero now reads the final command's own validation, so a strict upstream with a default final stage returns exit 7 during grace and does not throw. The new test Pipe_StrictUpstream_Should_KeepTheLastStageExitDuringGrace asserts exactly that. The merged validation now decides only whether a forced-kill timeout throws. Trigger (produced): any reader of the page who sets strict validation upstream and expects a non-zero final exit to throw. Impact: a failed final stage goes unnoticed. Fix: edit the document, not the code. Say that each stage's exit code is checked against that stage's own validation, that strict validation on either stage makes a grace-period kill throw TimeoutException, and that Pipe without options keeps the upstream timeout and grace but gives the new stage default exit validation. Recurrence: the existing strict-upstream test pins the behavior.

### M3 — Severity: suggestion — Status: open

- Location: kanban/in-progress/202-decide-timeout-and-strict-exit-results-in-one-place/work.md

Opportunity. The recorded validation does not cover the whole change. The change rewires TimeoutSession, the CommandResult constructors, CommandOptions and the pipeline timeout merge, which every captured, streamed and mocked timeout uses. '### How to validate' records only shell-builder.with-timeout.modes.cs (15 tests). It names no run of ./bin/dev test or of the sibling files that hold the capture, strict, descendant drain, options and mock timeout cases. The walk log shows an audit in the verify step and no test run. Trigger (produced): this commit's own record. Impact: a regression in the drain deadline or the mock timeout would first show up in CI. Fix: run shell-builder.with-timeout.cs, shell-builder.with-timeout.descendants.cs, command-options.timeout.cs and command-mock.timeout.cs, all under tests/timewarp-amuru/single-file-tests/core/, or run ./bin/dev test, and record the results under '### How to validate'. Recurrence: none needed beyond the record; CI runs the repository workflow.

## Reviewer notes

I read the full diff, both runners (ExecuteCliAsync and TtyPassthroughAsync), TimeoutSession, PipeCore, the constructors, the options type, the timeout modes tests, the command execution reference, and the RR-core-05, 06, 11 and 14 records in task 173.

Goal: the restatement repeats the task faithfully. The benchmark came before the choice, and both means, the paired error and the median are recorded in work.md, with the two means in the Design region. The measured cost supports leaving the machine in the tests, and the no-cost checklist item is correctly left unticked.

RR-core-05: ThrowIfStrictNonZero reads command.Validation, which for a pipeline is the final stage's validation, the same value CliWrap uses. A new test covers a strict upstream with a default final stage. The reference page was not updated (M2).

RR-core-06: the TTY timeout is now decided in the catch, as the card asked. That fixes the late clock read for a positive grace period. It also drops the zero-grace clause, which I confirmed with a probe (M1). It is constructed under the review rules, so it is a wontfix nit.

RR-core-14: CommandTimeout carries the limit and grace together. Merge keeps the earlier behavior: the shorter limit wins, a tie takes the shorter grace, and a stage without a timeout contributes nothing. The two old helper functions are gone, and grace without a limit no longer reaches execution. The new type and property are internal, so the public API files need no change.

No check was silenced or weakened. The recorded test evidence is thinner than the reach of the change (M3).

Conclusion: the code follows the card, and M2 and M3 need a short fix pass.
