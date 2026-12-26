# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 94b0946ba36dd053ba462df2a8c896a3d65b0444..47a55f7a340af290255df4f79bc444e7666b535f
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: documentation/developer/how-to-guides/how-to-use-json-rpc.md:49

Opportunity (documentation drift). The how-to described the old shutdown after the child closes standard output, and no document mentioned the strict-mock refusal. Fixed in 3b9b56f2: the guide now says that closing standard output starts the same sequence as dispose (SIGTERM on Unix, a wait of up to WithTimeoutGracePeriod with a five second default, then a process-tree kill), and that StartAsync throws InvalidOperationException under strict CommandMock while MockBehavior.Loose runs the real child. This matches EndChildAsync, CommandOptions.DefaultTimeoutGracePeriod, JsonRpcClientBuilder.StartAsync and the conceptual design document.

### M2 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/197-json-rpc-let-the-client-own-its-requests-and-make-shutdown-safe/work.md:32

Opportunity (the recorded validation did not cover the refactored ordinary command path). Fixed in 3b9b56f2: How to validate now says the full suite is reserved for PR CI and records shell-builder.with-arguments.round-trip.cs (4 tests passed) and cli-configuration.set-command-path.cs (5 tests passed). Those counts match the test methods in the two files, which cover the .cs argument rewrite and the path override.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru/core/command-extensions.cs:26

Opportunity (stale Design region). Two bullets named Run for logic that had moved to ResolveCommand. Fixed in 3b9b56f2: both bullets now name ResolveCommand, a new bullet says Run and JsonRpcClientBuilder.StartAsync share it, and the mock-identity bullet stays on Run.

## Reviewer notes

I reviewed the delta from 94b0946b to 47a55f7a: the how-to guide, the Design region in command-extensions.cs and work.md. No executable code changed in that range.

I checked each new statement in the guide against JsonRpcChildProcess, JsonRpcClientBuilder, JsonRpcClient and CommandOptions. The immediate SIGTERM on Unix, the five second default grace, the tree kill, the settle margin on dispose and the strict-mock exception all match the code. The guide also agrees with the conceptual design document, and the old wording about waiting briefly is gone from the documentation.

The ResolveCommand bullets describe the code as it stands, and both callers are named correctly. The two added test records point at files that exist, with test counts that match. The audit line now reports one warning, which the record attributes to another task's worktree.

The implementer's restatement still matches the task, so there is no misread to record. Conclusion: M1, M2 and M3 are fixed, with no new findings.
