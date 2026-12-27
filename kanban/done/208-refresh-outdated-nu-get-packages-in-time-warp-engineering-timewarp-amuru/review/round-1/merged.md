# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c63f4252dd6eb351c914d7b1ae8d0da0c825aaf2..b83a58ff9fcea25c8012df6c620aa225a7316a43
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt:2

Violation. This version-bump pull request leaves the public API baseline unpromoted in both packable projects. Trigger (produced): the PR moves <Version> from 3.0.0-beta.19 to 3.0.0-beta.20 while source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt still holds 46 added and 205 *REMOVED* lines, and source/timewarp-amuru-tools/public-api/PublicAPI.Unshipped.txt holds 118 added and 1232 *REMOVED* lines. Both files are identical to tag v3.0.0-beta.19, so all of these changes are already published. AGENTS.md (Public API surface, Release) and documentation/developer/guides/releasing.md step 1 require the promotion in the version-bump PR. Commit caefa230 (task 159, a wave task with the same 'Edit Directory.Packages.props in this repo only' wording) did it. Impact: Shipped.txt still lists 1437 members that beta.19 no longer has, and Unshipped.txt reports released changes as pending. beta.20 would ship with that wrong baseline, and later API changes would mix with it. Fix: in each project, move the added Unshipped lines into PublicAPI.Shipped.txt, delete the Shipped line matching each *REMOVED* line, drop the *REMOVED* lines, and leave Unshipped as only '#nullable enable'. All *REMOVED* lines have an exact match in Shipped today. Then run ./bin/dev build so RS0016, RS0017, RS0024 and RS0050 check the result, and record the promotion in ## Results. Recurrence: a proposed ganda repo audit or dev release check that fails when <Version> changes while a packable project's Unshipped file has more than its header.

## Reviewer summary

I reviewed the task 208 bump at b83a58ff and found one open bug, so it needs a fix pass.

The three pins and the version match the task: Ramani beta.38, Terminal beta.11, SourceGenerators beta.24 and Amuru 3.0.0-beta.20. The implementer's restatement matches the task, so there is no misread to record. The two built beta.20 packages list the expected dependencies, and SourceGenerators does not leak into either one.

M1: this is the version-bump pull request, but it does not promote the pending public API lines from Unshipped to Shipped. AGENTS.md and the releasing guide require that step in this pull request. Those lines already shipped in 3.0.0-beta.19. Task 159 had the same "Edit Directory.Packages.props in this repo only" wording and did the promotion in its bump commit, caefa230.

I ran one targeted command: `dotnet run tests/timewarp-amuru/single-file-tests/core/command-mock.cs`. Terminal beta.11 removes public types, while Jaribu beta.27 was compiled against beta.10, so I checked for a runtime break. All 23 tests passed with Terminal beta.11 loaded. I did not run the full build, full test suite or audit.

Remaining risk: the implementer recorded a build but no test run. The full suite, including Jaribu's aggregate summary path, still depends on CI for this pull request.

I added a review note to `work.md` and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1
