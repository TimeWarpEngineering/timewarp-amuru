# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 9cd818f702527cb91b870bd7aa81b77caf136257..f545a5baed4b425d1b113e0269026e72458b0d23
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/core/command-result.cs:626

Violation, constructed. In round 1, TtyPassthroughAsync with a zero grace period could report the child's SIGINT exit (130) instead of a timeout, because the child could exit before the forceful timer canceled the wait. Fixed in 62b01a68: TryInterrupt and TryKill note the signal after seeing the child still running and before sending it. A successful wait with zero grace and a noted signal is now a timeout. A child that was already seen as exited keeps its own code, a caller-canceled kill is not noted, and positive grace is unchanged. The new test TtyPassthrough_ZeroGrace_Should_ReportTimeoutEvenWhenSigIntEndsTheChild guards against a repeat.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/developer/reference/command-execution.md:53

Opportunity, documentation drift. The page said zero-exit validation on either stage makes the whole pipeline strict. Fixed in 62b01a68: it now says each stage checks its own exit code against its own setting, a strict stage on either side makes a grace-period kill throw TimeoutException, and Pipe without options keeps the upstream timeout and grace but gives the new stage default exit validation. This matches ThrowIfStrictNonZero, MergeValidation and PipeCore.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/202-decide-timeout-and-strict-exit-results-in-one-place/work.md:37

Opportunity. The round 1 record named only one of the timeout test files. Fixed: '### How to validate' now records passing runs of shell-builder.with-timeout.modes.cs (16), shell-builder.with-timeout.cs (16), shell-builder.with-timeout.descendants.cs (3), command-options.timeout.cs (4) and command-mock.timeout.cs (11), plus the build and the audit. The counts match the test methods in each file.

## Reviewer summary

I reviewed the fix pass (9cd818f7..f545a5ba) against the three round 1 findings. All three are fixed, I found nothing new, and the disposition is clean.

- M1: a zero-grace TTY run now reports a timeout (exit 124) when the signal ends the child before the wait sees the cancellation. Runs with a positive grace period behave as before. A new test repeats the zero-grace case five times.
- M2: the command execution reference now says each pipeline stage checks its own exit code. It also says that a strict stage on either side makes a grace-period kill throw. That matches the code.
- M3: work.md now records passing runs of all five timeout test files. The recorded test counts (16, 16, 3, 4 and 11) match the tests in those files.

The restated goal matches the task, so there is no misread to record. I ran no build, tests, audit or targeted command; this review rests on the code and the recorded results. The full `./bin/dev test` suite is not in the record, so CI is the first full run.

I added the review disposition to Results in work.md and left it unstaged for the host.
