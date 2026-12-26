# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7f4c0ab73e7d9b5b2ad940404721e121c284cfb3..94b0946ba36dd053ba462df2a8c896a3d65b0444
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/developer/how-to-guides/how-to-use-json-rpc.md:51

Opportunity (documentation drift). The how-to still says that after the child closes standard output "The client waits briefly for the process to exit, then kills a child that is still running." Trigger (produced): any reader of the user guide after this change. EndChildAsync now sends SIGTERM on Unix as soon as stdout closes, waits the full WithTimeoutGracePeriod (default 5 seconds, previously a fixed 500 ms), then kills the process tree. The conceptual design document was updated and this guide was not, so the two disagree. No document mentions the new refusal either: StartAsync throws InvalidOperationException inside a strict CommandMock scope. Impact: a caller whose child closes stdout and then cleans up does not learn that it is signalled at once, or that the grace option governs this path. Fix: rewrite that sentence to say that closing standard output starts the same shutdown as dispose (terminate signal on Unix, the WithTimeoutGracePeriod wait, then a process-tree kill), and add one sentence saying that StartAsync throws under strict CommandMock and that MockBehavior.Loose runs the real child. Recurrence: none that code can enforce; this is prose.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/197-json-rpc-let-the-client-own-its-requests-and-make-shutdown-safe/work.md

Opportunity (the recorded validation does not cover the whole change). The change refactors CommandExtensions.Run (source/timewarp-amuru/core/command-extensions.cs:40-87), which builds the CommandResult for ordinary commands, and moves the path override and the .cs argument rewrite into ResolveCommand. How to validate records the build, four JSON-RPC test files and the audit. It records no full test run and no core or configuration test, and it does not say why. Trigger (produced): this change's own edit to the shared launch path. By reading, the new code is equivalent to the old, so this is a gap in the record and not a suspected bug. Impact: nothing recorded shows that the .cs rewrite and the overrides still work for ordinary commands. Fix: run ./bin/dev test and record the result under How to validate. If the full suite cannot run on this base, say why and record at least tests/timewarp-amuru/single-file-tests/core/shell-builder.with-arguments.round-trip.cs (it uses argv-echo.cs) and tests/timewarp-amuru/single-file-tests/configuration/cli-configuration.set-command-path.cs. Recurrence: the CI test run on the pull request.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-amuru/core/command-extensions.cs:26

Opportunity (stale Design region). The bullets at lines 26-28, "Run: Insert -- at the beginning of arguments" and "Run: Direct execution of a .cs file relies on the Unix shebang", describe code that this change moved out of Run into ResolveCommand. The repository convention is a `- Member: text` bullet that names the member it explains. Trigger (produced): a reader looking for the reason behind ResolveCommand finds no bullet for it, and nothing says that the JSON-RPC launch shares it. Impact: the Design region, which is the intent source for this file, points at the wrong member. Fix: rename those two bullets to ResolveCommand and add that both Run and JsonRpcClientBuilder.StartAsync call it. Leave the mock-identity bullet on Run. Recurrence: none proposed for a two-line comment fix.

## Reviewer summary

Round 1 review of task 197 at 94b0946b. All six checklist items are implemented as the task describes, and I found no correctness bug. The implementer's restatement matches the task, so there is no misread to record.

I read the source and test diff, the surrounding session machine, client and child-process code, the originating findings in task 173, and Ramani's activity runner. I ran no build, test, audit or targeted command.

Three findings are open, none of them a code defect:
- M1: the JSON-RPC how-to still describes the old shutdown after stdout closes, and no document mentions the new strict-mock refusal.
- M2: the recorded gates cover only the JSON-RPC test files, although CommandExtensions.Run, which builds the CommandResult for ordinary commands, was refactored.
- M3: two Design bullets in command-extensions.cs still name Run for logic that moved to ResolveCommand.

Left as is, because the task prescribes this shutdown sequence: if a launcher that does not exec exits on SIGTERM within the grace period, the tree kill never runs, so its descendants can outlive it.

The branch is 7 commits behind master. Outside kanban, those commits touch only the analyzer test files, which this change does not edit.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
