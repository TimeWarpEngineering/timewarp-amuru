# Review round 3 — merged

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 9dfdeca16940cced86dea6afab7429449888076b..67547bc27d5449aa5a7479b24471424238348fe1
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
| nit | 0 | 1 | 1 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/native/text/tail-slice.cs:310

Violation. A last-N-lines read from a terminal needed end of input twice, because the block loop read again after a short block. Trigger (produced): `tail -n 5` with terminal stdin, then Ctrl-D. Impact: the command appeared to hang. Fixed in 02ff821a and still in place after the second master merge: the loop leaves when `read < BlockSize`, after the block is queued and trimmed and before the spill check. Recurrence: LastLinesOnAPipe_Should_StopAtTheFirstEndOfInput in commands.tail.cs expects exactly one end-of-input read.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/native/text/direct.tail.cs:8

Opportunity. The Design regions and the reference page left out that a failed write during follow polling throws IOException, and that mode 0700 applies only to a store folder this call creates. Trigger (produced): a maintainer or the ganda follow-up task reads these regions as intent. Impact: a later edit could put the broad catch or the chmod back. Fixed in 02ff821a: direct.tail.cs, tail-engine.cs, tail-store.cs and native-text-commands.md state both behaviors. None of these files changed since round 2. Recurrence: ClosedReader_Should_EndFollow and OldSavedFiles_Should_BeDeletedWhenTheStampIsDue hold the behavior.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/native/text/tail-slice.cs:334

Opportunity. The whole-block skip branch in the line-window output loop could never run. Trigger (produced): every pipe read goes through this loop and none took the branch. Impact: dead code contradicted the trim rule. Fixed in 02ff821a: the branch is deleted and the delimiter count is discarded. Unchanged since round 2. Recurrence: the block-boundary comparison tests cover the output.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru/native/text/tail-store.cs:54

Violation, constructed. Tail accepts a default per-user store folder that another user owns. Trigger (constructed): on a shared machine, another local user creates `<temp>/tw-agent-streams/<victim>` with open permissions first. Impact: that user can delete saved streams, and a planted `.cleanup-stamp` symbolic link could make Cleanup empty an old file and set its mode to 0600. Saved streams themselves are still mode 0600. Fix, if the store is touched again: for the default folder only, return no stream when its mode grants group or others any access. Recurrence: a save test with an existing open default folder. Won't fix: constructed trigger, no org machine is known to have this setup; recorded once and does not block.

## Reviewer summary

Round 3 review of task 198 at 67547bc2. Nothing is open and there are no new findings. The disposition is accepted-exceptions: M1, M2 and M3 stay fixed, and M4 stays won't fix.

The only change since round 2 is a second merge of origin/master (9dfdeca1), plus one session line in work.md. The merge had no conflicts. It brings in the JSON-RPC change (task 197) and the removal of old documents (task 183). Outside the kanban folder, none of the files it brings in are files the Tail change touches, and the Tail change against master is the same as the one reviewed in round 2.

I also checked these points in the merged tree:
- The fixes for M1, M2 and M3 are still there.
- All Tail source and test files are under the 500-line cap, and master's shorter line-cap baseline does not affect them.
- No conflict markers are left, and nothing refers to the removed Tail members.
- The local origin/master ref is one kanban-only commit ahead, and a trial merge had no conflicts.

I did not run the build, tests, audit, hooks or a probe. The build and the 127 passing tests recorded in work.md predate this second merge. The host's verify step reported Pass, and CI covers the merged tree and the aggregate test run.

Follow-up: ganda must move to the new parse results and use an output stream that reports a closed pipe, as described in work.md. I added the round 3 disposition to the Results section of work.md and left it unstaged for the host.
