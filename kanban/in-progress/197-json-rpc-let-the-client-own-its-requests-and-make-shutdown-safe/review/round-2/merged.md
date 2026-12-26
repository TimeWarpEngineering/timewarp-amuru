# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 94b0946ba36dd053ba462df2a8c896a3d65b0444..47a55f7a340af290255df4f79bc444e7666b535f
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/developer/how-to-guides/how-to-use-json-rpc.md:49

Opportunity (documentation drift). The how-to described the old shutdown after the child closes standard output, and no document mentioned the strict-mock refusal. Fixed in 3b9b56f2: the guide now says that closing standard output starts the same sequence as dispose (SIGTERM on Unix, a wait of up to WithTimeoutGracePeriod with a five second default, then a process-tree kill), and that StartAsync throws InvalidOperationException under strict CommandMock while MockBehavior.Loose runs the real child. This matches EndChildAsync, CommandOptions.DefaultTimeoutGracePeriod, JsonRpcClientBuilder.StartAsync and the conceptual design document.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/197-json-rpc-let-the-client-own-its-requests-and-make-shutdown-safe/work.md:32

Opportunity (the recorded validation did not cover the refactored ordinary command path). Fixed in 3b9b56f2: How to validate now says the full suite is reserved for PR CI and records shell-builder.with-arguments.round-trip.cs (4 tests passed) and cli-configuration.set-command-path.cs (5 tests passed). Those counts match the test methods in the two files, which cover the .cs argument rewrite and the path override.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/core/command-extensions.cs:26

Opportunity (stale Design region). Two bullets named Run for logic that had moved to ResolveCommand. Fixed in 3b9b56f2: both bullets now name ResolveCommand, a new bullet says Run and JsonRpcClientBuilder.StartAsync share it, and the mock-identity bullet stays on Run.

## Reviewer summary

Round 2 review of task 197 at 47a55f7a. The three round 1 findings are fixed, I found no new defects, and the disposition is clean.

The change since round 1 is documentation, Design comments and the validation record; no executable code changed.
- M1: the how-to now describes the shutdown sequence and the strict-mock refusal, and both match the code and the conceptual design document.
- M2: the record now includes two ordinary-command test files that cover the refactored launch path, and says the full suite is left to PR CI.
- M3: the Design bullets now name ResolveCommand and say that both launch paths share it.

I read the delta and the code it describes. I ran no build, test, audit or targeted command, so the test results are the implementer's recorded ones. I added the review disposition to Results in work.md and left it unstaged for the host.

Follow-up: the full test suite has not been recorded on this branch, so PR CI is the first full run. The branch is 46 commits behind master, up from 7 in round 1, and I did not review those commits.
