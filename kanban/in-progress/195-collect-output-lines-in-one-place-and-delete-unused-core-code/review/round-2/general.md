# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: e054fdfa90820a442c315e470e3ccceb99936896..3b789ad44acd9e26fad245d666ee036d39790bab
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/core/command-result.cs:10

Violation. The Design line said every CliWrap mode connects stdout and stderr, which was false for upstream Pipe stages. Fixed in ad543cb: the note now limits the claim to a standalone command or the final pipeline stage, and says upstream Pipe stages leave stderr unconnected, so a child that writes to it can fail. This matches the pipe wiring in the execution modes and the round 1 check. Connecting upstream stderr, with a strict-validation regression test, stays out of scope and is recorded under Spec corrections in work.md.

### M2 — Severity: nit — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs:9

Opportunity. Two Design comments described the old RunAndCaptureAsync behaviour. Fixed in ad543cb: the test file now says the method collects timestamped lines as they arrive and writes them to the terminal, and output-line.cs:10 now lists RunAndCaptureAsync as a user of timestamped lines.

### M3 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/195-collect-output-lines-in-one-place-and-delete-unused-core-code/work.md:46

Opportunity. The recorded validation did not cover the changed run, select, passthrough, TTY and timeout paths. Fixed in ad543cb: How to validate now records passes for run-and-capture-async (3/3), run-async (1/1), select-async (5/5), passthrough-async (5/5), tty-passthrough-async (11/11) and with-timeout.modes (14/14). The counts match the test methods in each file, and with-timeout.modes also calls StreamToFileAsync.

## Reviewer notes

Reviewed the changes since round 1 (189d81d..3b789ad): comment-only edits in command-result.cs, output-line.cs and the RunAndCaptureAsync test file, plus the work.md record. Compared the new pipe note with the stdout and stderr wiring of the execution modes, and it is accurate. Searched source, tests, documentation, skills and the readme for the old wording and found none left. Compared the six newly recorded test results with the number of test methods in each file, and they match. The goal restatement matches the task, and the correction to the task's pipe wording is recorded. No behaviour changed in this delta and there are no new findings. Conclusion: M1, M2 and M3 are fixed, and the review is clean.
