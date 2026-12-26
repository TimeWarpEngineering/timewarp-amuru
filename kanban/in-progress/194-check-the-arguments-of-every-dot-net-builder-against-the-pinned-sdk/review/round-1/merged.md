# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: ed002ef8eda5f9f969fd7e688b2e192bd3482c02..a2becdd71b2f229fd06618c703e60c0a0a61a10c
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 3 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:277

Opportunity. CreatePinnedEmptyDirectory, WriteClearedNuGetConfig and FindRepoRoot are copied from dot-net.cli-smoke.cs. A diff of the two file tails reports them identical, including the amuru-cli-smoke- temp folder prefix. dot-net.validation.cs already holds another copy of FindRepoRoot and CreatePinnedEmptyDirectory. Trigger (produced): any change to how the SDK pin is copied or the repo root is found. Impact: three places must change together, and a missed one can test against a different SDK without any error. Fix: move the helpers to one shared file in dot-net-commands, use #:include in the runfiles that need it, and delete the copies. analyzers/shell-builder-analyzer.shared.cs already does this, and the aggregate runner compiles it once. Check the result both as a single runfile and in the aggregate suite, and record both in work.md. Recurrence: one owner for the helpers.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:237

Opportunity. `words.ShouldNotContain(Unknown)` cannot fail in practice. The loop runs each command with --help and never passes the invented option, so the help text has no reason to contain it. Impact: the line looks like a check that push, template install and template uninstall reject an unknown option, but the file's Design region says install and push accept one. Fix: delete the assertion. The dev-certs rejection after the loop is the real negative check.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:252

Opportunity. ToolRun_Should_ReportMissingCommand has the same name, setup and SDK message assertion as the test in dot-net.cli-smoke.cs. The only difference is the forwarded argument after `--`. Impact: two SDK launches and two copies of the same message text for one behavior. Fix: keep one test, the version that forwards an argument, and delete the other.

### M4 — Severity: nit — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs:80

Opportunity. The task asks for every option, but two tokens the MsBuild builder can emit never reach the SDK here: bare `-bl` from WithBinaryLog() and `-nodeReuse:true` from WithNodeReuse(true). The test runs only WithBinaryLog("probe.binlog") and WithNodeReuse(false). Trigger (produced): an SDK update that changes either form. Impact: the new check would not report it. Fix: add a second DotNet.MsBuild(Project) call with WithBinaryLog() and WithNodeReuse(true) and expect exit 0. If a reused node would outlive the test, leave out WithNodeReuse(true) and say so in the Design region.

## Reviewer summary

Round 1 review of task 194 at a2becdd7. The change adds one test file, dot-net.sdk-options.cs, and no product code. It meets the goal, and I found no bugs. Four small findings are open: one suggestion and three nits.

I compared every public option in the DotNet builders with the new test. Each distinct flag reaches the pinned SDK except two MSBuild tokens: bare `-bl` and `-nodeReuse:true` (M4). This corrects my mid-review note that every option was covered. The other findings are test helpers copied from cli-smoke (M1), an assertion that cannot fail (M2), and a near-duplicate tool run test (M3).

The goal restatement matches the task, so there is no misread to record. The departures from the task wording for template install and uninstall, NuGet push and dev-certs are explained under Spec corrections in work.md, and I agree with them.

I ran three targeted commands, each to check one suspected gap; none showed a bug:
- `dotnet run --project probe.csproj --no-build --configuration Release --amuru-unknown-option`, in a temporary folder, in case project-mode run hides an unknown option. It exits 1, so the test would catch one.
- `dotnet test probe.csproj --no-build --amuru-unknown-option`, in the same folder and for the same reason. MSBuild rejects the switch and it exits 1.
- `dotnet dev-certs https --help`, in case the help layout breaks the test's word matching. It does not.

I removed the temporary folder. I did not run the build, test suite, audit or hooks. The implementer recorded a passing build, all six new tests passing on their own, and a clean audit. No `./bin/dev test` run is recorded, so CI is the first recorded check of this file inside the combined suite.

The option lists are written by hand, so an option added to a builder later is not tested until someone adds it here.

## Reviewer detail

fix pass needed for open findings M1, M2, M3, M4
