# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 975898a36435f417ad6ad3258a4fac4e57e874a4..5608e515a115adf0237b15fab3eb4a8b4488ff86
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.select-async.cs:76

Opportunity. The stderr capture in CommandResult.SelectAsync had no test that ran a real process. Trigger (produced): a selector starts, writes to stderr and exits non-zero. Impact: losing the capture would have left every test passing and dropped the error text from FzfSelection.Error. Fixed in ea7d91e: NonZeroExitWithoutValidation_Should_ReturnStdout now runs sh -c "echo selected; echo broken >&2; exit 2" and asserts the returned text, LastOutput.Stderr 'broken' and LastOutput.ExitCode 2. Recurrence: that test.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: analysis/architecture/strongly-typed-commands.md:42

Opportunity (documentation drift). The multi-select example called the deleted .WithMulti(). Trigger (produced): the document in this repo. Impact: a reader who copied it got a compile error. Fixed in ea7d91e: the example now calls .WithArgument("--multi"). Recurrence: recommendation T31 of task 173 plans to compile the examples in the documents.

## Reviewer summary

Round 2 review of task 186 at 5608e51, covering the changes since round 1 (975898a). Both round 1 findings are fixed, I found no new ones, and the disposition is clean.

The fix pass changed two files outside the kanban folder:
- **M1 (fixed):** `NonZeroExitWithoutValidation_Should_ReturnStdout` now runs a real shell that prints "selected", writes "broken" to stderr and exits with code 2. It asserts the returned text, `LastOutput.Stderr` and `LastOutput.ExitCode`, so losing the stderr capture would now fail a test.
- **M2 (fixed):** the multi-select example in `analysis/architecture/strongly-typed-commands.md` now uses `.WithArgument("--multi")`. A search of the tracked files outside `kanban/` finds calls to `WithMulti`, `FromFiles` and `FromCommand` only in the public API record files, where they belong.

I ran no build, tests or audit. `work.md` records a clean build, 5/5 and 4/4 passes on the two selection test files, and a passing audit after the fixes. The restatement in `work.md` still matches the task, so there is no misread to record.

I added a review disposition section to `## Results` in `work.md` and left it unstaged for the host.

Follow-up: the three ganda call sites listed in `work.md` need to change when ganda takes the new package.
