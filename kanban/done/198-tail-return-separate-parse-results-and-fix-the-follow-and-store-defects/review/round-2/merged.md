# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 09c8f4bdbeab173abe5ea4681d035396172567f0..e20e06df677fcccbd20d2aa435bddaccdded6efa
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
| nit | 0 | 1 | 1 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/native/text/tail-slice.cs:310

Violation. A last-N-lines read from a terminal needed end of input twice, because the block loop read again after a short block. Trigger (produced): `tail -n 5` with terminal stdin, then Ctrl-D. Impact: the command appeared to hang. Fixed in 02ff821a: the loop leaves when `read < BlockSize`, after the block is queued and trimmed and before the spill check. An input that is an exact multiple of the block size ends on one zero-length read, and the spill path also reads end of input once. Recurrence: LastLinesOnAPipe_Should_StopAtTheFirstEndOfInput in commands.tail.cs expects exactly one end-of-input read.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/native/text/direct.tail.cs:8

Opportunity. The Design regions and the reference page left out that a failed write during follow polling throws IOException, and that mode 0700 applies only to a store folder this call creates. Trigger (produced): a maintainer or the ganda follow-up task reads these regions as intent. Impact: a later edit could put the broad catch or the chmod back. Fixed in 02ff821a: direct.tail.cs, tail-engine.cs, tail-store.cs and native-text-commands.md now state both behaviors, and each statement matches the code. Recurrence: ClosedReader_Should_EndFollow and OldSavedFiles_Should_BeDeletedWhenTheStampIsDue hold the behavior.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/native/text/tail-slice.cs:334

Opportunity. The whole-block skip branch in the line-window output loop could never run. Trigger (produced): every pipe read goes through this loop and none took the branch. Impact: dead code contradicted the trim rule. Fixed in 02ff821a: the branch is deleted and the delimiter count is discarded. The trim rule still keeps the remaining skip within the first kept block, so the output is unchanged. Recurrence: the block-boundary comparison tests cover the output.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru/native/text/tail-store.cs:54

Violation, constructed. Tail accepts a default per-user store folder that another user owns. Trigger (constructed): on a shared machine, another local user creates `<temp>/tw-agent-streams/<victim>` with open permissions first. Impact: that user can delete saved streams, and a planted `.cleanup-stamp` symbolic link could make Cleanup empty an old file and set its mode to 0600. Saved streams themselves are still mode 0600. Fix, if the store is touched again: for the default folder only, return no stream when its mode grants group or others any access. Recurrence: a save test with an existing open default folder. Won't fix: constructed trigger, no org machine is known to have this setup; recorded once and does not block.

## Reviewer summary

Round 2 review of task 198 at e20e06df. M1, M2 and M3 are fixed, M4 stays won't fix, and there are no new findings. The disposition is accepted-exceptions with nothing open.

M1 (bug): the last-N-lines read from a pipe or terminal now stops at the first end of input. A short block leaves the loop before the spill check, and the spill path also reads end of input only once. A new test counts end-of-input reads and expects one.
M2 (suggestion): the Design regions and the reference page now say that a failed write during follow polling throws IOException to the caller, and that mode 0700 applies only to a store folder Tail creates.
M3 (nit): the branch that could never run is deleted.
M4 (nit, constructed trigger): a per-user store folder owned by another user is still accepted. No org machine is known to have that setup.

The branch also merged origin/master (3c3b0240). The only product conflict was PublicAPI.Unshipped.txt, and the result keeps the entries from both sides. Outside the kanban folder, the branch differs from that master commit only in Tail source, its tests, the reference page and the API list. The local origin/master ref is six commits ahead, all kanban-only, and a trial merge had no conflicts.

I read the code and the recorded results. I did not run the build, tests, audit, hooks or a probe. The implementer recorded a clean build, 127 passing tests in 12 test files after the merge, and an audit with 45 checks passed. The aggregate test run was not done locally and is left to CI.

Follow-up: ganda must move to the new parse results and use an output stream that reports a closed pipe, as described in work.md. I added the round 2 disposition to the Results section of work.md and left it unstaged for the host.
