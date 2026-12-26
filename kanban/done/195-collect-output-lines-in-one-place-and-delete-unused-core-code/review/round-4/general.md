# Review round 4 — general

Written by the host from review/round-4/verdict.json.

- Scope reviewed: be3c54a78ddc3e03bab543308388559848b55622..fafc585dade58e90150b2ad2aeb5b2c2e8286338
- Round: 4
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/core/command-result.cs:10

Violation. The Design line said every CliWrap mode connects stdout and stderr, which was false for upstream Pipe stages. Fixed in ad543cb: the note now limits the claim to a standalone command or the final pipeline stage, and says upstream stages leave stderr unconnected, so a child that writes to it can fail. The corrected text survived the merge of master in c59da1b2. Connecting upstream stderr stays out of scope and is recorded under Spec corrections in work.md.

### M2 — Severity: nit — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs:9

Opportunity. Two Design comments described the old RunAndCaptureAsync behaviour. Fixed in ad543cb: the test file and output-line.cs now describe timestamped lines collected as they arrive. The merge of master did not change either file.

### M3 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/195-collect-output-lines-in-one-place-and-delete-unused-core-code/work.md:73

Opportunity. The recorded validation did not cover the changed run, select, passthrough, TTY and timeout paths. Fixed in ad543cb: passes for the six requested test files are recorded and now sit under Earlier verification. A new Merge verification section records the build, 12 test files and the audit on the merged code, including the select, run-and-capture and timeout files.

## Reviewer notes

Reviewed the changes since round 3: merge commit c59da1b2, which brings in master at be3c54a7, plus kitchen records. Compared the recorded merge with a fresh automatic merge, so only the hand-made resolutions were in question: SelectAsync's FinishCli call in command-result.cs and one comment line in shell-builder-analyzer.cs. The SelectAsync resolution passes stdout lines and then stderr lines through SplitLines, the same steps as the string constructor behind the deleted overload, so its LastOutput and return value match master's. Checked its consumer, FzfBuilder.SelectAsync, which reads stdout items, the exit code and stderr from LastOutput. Confirmed that the Tools package, analyzer project and JSON-RPC sources match master exactly, that the core Unshipped API file holds only this task's five removals, and that no source, test, sample or doc file uses the removed members. The merge weakened no test; master's stronger stderr and exit code assertions in shell-builder.select-async.cs are kept. The recorded results cover the merged files. No new findings. Conclusion: M1, M2 and M3 remain fixed and the review is clean, with CI on the merge commit still running.
