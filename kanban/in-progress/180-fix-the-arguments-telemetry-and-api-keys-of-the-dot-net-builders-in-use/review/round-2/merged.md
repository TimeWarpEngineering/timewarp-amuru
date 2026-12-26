# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 05a5586b7f52fc991ca7504bc3675b9d717e98ec..e90b0bc24668f9b68f143ad820911d2a5a92b900
- Round: 2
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

Violation in round 1: no test showed that the API keys reach the child process. Fixed in c74ec23. Push_Should_PassBothKeysToChild and Delete_Should_PassApiKeyToChild run the built command against a stand-in dotnet set through CliConfiguration.SetCommandPath. The script exits non-zero unless NUGET_API_KEY, and for push NUGET_SYMBOL_API_KEY, hold the exact values, and the test asserts exit code 0 and the output 'matched'. The path override and temp folder are cleaned up in a finally block. The ShouldNotContain checks remain, and a Design line explains why they are not vacuous.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tools/dev-cli/telemetry.md:9

Opportunity in round 1: the telemetry docs did not mention the dotnet.build event or the cleared span tags. Fixed in c74ec23. telemetry.md now describes one event per build, publish, pack, test or MSBuild command, the skipped property and item queries, and that a second event clears all three span tags. It lists msbuild as a build.command value. dot-net.md:75 describes the event and when the span keeps its tags. Both match DotNetBuildTelemetry.Tag and its five callers.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.ms-build.cs:12

Opportunity in round 1: two decisions were missing from the Design regions. Fixed in c74ec23. dot-net.ms-build.cs:12 records that property and item queries alone skip telemetry while targets, target results and restore still execute work. dot-net.nu-get.cs:6 records that the keys go through the child environment so they stay out of process listings.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.nu-get.cs:162

Violation, constructed. An empty, whitespace or null key is no longer ignored. WithApiKey always sets the variable, so an empty string hides an inherited NUGET_API_KEY and null removes it. The same applies to :168 and :326. Trigger (constructed): a caller passes a blank key and relies on the inherited variable. Round 1 found no org caller that does this. Impact: the push would run without a usable key. Fix if it ever matters: ArgumentException.ThrowIfNullOrWhiteSpace. Recurrence: that guard. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer summary

Round 2 reviewed fix commit c74ec23 at branch tip e90b0bc. The three open findings from round 1 are fixed, and I found nothing new, so no finding is open.

- M1 (bug), fixed: two new tests run the built push and delete commands against a stand-in dotnet script. The script exits non-zero unless the child process sees the exact key values, so a dropped or misspelled variable now fails a test.
- M2 (suggestion), fixed: telemetry.md and dot-net.md now describe the dotnet.build event, the skipped query-only MSBuild calls, and that a second command clears the span tags. The text matches the code.
- M3 (nit), fixed: both Design regions now record the decisions.
- M4 (nit), still wontfix: an empty API key sets an empty variable. This is a constructed trigger, and round 1 found no org caller that passes a blank key.

The disposition is accepted-exceptions because of M4. The implementer's restatement matches the task, so there is no misread to record.

I ran no build, tests or audit. I relied on the implementer's record for fix pass 2: the build was clean, the NuGet test file passed all 18 tests on Linux, and the audit passed 44 checks. The Windows branch of the stand-in script has no recorded run.

Follow-up outside this repo: timewarp-ganda must drop its own `--` in test-coverage-session.cs when it takes this package. work.md already says so. I added the round 2 disposition to Results in work.md and left it unstaged.
