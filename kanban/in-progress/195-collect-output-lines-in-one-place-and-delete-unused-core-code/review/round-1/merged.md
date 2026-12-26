# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: ec00f481ac982aacc5663c6b34b341165331ce44..e054fdfa90820a442c315e470e3ccceb99936896
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-amuru/core/command-result.cs:10

Violation. The new Design line says every CliWrap mode connects stdout and stderr, but the code does not do that for pipelines. PipeCore (`InternalCommand | nextCommandResult.InternalCommand`) and the StartCommand recomposition in command-result.trace-context.cs never set a stderr target on an upstream stage; only the last stage gets one. Trigger: any upstream stage that writes to stderr. Targeted check (throwaway runfile, run because no WithStandardErrorPipe call reaches an upstream stage): `sh -c "sleep 0.02; /bin/echo warn 1>&2 && echo WROTE || echo WRITEFAIL"` piped to `cat` reported WRITEFAIL in 60 of 60 runs. With WithZeroExitCodeValidation, an upstream stage whose last command is that stderr write threw CommandExecutionException in 60 of 60 runs. Impact: the line is meant to warn maintainers about this exact failure, and it tells them pipelines are safe when they are not. The runtime gap predates this change; the false statement is new. Fix: limit the line to what is true, for example: every execution mode connects stdout and stderr of the command it runs (the last stage of a pipeline), because an unconnected output pipe can make a writing child fail; upstream Pipe stages leave stderr unconnected, so a stage that writes to stderr can fail. Connecting upstream stderr is a behaviour change outside this task and belongs on its own card. Recurrence: that card should add a pipe test whose upstream stage writes to stderr under strict validation.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs:9

Opportunity. Two Design comments still describe the behaviour this change removed. This test file says RunAndCaptureAsync "reconstructs CommandOutput from strings"; it now collects timestamped lines as they arrive. source/timewarp-amuru/core/output-line.cs:10 lists only StreamCombinedAsync and CaptureAsync as users of the timestamped lines; RunAndCaptureAsync is now one too. Trigger (produced): anyone reading either Design region. Impact: a Design region is intent evidence, so a stale one points the next editor back at the old behaviour. Fix: update both lines. Recurrence: none cheap; this is prose.

### M3 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/195-collect-output-lines-in-one-place-and-delete-unused-core-code/work.md:29

Opportunity. The recorded validation covers only the five test runfiles this change edited. The change also edits SelectAsync, PassthroughAsync, RunAsync and StreamToFileAsync (moved to the line-based FinishCli) and TtyPassthroughAsync (TimeoutSession.TimedOut replaced by GraceElapsed), and it rewrites RunAndCaptureAsync, whose own test file is not in the record. Trigger (produced): a reader using How to validate to confirm those paths. Impact: the record gives no evidence for them. By reading, the edits look equivalent to the old code. Fix: run these runfiles in tests/timewarp-amuru/single-file-tests/core and add the results to How to validate: shell-builder.run-and-capture-async.cs, shell-builder.run-async.cs, shell-builder.select-async.cs, shell-builder.passthrough-async.cs, shell-builder.tty-passthrough-async.cs, shell-builder.with-timeout.modes.cs; or record a full ./bin/dev test pass. Recurrence: record runs for the test files of every changed method, not only the edited test files.

## Reviewer summary

Round 1 review of task 195 at e054fdf: all five checklist items are implemented, but three findings are open, so the task needs a fix pass.

What holds up:
- CaptureAsync and RunAndCaptureAsync share one collector. It keeps callback order, timestamps and trailing blank lines.
- The unused members and dead branches named in RR-core-15 are gone. No C# file in the org master checkouts I searched calls the removed ToDetailedString, ToSummary, HasCustomPath or AllCommandPaths.
- onExit runs even when the directory restore fails.
- Relative path overrides are stored as absolute paths.
- The implementer's goal restatement matches the task, so there is no misread to record.

Open findings:
- M1 (bug): the new Design line says every CliWrap mode connects stdout and stderr. That is false for upstream Pipe stages. The stderr gap itself is older than this change; the false statement is new.
- M2 (nit): two Design comments still describe the old RunAndCaptureAsync behaviour.
- M3 (suggestion): the recorded results do not cover the changed select, passthrough, TTY and timeout paths.

Checks I ran: two small throwaway runfiles in /tmp, now deleted, to test the M1 suspicion only. They built the Amuru project as a dependency. An upstream stage's stderr write failed in 60 of 60 runs, and a strict pipeline threw CommandExecutionException in 60 of 60 runs. I did not run the full build, the test suite, the audit or the hooks.

Follow-up: connecting upstream stderr in Pipe is a behaviour fix outside this task and deserves its own card. I found no Pipe caller in the other org master checkouts, so it is not urgent. The branch is 28 commits behind master; a trial merge showed no conflicts.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
