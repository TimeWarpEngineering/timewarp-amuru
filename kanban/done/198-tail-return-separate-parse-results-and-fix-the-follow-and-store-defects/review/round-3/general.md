# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 9dfdeca16940cced86dea6afab7429449888076b..67547bc27d5449aa5a7479b24471424238348fe1
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/native/text/tail-slice.cs:310

Violation. A last-N-lines read from a terminal needed end of input twice, because the block loop read again after a short block. Trigger (produced): `tail -n 5` with terminal stdin, then Ctrl-D. Impact: the command appeared to hang. Fixed in 02ff821a and still in place after the second master merge: the loop leaves when `read < BlockSize`, after the block is queued and trimmed and before the spill check. Recurrence: LastLinesOnAPipe_Should_StopAtTheFirstEndOfInput in commands.tail.cs expects exactly one end-of-input read.

### M2 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru/native/text/direct.tail.cs:8

Opportunity. The Design regions and the reference page left out that a failed write during follow polling throws IOException, and that mode 0700 applies only to a store folder this call creates. Trigger (produced): a maintainer or the ganda follow-up task reads these regions as intent. Impact: a later edit could put the broad catch or the chmod back. Fixed in 02ff821a: direct.tail.cs, tail-engine.cs, tail-store.cs and native-text-commands.md state both behaviors. None of these files changed since round 2. Recurrence: ClosedReader_Should_EndFollow and OldSavedFiles_Should_BeDeletedWhenTheStampIsDue hold the behavior.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru/native/text/tail-slice.cs:334

Opportunity. The whole-block skip branch in the line-window output loop could never run. Trigger (produced): every pipe read goes through this loop and none took the branch. Impact: dead code contradicted the trim rule. Fixed in 02ff821a: the branch is deleted and the delimiter count is discarded. Unchanged since round 2. Recurrence: the block-boundary comparison tests cover the output.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru/native/text/tail-store.cs:54

Violation, constructed. Tail accepts a default per-user store folder that another user owns. Trigger (constructed): on a shared machine, another local user creates `<temp>/tw-agent-streams/<victim>` with open permissions first. Impact: that user can delete saved streams, and a planted `.cleanup-stamp` symbolic link could make Cleanup empty an old file and set its mode to 0600. Saved streams themselves are still mode 0600. Fix, if the store is touched again: for the default folder only, return no stream when its mode grants group or others any access. Recurrence: a save test with an existing open default folder. Won't fix: constructed trigger, no org machine is known to have this setup; recorded once and does not block.

## Reviewer notes

Reviewed the change since round 2 (e20e06df to 67547bc2): the origin/master merge f1edde5b and the work.md session line in 67547bc2.

Merge: re-running it shows no conflicts and no hand edits. Outside the kanban folder, the files master brought in and the files the Tail change touches do not overlap, and the Tail diff against master has the same added and removed lines as in round 2. The incoming JSON-RPC and document-removal changes belong to tasks 197 and 183, so I checked only how they interact with this task. The command-resolution refactor and the JSON-RPC changes do not touch Tail, its tests, the shared test helper or the public API list.

Earlier findings: I reread the line-window loop, the end-of-input test and the Design regions of direct.tail.cs and tail-store.cs in the merged tree. M1, M2 and M3 remain fixed. M4 remains a constructed trigger marked won't fix.

Line cap: verify merged master after a source-file-line-cap refusal. Every Tail source and test file is under 500 lines, and the baseline entries master dropped belong to documents it deleted.

Task match: the goal restatement repeats the task, so there is no misread.

Record: the build, test and audit results in work.md predate this merge. With no shared files, no conflicts and a Pass from the host verify step, I did not raise a finding. CI covers the merged tree. I ran no gate, hook or probe. No new findings.
