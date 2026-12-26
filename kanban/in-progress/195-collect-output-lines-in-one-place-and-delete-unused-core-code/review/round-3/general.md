# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: ec00f481ac982aacc5663c6b34b341165331ce44..b0f32509c31edbe8b3acef7fa2870f3b933b333e
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/core/command-result.cs:10

Violation. The Design line said every CliWrap mode connects stdout and stderr, which was false for upstream Pipe stages. Fixed in ad543cb: the note now limits the claim to a standalone command or the final pipeline stage, and says upstream stages leave stderr unconnected, so a child that writes to it can fail. The round 3 delta does not touch this file. Connecting upstream stderr stays out of scope and is recorded under Spec corrections in work.md.

### M2 — Severity: nit — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs:9

Opportunity. Two Design comments described the old RunAndCaptureAsync behaviour. Fixed in ad543cb: the test file and output-line.cs now describe timestamped lines collected as they arrive and written to the terminal. The round 3 delta does not touch either file.

### M3 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/195-collect-output-lines-in-one-place-and-delete-unused-core-code/work.md:46

Opportunity. The recorded validation did not cover the changed run, select, passthrough, TTY and timeout paths. Fixed in ad543cb: How to validate records passes for the six requested test files. Those entries are still present, and the CI fix pass added shell-builder-analyzer.cs at 24/24.

## Reviewer notes

Reviewed the changes since round 2 (3b789ad..b0f3250): one comment-only edit in shell-builder-analyzer.cs, plus kitchen records. Read the failed CI run and confirmed its only compile error was TWA0038 on that file at 503 lines. Confirmed the edit is identical to the one in PR #172. A read-only trial merge with the local origin/master ref has no conflicts and gives a 495-line file identical to master's. Checked that the shortened comments still name real tests and types, and that no test, assertion or suppression changed, so the check is satisfied rather than weakened. Searched the merged tree for the members this task deletes and found them only in the public API tracking files, where they are marked removed. The recorded 24/24 result matches the file's test count. No new findings. Conclusion: M1, M2 and M3 remain fixed and the review is clean; the next CI run still has to confirm the full suite on the merged tree.
