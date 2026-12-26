# Review round 4 — merged

Written by the host from review/round-4/verdict.json.

- Scope reviewed: be3c54a78ddc3e03bab543308388559848b55622..fafc585dade58e90150b2ad2aeb5b2c2e8286338
- Round: 4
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

Violation. The Design line said every CliWrap mode connects stdout and stderr, which was false for upstream Pipe stages. Fixed in ad543cb: the note now limits the claim to a standalone command or the final pipeline stage, and says upstream stages leave stderr unconnected, so a child that writes to it can fail. The corrected text survived the merge of master in c59da1b2. Connecting upstream stderr stays out of scope and is recorded under Spec corrections in work.md.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs:9

Opportunity. Two Design comments described the old RunAndCaptureAsync behaviour. Fixed in ad543cb: the test file and output-line.cs now describe timestamped lines collected as they arrive. The merge of master did not change either file.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/195-collect-output-lines-in-one-place-and-delete-unused-core-code/work.md:73

Opportunity. The recorded validation did not cover the changed run, select, passthrough, TTY and timeout paths. Fixed in ad543cb: passes for the six requested test files are recorded and now sit under Earlier verification. A new Merge verification section records the build, 12 test files and the audit on the merged code, including the select, run-and-capture and timeout files.

## Reviewer summary

Round 4 review of task 195 at fafc585: the merge of master keeps both sides' changes, I found nothing new, and the review is clean. CI on PR #179 was still running when I last checked, so the PR is not confirmed ready yet.

The only product change since round 3 is merge commit c59da1b2. Two files had conflicts:
- command-result.cs: SelectAsync now keeps the selector's stderr in LastOutput, as task 186 needs, and builds its result through the one line-based FinishCli, as this task needs. It splits the text exactly as the deleted string overload did, so LastOutput and the returned selection are unchanged from master. Fzf's SelectAsync, which reads LastOutput, still gets the stdout items and the error text it expects.
- shell-builder-analyzer.cs: the conflict was one comment line, resolved to master's wording. The file is 491 lines, under the 500-line limit.

Other checks:
- The Tools package, the analyzer project and the JSON-RPC code are identical to master at be3c54a7, so tasks 177, 186 and 196 are intact.
- The core public API file adds only the five removals from this task. The Tools API file matches master.
- No source, test, sample or doc file still uses the removed members.
- M1, M2 and M3 stay fixed.
- The goal restatement matches the task and the resume note, so there is no misread to record.

I ran no build, tests, audit or hooks. The work record shows a clean build, 12 passing test files on the merged code and a clean audit. I compared the recorded counts for three of the files with conflict or JSON-RPC changes (5, 4 and 22) with their test methods, and they match.

I updated the review disposition in work.md and left it unstaged for the host.

Risks and follow-ups:
- CI run 51908833352 is testing c59da1b2, the merge commit. Wait for it to pass before merging: https://github.com/TimeWarpEngineering/timewarp-amuru/pull/179
- Master has four newer commits, all kanban files. A trial merge with the local origin/master ref had no conflicts.
- Connecting stderr on upstream pipeline stages is a separate behaviour change. I found no card for it on this board.
