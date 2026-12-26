# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: ed002ef8eda5f9f969fd7e688b2e192bd3482c02..a2becdd71b2f229fd06618c703e60c0a0a61a10c
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:277

Opportunity. CreatePinnedEmptyDirectory, WriteClearedNuGetConfig and FindRepoRoot are copied from dot-net.cli-smoke.cs. A diff of the two file tails reports them identical, including the amuru-cli-smoke- temp folder prefix. dot-net.validation.cs already holds another copy of FindRepoRoot and CreatePinnedEmptyDirectory. Trigger (produced): any change to how the SDK pin is copied or the repo root is found. Impact: three places must change together, and a missed one can test against a different SDK without any error. Fix: move the helpers to one shared file in dot-net-commands, use #:include in the runfiles that need it, and delete the copies. analyzers/shell-builder-analyzer.shared.cs already does this, and the aggregate runner compiles it once. Check the result both as a single runfile and in the aggregate suite, and record both in work.md. Recurrence: one owner for the helpers.

### M2 — Severity: nit — Status: open

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:237

Opportunity. `words.ShouldNotContain(Unknown)` cannot fail in practice. The loop runs each command with --help and never passes the invented option, so the help text has no reason to contain it. Impact: the line looks like a check that push, template install and template uninstall reject an unknown option, but the file's Design region says install and push accept one. Fix: delete the assertion. The dev-certs rejection after the loop is the real negative check.

### M3 — Severity: nit — Status: open

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:252

Opportunity. ToolRun_Should_ReportMissingCommand has the same name, setup and SDK message assertion as the test in dot-net.cli-smoke.cs. The only difference is the forwarded argument after `--`. Impact: two SDK launches and two copies of the same message text for one behavior. Fix: keep one test, the version that forwards an argument, and delete the other.

### M4 — Severity: nit — Status: open

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:80

Opportunity. The task asks for every option, but two tokens the MsBuild builder can emit never reach the SDK here: bare `-bl` from WithBinaryLog() and `-nodeReuse:true` from WithNodeReuse(true). The test runs only WithBinaryLog("probe.binlog") and WithNodeReuse(false). Trigger (produced): an SDK update that changes either form. Impact: the new check would not report it. Fix: add a second DotNet.MsBuild(Project) call with WithBinaryLog() and WithNodeReuse(true) and expect exit 0. If a reused node would outlive the test, leave out WithNodeReuse(true) and say so in the Design region.

## Reviewer notes

Reviewed the full diff against master: one new test file plus the task kitchen. Read every builder under source/timewarp-amuru-tools/dot-net-commands, the existing dot-net.cli-smoke.cs, the aggregate runner props, and the origin finding RR-dotnet-12 with its disposition, T22 and the decision that filed it.

Coverage: build, clean, restore, pack, publish, test, msbuild and run are run with their options against a project with empty targets. Add package, format, new, new list, tool install, uninstall and restore, NuGet locals and user secrets are run with one invented option, and the test requires exactly one distinct rejection naming it. Template install and uninstall, NuGet push and dev-certs are checked against command help. That is weaker, but the reason is recorded. The only missing tokens are the two in M4.

False passes: I suspected that project-mode `dotnet run` and `dotnet test` might hide an unknown option. Targeted commands showed both exit 1, so exit 0 is a meaningful check. The file-app case checks the exact forwarded argument and environment variable.

Safety: temporary folders are deleted in finally blocks, and parser probes set DOTNET_CLI_HOME to the temporary folder. The dev-certs command includes --clean and --trust, but it runs only with --help or with the invented option, which the SDK rejects as a usage error.

Conclusion: correct and in line with the goal. The remaining work is removing duplication (M1, M3), deleting an assertion that cannot fail (M2) and closing a small coverage gap (M4).
