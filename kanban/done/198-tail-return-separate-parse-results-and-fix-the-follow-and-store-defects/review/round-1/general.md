# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: fcb1cecf39b701246c9a4b8d3ebe0c2fd72d1358..09c8f4bdbeab173abe5ea4681d035396172567f0
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: source/timewarp-amuru/native/text/tail-slice.cs:291

Violation. A last-N-lines read from a terminal now needs end of input twice. Trigger (produced): run `tail` or `tail -n 5` with terminal stdin, type a few lines, press Ctrl-D. `ReadAtLeast(buffer, BlockSize, throwOnEndOfStream: false)` returns a short block because the stream already returned 0, but the loop only stops on `read == 0`, so it reads the terminal again and waits for a second Ctrl-D. Evidence: one targeted scratch probe (`dotnet run --file probe.cs`, referencing this library project, run to check this suspected bug) used a non-seekable stream that returns 4 bytes and then 0, and counted 2 zero-length reads. The previous loop broke on the first 0. Impact: the command appears to hang, unlike the system tail and the code before this change. Fix: treat a short block as the end. After the block is enqueued and trimmed, leave the loop when `read < BlockSize`, and do this before the spill check or make the spill path skip its extra read too. Recurrence: a test in commands.tail.cs with a non-seekable stream that fails if it is read again after returning 0.

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru/native/text/direct.tail.cs:6

Opportunity. The Design regions and the reference page leave out two behaviors this change introduces. (1) A failed output write while polling now escapes `Direct.Tail` as an IOException. The Design in direct.tail.cs still says file errors become exit code 1 and only programmer errors throw. The Design in tail-engine.cs does not mention it. native-text-commands.md says follow ends when an output write fails, but not that it throws. ganda relies on this contract for RR-nativetext-04. (2) tail-store.cs:6 says the folder is mode 0700 and line 12 still lists `tighten`, and the reference page says the per-user folder is mode 0700, but the mode is now set only when this call creates the folder. Trigger (produced): a maintainer or the ganda follow-up task reads these regions as intent. Impact: the next edit could put the broad catch or the chmod back as an apparent fix. Fix: add one Design line to tail-engine.cs and one to direct.tail.cs saying a failed write during follow throws IOException to the caller; change the tail-store.cs Design to say 0700 applies to a folder this call creates and an existing folder is left alone; make the same two corrections in native-text-commands.md. Recurrence: ClosedReader_Should_EndFollow and OldSavedFiles_Should_BeDeletedWhenTheStampIsDue already hold the behavior.

### M3 — Severity: nit — Status: open

- Location: source/timewarp-amuru/native/text/tail-slice.cs:332

Opportunity. The `if (skip > delimiters) { skip -= delimiters; continue; }` branch can never run. The trim loop above ends only when `retained - oldest.Delimiters + (partial ? 1 : 0) <= count`, which means `skip <= oldest.Delimiters` for the first kept block, and `skip` is 0 or less for every later block. Trigger (produced): every pipe read goes through this loop, and none takes the branch. Impact: dead code suggests that a whole kept block may need to be skipped, which contradicts the trim rule. Fix: delete the branch; the delimiter count is then unused in this foreach and can be discarded. Recurrence: none needed; the block-boundary comparison tests cover the output.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru/native/text/tail-store.cs:54

Violation, constructed. Tail now accepts a default per-user store folder that another user owns. Trigger (constructed): on a shared machine, another local user creates `<temp>/tw-agent-streams/<victim>` with open permissions first, because the parent is mode 01777. Before this change the chmod on that folder failed, so TryCreate returned false and nothing was saved. Now the existing folder is used as it is. Impact: the other user can delete saved streams, and a planted `.cleanup-stamp` symbolic link to an old file would make Cleanup empty that file and set its mode to 0600. Saved streams themselves are still mode 0600. Evidence: read from the code, not run. On this machine `ls -la /tmp/tw-agent-streams` shows a single user folder, owned by that user with mode 0700, so no org machine is known to have this setup. Fix, if the store is touched again: for the default folder only, return no stream when its mode grants group or others any access. Recurrence: a save test with an existing open default folder. Won't fix: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the full diff fcb1cecf..09c8f4bd: Tail source, tests, reference page and public API files, together with the task, the implementer's restatement, the task 173 decisions and disposition notes, and ganda's tail command as the real consumer.

Task match: the restatement repeats the task's items without change, so there is no misread. All nine items are implemented. Help, version, usage error and run are separate closed results and the bools are gone. The byte window copies spans, the line window keeps blocks, and one counting loop remains, with before and after measurements recorded for both pipe paths. The pipe test stream is shared. Pipes given as files and short virtual files are read forward, and files that cannot be seeked are not followed. A failed write ends follow. The text checks on error messages are gone. An uncut stream drops its saved copy. The store option is internal, and cleanup matches only Tail's own file names. The line window spills to disk at about 8 MiB.

Correctness: I traced the ring wrap, block trimming, spill hand-off, line totals, follow positions and truncation. The one behavior defect is the extra read after end of input (M1). The trim rule also shows that one output branch is dead (M3). A suspected stale buffer after in-place rewrites did not reproduce in the probe, and the truncation message for a followed /proc file matches GNU tail 9.12, so neither is a finding.

Intent and documentation: Design regions and the reference page miss the new throwing behavior and the narrower folder mode rule (M2). Removing the chmod also removed a guard against a folder owned by another user, recorded as a constructed nit (M4).

Record: work.md lists a clean build, six Tail test files and the audit. The aggregate suite was not run locally and is stated as CI's job. No build, test suite, audit or hook was run in this review.
