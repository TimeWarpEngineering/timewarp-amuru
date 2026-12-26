# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: a2becdd71b2f229fd06618c703e60c0a0a61a10c..e5355a47dd0e709338b294c9a54f9148fe21f2eb
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk.shared.cs:10

Opportunity. The pinned-directory, NuGet config and repo-root helpers were copied across the cli-smoke, sdk-options and validation test files. Fixed: SdkTestDirectory in dot-net.sdk.shared.cs is now the only owner, all three runfiles use #:include, and the copies are deleted. This follows the shell-builder-analyzer.shared.cs pattern. work.md records passing standalone runs of all three files and a 25 of 25 aggregate run.

### M2 — Severity: nit — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:246

Opportunity. The help loop asserted that the invented option was absent from help text, which could not fail in practice. Fixed: the assertion is deleted, and the dev-certs rejection after the loop remains as the real negative check.

### M3 — Severity: nit — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:255

Opportunity. ToolRun_Should_ReportMissingCommand existed in both cli-smoke and sdk-options. Fixed: the cli-smoke copy is deleted and its Design region no longer mentions run. The remaining test is the one that forwards an argument after `--`.

### M4 — Severity: nit — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:82

Opportunity. Bare `-bl` and `-nodeReuse:true` never reached the pinned SDK. Fixed: a second DotNet.MsBuild(Project) call uses WithBinaryLog() and WithNodeReuse(true) and expects exit 0. The builder source confirms that those calls emit exactly these two tokens.

## Reviewer notes

Reviewed the fix delta 29925532..e5355a47: the new shared helper, the three runfiles that include it, and the updated work.md. I re-checked M1 to M4 against the code, and all four are fixed. The moved helper bodies match the deleted ones apart from the temp folder prefix. The aggregate project globs the single-file tests, so it picks up the shared file the same way it already does for shell-builder-analyzer.shared.cs. Removing the cli-smoke tool run test loses no coverage, because the remaining test makes the same SDK message assertion. The recorded test counts agree with each other (11 + 8 + 6 = 25), and the 11 matches the tests I counted in cli-smoke. No product code changed, no check was weakened, and the goal restatement matches the task. No new findings.
