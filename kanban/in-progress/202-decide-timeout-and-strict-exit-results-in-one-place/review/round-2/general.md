# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 9cd818f702527cb91b870bd7aa81b77caf136257..f545a5baed4b425d1b113e0269026e72458b0d23
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru/core/command-result.cs:626

Violation, constructed. In round 1, TtyPassthroughAsync with a zero grace period could report the child's SIGINT exit (130) instead of a timeout, because the child could exit before the forceful timer canceled the wait. Fixed in 62b01a68: TryInterrupt and TryKill note the signal after seeing the child still running and before sending it. A successful wait with zero grace and a noted signal is now a timeout. A child that was already seen as exited keeps its own code, a caller-canceled kill is not noted, and positive grace is unchanged. The new test TtyPassthrough_ZeroGrace_Should_ReportTimeoutEvenWhenSigIntEndsTheChild guards against a repeat.

### M2 — Severity: suggestion — Status: fixed

- Location: documentation/developer/reference/command-execution.md:53

Opportunity, documentation drift. The page said zero-exit validation on either stage makes the whole pipeline strict. Fixed in 62b01a68: it now says each stage checks its own exit code against its own setting, a strict stage on either side makes a grace-period kill throw TimeoutException, and Pipe without options keeps the upstream timeout and grace but gives the new stage default exit validation. This matches ThrowIfStrictNonZero, MergeValidation and PipeCore.

### M3 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/202-decide-timeout-and-strict-exit-results-in-one-place/work.md:37

Opportunity. The round 1 record named only one of the timeout test files. Fixed: '### How to validate' now records passing runs of shell-builder.with-timeout.modes.cs (16), shell-builder.with-timeout.cs (16), shell-builder.with-timeout.descendants.cs (3), command-options.timeout.cs (4) and command-mock.timeout.cs (11), plus the build and the audit. The counts match the test methods in each file.

## Reviewer notes

I read the fix commit 62b01a68, TtyPassthroughAsync, the whole TimeoutSession file, PipeCore, the validation merge, the timeout section of the command execution reference, and the updated work.md.

M1: both signal callbacks set the flag before the signal goes out, so an exit caused by the signal always follows the flag. The flag only matters when grace is zero and the wait succeeded, so positive grace still depends on the canceled wait. On Windows, where no SIGINT is sent, the kill callback sets the flag. The TTY runner now follows the same zero-grace rule as the CliWrap runner. The other TryKill caller, WaitForExitAfterKillAsync, is unaffected because the new parameter is optional.

M2: the rewritten sentence agrees with the code for own-stage exit checks, for a strict stage on either side, and for Pipe without options. A search outside the kanban folder found no other text making the old claim.

M3: the record covers the capture, strict, descendant, options and mock timeout paths, and the counts match the files.

The fix pass did not weaken or suppress any check. The goal restatement still matches the task. Conclusion: all earlier findings are fixed and there are no new ones.
