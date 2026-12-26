# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: e054fdfa90820a442c315e470e3ccceb99936896..3b789ad44acd9e26fad245d666ee036d39790bab
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/core/command-result.cs:10

Violation. The Design line said every CliWrap mode connects stdout and stderr, which was false for upstream Pipe stages. Fixed in ad543cb: the note now limits the claim to a standalone command or the final pipeline stage, and says upstream Pipe stages leave stderr unconnected, so a child that writes to it can fail. This matches the pipe wiring in the execution modes and the round 1 check. Connecting upstream stderr, with a strict-validation regression test, stays out of scope and is recorded under Spec corrections in work.md.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs:9

Opportunity. Two Design comments described the old RunAndCaptureAsync behaviour. Fixed in ad543cb: the test file now says the method collects timestamped lines as they arrive and writes them to the terminal, and output-line.cs:10 now lists RunAndCaptureAsync as a user of timestamped lines.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/195-collect-output-lines-in-one-place-and-delete-unused-core-code/work.md:46

Opportunity. The recorded validation did not cover the changed run, select, passthrough, TTY and timeout paths. Fixed in ad543cb: How to validate now records passes for run-and-capture-async (3/3), run-async (1/1), select-async (5/5), passthrough-async (5/5), tty-passthrough-async (11/11) and with-timeout.modes (14/14). The counts match the test methods in each file, and with-timeout.modes also calls StreamToFileAsync.

## Reviewer summary

Round 2 review of task 195 at 3b789ad: the fix pass resolved all three round 1 findings, I found nothing new, and the review is clean.

The product changes since round 1 are comment-only edits in three files; the rest is the task's work record.

- M1 (bug), fixed: the Design note in command-result.cs now says stdout and stderr are connected for a standalone command or the final pipeline stage. It also warns that upstream stages leave stderr unconnected, so a child that writes to it can fail. The execution modes in the code match this.
- M2 (nit), fixed: both outdated Design comments now describe how RunAndCaptureAsync works today.
- M3 (suggestion), fixed: the work record now has passing results for the six test files I asked for. The recorded test counts match the number of tests in each file.

The implementer's goal restatement matches the task, so there is no misread to record. The task's original wording for the pipe note was too broad, and work.md records that under Spec corrections.

I ran no build, tests, audit or hooks; this review relies on the implementer's recorded results. I added the review disposition to Results in work.md and left it unstaged for the host.

Follow-up: connecting stderr on upstream pipeline stages is a separate behaviour fix. I saw no card for it on this repository's board, so one should be filed if you want it done. The branch is 46 commits behind master, and I did not repeat round 1's trial merge.
