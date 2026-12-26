# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7f4c0ab73e7d9b5b2ad940404721e121c284cfb3..94b0946ba36dd053ba462df2a8c896a3d65b0444
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: documentation/developer/how-to-guides/how-to-use-json-rpc.md:51

Opportunity (documentation drift). The how-to still says that after the child closes standard output "The client waits briefly for the process to exit, then kills a child that is still running." Trigger (produced): any reader of the user guide after this change. EndChildAsync now sends SIGTERM on Unix as soon as stdout closes, waits the full WithTimeoutGracePeriod (default 5 seconds, previously a fixed 500 ms), then kills the process tree. The conceptual design document was updated and this guide was not, so the two disagree. No document mentions the new refusal either: StartAsync throws InvalidOperationException inside a strict CommandMock scope. Impact: a caller whose child closes stdout and then cleans up does not learn that it is signalled at once, or that the grace option governs this path. Fix: rewrite that sentence to say that closing standard output starts the same shutdown as dispose (terminate signal on Unix, the WithTimeoutGracePeriod wait, then a process-tree kill), and add one sentence saying that StartAsync throws under strict CommandMock and that MockBehavior.Loose runs the real child. Recurrence: none that code can enforce; this is prose.

### M2 — Severity: suggestion — Status: open

- Location: kanban/in-progress/197-json-rpc-let-the-client-own-its-requests-and-make-shutdown-safe/work.md

Opportunity (the recorded validation does not cover the whole change). The change refactors CommandExtensions.Run (source/timewarp-amuru/core/command-extensions.cs:40-87), which builds the CommandResult for ordinary commands, and moves the path override and the .cs argument rewrite into ResolveCommand. How to validate records the build, four JSON-RPC test files and the audit. It records no full test run and no core or configuration test, and it does not say why. Trigger (produced): this change's own edit to the shared launch path. By reading, the new code is equivalent to the old, so this is a gap in the record and not a suspected bug. Impact: nothing recorded shows that the .cs rewrite and the overrides still work for ordinary commands. Fix: run ./bin/dev test and record the result under How to validate. If the full suite cannot run on this base, say why and record at least tests/timewarp-amuru/single-file-tests/core/shell-builder.with-arguments.round-trip.cs (it uses argv-echo.cs) and tests/timewarp-amuru/single-file-tests/configuration/cli-configuration.set-command-path.cs. Recurrence: the CI test run on the pull request.

### M3 — Severity: nit — Status: open

- Location: source/timewarp-amuru/core/command-extensions.cs:26

Opportunity (stale Design region). The bullets at lines 26-28, "Run: Insert -- at the beginning of arguments" and "Run: Direct execution of a .cs file relies on the Unix shebang", describe code that this change moved out of Run into ResolveCommand. The repository convention is a `- Member: text` bullet that names the member it explains. Trigger (produced): a reader looking for the reason behind ResolveCommand finds no bullet for it, and nothing says that the JSON-RPC launch shares it. Impact: the Design region, which is the intent source for this file, points at the wrong member. Fix: rename those two bullets to ResolveCommand and add that both Run and JsonRpcClientBuilder.StartAsync call it. Leave the mock-identity bullet on Run. Recurrence: none proposed for a two-line comment fix.

## Reviewer notes

I checked each checklist item against the code, the task and the originating findings in task 173.

RR-jsonrpc-10: the client creates the JsonRpcInFlight and Send carries it. Complete, TimeOut and FailPending remove entries on the pump, and Release is gone from the signals and every state. Complete and TimeOut remove the id before completing the entry, so a waiter never sees a finished id in the map. The race between timeout and response still returns the response.

RR-jsonrpc-02: stdin is unbuffered and the flush is gone, so disposing the writer no longer waits for a blocked write. The fallback in DisposeAsync now kills the process tree.

RR-jsonrpc-03: the read and write loops run in one activity under a linked token, and either loop ending cancels the other. Ramani's runner treats a cancellation as an abort only when its own token fired. When a loop faults, WhenAll surfaces that fault and not the sibling's cancellation, so OnFault still receives the real exception. Server refusals now go through the outbound queue, and SingleWriter was correctly set to false.

RR-jsonrpc-04: both shutdown paths share one lazy EndChildAsync, so the child is signalled once. The exit wait after the kill and the stderr wait are each capped at two seconds.

RR-jsonrpc-07: the exception filter is removed and a test covers a cancelled observer.

RR-core-03: ResolveCommand is shared by both launch paths and reads as equivalent to the old code. A strict mock is refused before the builder is marked started.

The work record says the failing tests for 02, 03 and 04 were reproduced before the production edits. The fixture's close-stdout case now ignores SIGTERM, and the record gives the reason, so that is a stated contract change and not a weakened test. The release tests were replaced by checks that finished ids leave the map and that payloads survive.

Conclusion: no correctness defect. Three small findings are open on the user guide, the validation record and a stale Design region.
