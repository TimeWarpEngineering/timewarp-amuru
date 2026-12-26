# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 975898a36435f417ad6ad3258a4fac4e57e874a4..5608e515a115adf0237b15fab3eb4a8b4488ff86
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.select-async.cs:76

Opportunity. The stderr capture in CommandResult.SelectAsync had no test that ran a real process. Trigger (produced): a selector starts, writes to stderr and exits non-zero. Impact: losing the capture would have left every test passing and dropped the error text from FzfSelection.Error. Fixed in ea7d91e: NonZeroExitWithoutValidation_Should_ReturnStdout now runs sh -c "echo selected; echo broken >&2; exit 2" and asserts the returned text, LastOutput.Stderr 'broken' and LastOutput.ExitCode 2. Recurrence: that test.

### M2 — Severity: nit — Status: fixed

- Location: analysis/architecture/strongly-typed-commands.md:42

Opportunity (documentation drift). The multi-select example called the deleted .WithMulti(). Trigger (produced): the document in this repo. Impact: a reader who copied it got a compile error. Fixed in ea7d91e: the example now calls .WithArgument("--multi"). Recurrence: recommendation T31 of task 173 plans to compile the examples in the documents.

## Reviewer notes

Reviewed the delta 975898a..5608e51: one test, one document example, and the kitchen files. The new test goes through the real process path in CommandResult.SelectAsync rather than the mock path, and its assertions would fail if stderr or the exit code stopped reaching LastOutput. The assertion on the returned text is kept, so nothing was weakened. The document example uses a method that exists on the reduced builder, and no other tracked file outside kanban calls WithMulti, FromFiles or FromCommand apart from the public API record files. The recorded gates in work.md cover both changes. Conclusion: M1 and M2 are fixed, with no new findings.
