# Review round 3 — merged

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 7b9e6975a1d80761c2c3dcffa8ca321536953b16..35baa01f2fb934c9a1575c7fa5da0d364ee2aa5c
- Round: 3
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 1 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs:233

Violation in round 1: no test showed that the API keys reach the child process. Fixed in c74ec23: the push and delete tests run the built command against a stand-in dotnet that exits non-zero unless the child sees the exact key values. The round 3 merge did not touch this file, so the fix stands.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tools/dev-cli/telemetry.md:9

Opportunity in round 1: the telemetry docs did not mention the dotnet.build event or the cleared span tags. Fixed in c74ec23 in telemetry.md and dot-net.md. The merge did not touch either file. The verify-samples command that telemetry.md names as an example still calls DotNet.Build once per sample after the merge, so the text is still accurate.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.ms-build.cs:12

Opportunity in round 1: the Design regions did not record the query skip or the reason the keys go through the environment. Fixed in c74ec23 in dot-net.ms-build.cs and dot-net.nu-get.cs. The merge did not touch either file.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.nu-get.cs:162

Violation, constructed. An empty, whitespace or null key is no longer ignored. WithApiKey always sets the variable, so an empty string hides an inherited NUGET_API_KEY and null removes it. The same applies to :168 and :326. Trigger (constructed): a caller passes a blank key and relies on the inherited variable. Round 1 found no org caller that does this. Impact: the push would run without a usable key. Fix if it ever matters: ArgumentException.ThrowIfNullOrWhiteSpace. Recurrence: that guard. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer summary

Round 3 reviewed the delta since round 2 (e90b0bc to 35baa01). It is merge commit c200713, which brings in master at 7b9e697, plus kanban commits. I found nothing new, and no finding is open.

- The one conflict, in PublicAPI.Unshipped.txt, is resolved correctly. It keeps the three DotNetRunBuilder removals and both lines for the Git.WorktreeAddNewBranchAsync signature change.
- The only other hand edit outside the kitchen is in the shell-builder-analyzer.cs test. The file was 503 lines on master, over the 500-line limit (TWA0038), and is now 495. Only Design comments were shortened. No test, assertion or limit changed.
- The merge did not touch this task's builder, test or telemetry doc files.
- M1, M2 and M3 stay fixed. M4 stays wontfix (constructed trigger), so the disposition is accepted-exceptions.

I ran no build, tests or audit. I relied on the fix pass 3 record: clean build, 13 Run tests, 5 worktree tests, 24 analyzer tests, and an audit with 44 checks and no failures.

CI on PR 172 was still pending for c200713 when I last checked, so it needs to go green before the merge: https://github.com/TimeWarpEngineering/timewarp-amuru/actions/runs/51906054040. The earlier walk parked because the base branch moved. Master has moved again since this merge, but outside kanban it only changes AGENTS.md and CLAUDE.md. GitHub reports the PR as mergeable.

Two follow-ups: master itself still has the 503-line test file until this PR lands, and timewarp-ganda must drop its own `--` in test-coverage-session.cs when it takes this package. I added the round 3 disposition to Results in work.md and left it unstaged.
