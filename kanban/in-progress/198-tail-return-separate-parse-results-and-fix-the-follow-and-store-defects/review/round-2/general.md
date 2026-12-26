# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 09c8f4bdbeab173abe5ea4681d035396172567f0..e20e06df677fcccbd20d2aa435bddaccdded6efa
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/native/text/tail-slice.cs:310

Violation. A last-N-lines read from a terminal needed end of input twice, because the block loop read again after a short block. Trigger (produced): `tail -n 5` with terminal stdin, then Ctrl-D. Impact: the command appeared to hang. Fixed in 02ff821a: the loop leaves when `read < BlockSize`, after the block is queued and trimmed and before the spill check. An input that is an exact multiple of the block size ends on one zero-length read, and the spill path also reads end of input once. Recurrence: LastLinesOnAPipe_Should_StopAtTheFirstEndOfInput in commands.tail.cs expects exactly one end-of-input read.

### M2 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru/native/text/direct.tail.cs:8

Opportunity. The Design regions and the reference page left out that a failed write during follow polling throws IOException, and that mode 0700 applies only to a store folder this call creates. Trigger (produced): a maintainer or the ganda follow-up task reads these regions as intent. Impact: a later edit could put the broad catch or the chmod back. Fixed in 02ff821a: direct.tail.cs, tail-engine.cs, tail-store.cs and native-text-commands.md now state both behaviors, and each statement matches the code. Recurrence: ClosedReader_Should_EndFollow and OldSavedFiles_Should_BeDeletedWhenTheStampIsDue hold the behavior.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru/native/text/tail-slice.cs:334

Opportunity. The whole-block skip branch in the line-window output loop could never run. Trigger (produced): every pipe read goes through this loop and none took the branch. Impact: dead code contradicted the trim rule. Fixed in 02ff821a: the branch is deleted and the delimiter count is discarded. The trim rule still keeps the remaining skip within the first kept block, so the output is unchanged. Recurrence: the block-boundary comparison tests cover the output.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru/native/text/tail-store.cs:54

Violation, constructed. Tail accepts a default per-user store folder that another user owns. Trigger (constructed): on a shared machine, another local user creates `<temp>/tw-agent-streams/<victim>` with open permissions first. Impact: that user can delete saved streams, and a planted `.cleanup-stamp` symbolic link could make Cleanup empty an old file and set its mode to 0600. Saved streams themselves are still mode 0600. Fix, if the store is touched again: for the default folder only, return no stream when its mode grants group or others any access. Recurrence: a save test with an existing open default folder. Won't fix: constructed trigger, no org machine is known to have this setup; recorded once and does not block.

## Reviewer notes

Reviewed the change since round 1 (09c8f4bd to e20e06df): fix commit 02ff821a, the origin/master merge da0be980, and the updated work.md record. Also reread the full Tail engine, slice, store and capture code that the fix touches.

Fix pass: M1, M2 and M3 are resolved. I traced the line-window loop for a short block, an input that is an exact multiple of the block size, the spill hand-off and the saved-stream wrapper. Each path stops at the first end of input, and line totals and output are unchanged. The new test would fail on the old loop. The shared pipe stream now counts end-of-input reads without changing what it returns. The Design regions and the reference page match the code.

Merge: the only product conflict was PublicAPI.Unshipped.txt. The result holds the CliConfiguration and CommandOutput removals from master and all Tail entries. No code outside the kanban folder still uses the members master removed. Outside the kanban folder, the branch differs from the merged master commit only in Tail source, tests, reference page and API list.

Task match: the goal restatement repeats the task, so there is no misread.

Record: work.md covers the fix and the merge with a clean build, 127 passing tests in 12 test files and a clean audit. The aggregate run is left to CI. No gate, hook or probe was run in this round. No new findings.
