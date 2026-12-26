# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: ec00f481ac982aacc5663c6b34b341165331ce44..e054fdfa90820a442c315e470e3ccceb99936896
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: source/timewarp-amuru/core/command-result.cs:10

Violation. The new Design line says every CliWrap mode connects stdout and stderr, but the code does not do that for pipelines. PipeCore (`InternalCommand | nextCommandResult.InternalCommand`) and the StartCommand recomposition in command-result.trace-context.cs never set a stderr target on an upstream stage; only the last stage gets one. Trigger: any upstream stage that writes to stderr. Targeted check (throwaway runfile, run because no WithStandardErrorPipe call reaches an upstream stage): `sh -c "sleep 0.02; /bin/echo warn 1>&2 && echo WROTE || echo WRITEFAIL"` piped to `cat` reported WRITEFAIL in 60 of 60 runs. With WithZeroExitCodeValidation, an upstream stage whose last command is that stderr write threw CommandExecutionException in 60 of 60 runs. Impact: the line is meant to warn maintainers about this exact failure, and it tells them pipelines are safe when they are not. The runtime gap predates this change; the false statement is new. Fix: limit the line to what is true, for example: every execution mode connects stdout and stderr of the command it runs (the last stage of a pipeline), because an unconnected output pipe can make a writing child fail; upstream Pipe stages leave stderr unconnected, so a stage that writes to stderr can fail. Connecting upstream stderr is a behaviour change outside this task and belongs on its own card. Recurrence: that card should add a pipe test whose upstream stage writes to stderr under strict validation.

### M2 — Severity: nit — Status: open

- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs:9

Opportunity. Two Design comments still describe the behaviour this change removed. This test file says RunAndCaptureAsync "reconstructs CommandOutput from strings"; it now collects timestamped lines as they arrive. source/timewarp-amuru/core/output-line.cs:10 lists only StreamCombinedAsync and CaptureAsync as users of the timestamped lines; RunAndCaptureAsync is now one too. Trigger (produced): anyone reading either Design region. Impact: a Design region is intent evidence, so a stale one points the next editor back at the old behaviour. Fix: update both lines. Recurrence: none cheap; this is prose.

### M3 — Severity: suggestion — Status: open

- Location: kanban/in-progress/195-collect-output-lines-in-one-place-and-delete-unused-core-code/work.md:29

Opportunity. The recorded validation covers only the five test runfiles this change edited. The change also edits SelectAsync, PassthroughAsync, RunAsync and StreamToFileAsync (moved to the line-based FinishCli) and TtyPassthroughAsync (TimeoutSession.TimedOut replaced by GraceElapsed), and it rewrites RunAndCaptureAsync, whose own test file is not in the record. Trigger (produced): a reader using How to validate to confirm those paths. Impact: the record gives no evidence for them. By reading, the edits look equivalent to the old code. Fix: run these runfiles in tests/timewarp-amuru/single-file-tests/core and add the results to How to validate: shell-builder.run-and-capture-async.cs, shell-builder.run-async.cs, shell-builder.select-async.cs, shell-builder.passthrough-async.cs, shell-builder.tty-passthrough-async.cs, shell-builder.with-timeout.modes.cs; or record a full ./bin/dev test pass. Recurrence: record runs for the test files of every changed method, not only the edited test files.

## Reviewer notes

Reviewed the branch diff against master, the task, the work.md record, and the original findings RR-core-08, 10, 13, 15 and RR-docs-09 in task 173.

Capture: both methods go through CaptureCoreAsync with one locked collector. Mock, null-command, tee, timeout and strict-validation paths keep their earlier behaviour. The new test runs one script through both methods and compares the lines, including the final blank line, as RR-core-13 asked. The old interleaving test asserted all stdout before all stderr; replacing that assertion is a stated contract change, not a weakened check. The ganda callers I read use the Stdout and Stderr strings; I saw nothing there that relies on the old line order.

Deletions: every item RR-core-15 lists is gone, and PublicAPI.Unshipped.txt records the five removed public members. The removed directory check in SetCommandPath was unreachable after File.Exists. The Design prose removed from command-result.cs was repetition; the passthrough, TTY and LastOutput rules are still stated once. cliwrap-exit-code-tests is deleted and nothing outside the kanban folder refers to it.

ScriptContext and CliConfiguration: the restore and onExit have separate try blocks, and paths are resolved at registration. Each has a test for its trigger.

Conclusion: the behaviour changes read as correct. The required Design line overstates what pipelines do (M1), two Design comments are stale (M2), and the validation record misses several edited execution paths (M3). The goal restatement matches the task, so no misread was recorded. The round lists no evidence files.
