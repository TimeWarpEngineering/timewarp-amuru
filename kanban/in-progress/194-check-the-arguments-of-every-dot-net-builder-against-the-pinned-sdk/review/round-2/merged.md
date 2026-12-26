# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: a2becdd71b2f229fd06618c703e60c0a0a61a10c..e5355a47dd0e709338b294c9a54f9148fe21f2eb
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 3 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk.shared.cs:10

Opportunity. The pinned-directory, NuGet config and repo-root helpers were copied across the cli-smoke, sdk-options and validation test files. Fixed: SdkTestDirectory in dot-net.sdk.shared.cs is now the only owner, all three runfiles use #:include, and the copies are deleted. This follows the shell-builder-analyzer.shared.cs pattern. work.md records passing standalone runs of all three files and a 25 of 25 aggregate run.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:246

Opportunity. The help loop asserted that the invented option was absent from help text, which could not fail in practice. Fixed: the assertion is deleted, and the dev-certs rejection after the loop remains as the real negative check.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:255

Opportunity. ToolRun_Should_ReportMissingCommand existed in both cli-smoke and sdk-options. Fixed: the cli-smoke copy is deleted and its Design region no longer mentions run. The remaining test is the one that forwards an argument after `--`.

### M4 — Severity: nit — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:82

Opportunity. Bare `-bl` and `-nodeReuse:true` never reached the pinned SDK. Fixed: a second DotNet.MsBuild(Project) call uses WithBinaryLog() and WithNodeReuse(true) and expects exit 0. The builder source confirms that those calls emit exactly these two tokens.

## Reviewer summary

Round 2 review of task 194 at e5355a47. All four round 1 findings are fixed, I found nothing new, and the disposition is clean.

The fix pass changes only test files:
- M1: the SDK pin and NuGet config helpers now live once in dot-net.sdk.shared.cs, and all three runfiles include it.
- M2: the assertion that could not fail is gone.
- M3: only the tool run test that forwards an argument remains.
- M4: a second MSBuild call now runs bare `-bl` and `-nodeReuse:true` against the pinned SDK.

The goal restatement matches the task, so there is no misread to record.

I reviewed by reading the diff and the recorded results. I ran no build, tests, audit or hooks, and no targeted command. The implementer recorded a clean build, passing standalone runs of all three test files (11, 8 and 6 tests), 25 of 25 when those three run together in aggregate mode, and a clean audit.

I added the review disposition to Results in work.md and left it unstaged for the host.

Two things to know:
- No full `./bin/dev test` run is recorded, so CI is the first recorded full-suite check.
- The option lists are written by hand, so an option added to a builder later is not tested until someone adds it here.

The branch is 17 commits behind the local master. The DotNet builder source and the dot-net-commands tests have not changed on master since this branch started.
