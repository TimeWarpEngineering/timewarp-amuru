# Review round 3 — merged

Written by the host from review/round-3/verdict.json.

- Scope reviewed: ec00f481ac982aacc5663c6b34b341165331ce44..b0f32509c31edbe8b3acef7fa2870f3b933b333e
- Round: 3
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

Violation. The Design line said every CliWrap mode connects stdout and stderr, which was false for upstream Pipe stages. Fixed in ad543cb: the note now limits the claim to a standalone command or the final pipeline stage, and says upstream stages leave stderr unconnected, so a child that writes to it can fail. The round 3 delta does not touch this file. Connecting upstream stderr stays out of scope and is recorded under Spec corrections in work.md.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs:9

Opportunity. Two Design comments described the old RunAndCaptureAsync behaviour. Fixed in ad543cb: the test file and output-line.cs now describe timestamped lines collected as they arrive and written to the terminal. The round 3 delta does not touch either file.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/195-collect-output-lines-in-one-place-and-delete-unused-core-code/work.md:46

Opportunity. The recorded validation did not cover the changed run, select, passthrough, TTY and timeout paths. Fixed in ad543cb: How to validate records passes for the six requested test files. Those entries are still present, and the CI fix pass added shell-builder-analyzer.cs at 24/24.

## Reviewer summary

Round 3 review of task 195 at b0f3250: the CI fix is correct, I found nothing new, and the review is clean. CI has not yet run on the fix.

The only product-tree change since round 2 is commit 72db6e7, which shortens the Design comments in tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs. No code or test changed.

- Cause of the red CI: run 51906537460 failed on one compile error, TWA0038, because that test file had 503 lines after CI merged the branch with master. The limit is 500.
- The fix: the edit is line for line the one PR #172 put on master at 06:04:54Z, after that run started. The branch file is now 482 lines.
- Trial merge with the local origin/master ref: no conflicts, and the file comes out at 495 lines, identical to master's copy. Nothing in the merged source, tests or docs still uses the members this task deletes.

M1, M2 and M3 stay fixed; this delta does not touch them. The goal restatement matches the task, so there is no misread to record.

I ran no build, tests, audit or hooks. The work record shows the changed test file passing 24/24, which matches its test count, and a clean audit. I updated the review disposition in work.md and left it unstaged for the host.

Risks and follow-ups:
- The failed run stopped at that compile error, so CI has not shown the rest of the test suite passing on the merged tree. PR #179 (https://github.com/TimeWarpEngineering/timewarp-amuru/pull/179) had no checks reported when I looked, so the next run has to confirm it.
- The merged test file is only 5 lines under the limit, so the next few added lines will fail CI again.
- Connecting stderr on upstream pipeline stages is a separate behaviour change, and work.md says it still has no card.
