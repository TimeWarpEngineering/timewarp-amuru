# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c63f4252dd6eb351c914d7b1ae8d0da0c825aaf2..b83a58ff9fcea25c8012df6c620aa225a7316a43
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt:2

Violation. This version-bump pull request leaves the public API baseline unpromoted in both packable projects. Trigger (produced): the PR moves <Version> from 3.0.0-beta.19 to 3.0.0-beta.20 while source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt still holds 46 added and 205 *REMOVED* lines, and source/timewarp-amuru-tools/public-api/PublicAPI.Unshipped.txt holds 118 added and 1232 *REMOVED* lines. Both files are identical to tag v3.0.0-beta.19, so all of these changes are already published. AGENTS.md (Public API surface, Release) and documentation/developer/guides/releasing.md step 1 require the promotion in the version-bump PR. Commit caefa230 (task 159, a wave task with the same 'Edit Directory.Packages.props in this repo only' wording) did it. Impact: Shipped.txt still lists 1437 members that beta.19 no longer has, and Unshipped.txt reports released changes as pending. beta.20 would ship with that wrong baseline, and later API changes would mix with it. Fix: in each project, move the added Unshipped lines into PublicAPI.Shipped.txt, delete the Shipped line matching each *REMOVED* line, drop the *REMOVED* lines, and leave Unshipped as only '#nullable enable'. All *REMOVED* lines have an exact match in Shipped today. Then run ./bin/dev build so RS0016, RS0017, RS0024 and RS0050 check the result, and record the promotion in ## Results. Recurrence: a proposed ganda repo audit or dev release check that fails when <Version> changes while a packable project's Unshipped file has more than its header.

## Reviewer notes

Reviewed the full product diff (Directory.Packages.props and source/Directory.Build.props), the task, the implementer restatement and the recorded Results. The three pins and the version match the task exactly, and the restatement matches the task. The beta.20 nuspecs show Ramani beta.38 and Terminal beta.11 on Amuru, and Amuru beta.20 and Terminal beta.11 on Tools, with no SourceGenerators dependency. Ramani beta.38 and Terminal beta.11 no longer depend on TimeWarp.Builder, and nothing in this repo's source or project files references it. Terminal beta.11 removes public types, so I compared the Terminal members Jaribu beta.27 uses and found them still present with the same signatures. One targeted command, `dotnet run tests/timewarp-amuru/single-file-tests/core/command-mock.cs`, tested the suspected runtime binary break: 23 of 23 passed and its deps.json resolves Terminal beta.11. The one defect is M1: the version-bump PR does not promote the public API files. The recorded validation covers a build and package inspection but no tests, so the full suite rests on CI.
