# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 05a5586b7f52fc991ca7504bc3675b9d717e98ec..e90b0bc24668f9b68f143ad820911d2a5a92b900
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs:233

Violation in round 1: no test showed that the API keys reach the child process. Fixed in c74ec23. Push_Should_PassBothKeysToChild and Delete_Should_PassApiKeyToChild run the built command against a stand-in dotnet set through CliConfiguration.SetCommandPath. The script exits non-zero unless NUGET_API_KEY, and for push NUGET_SYMBOL_API_KEY, hold the exact values, and the test asserts exit code 0 and the output 'matched'. The path override and temp folder are cleaned up in a finally block. The ShouldNotContain checks remain, and a Design line explains why they are not vacuous.

### M2 — Severity: suggestion — Status: fixed

- Location: tools/dev-cli/telemetry.md:9

Opportunity in round 1: the telemetry docs did not mention the dotnet.build event or the cleared span tags. Fixed in c74ec23. telemetry.md now describes one event per build, publish, pack, test or MSBuild command, the skipped property and item queries, and that a second event clears all three span tags. It lists msbuild as a build.command value. dot-net.md:75 describes the event and when the span keeps its tags. Both match DotNetBuildTelemetry.Tag and its five callers.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.ms-build.cs:12

Opportunity in round 1: two decisions were missing from the Design regions. Fixed in c74ec23. dot-net.ms-build.cs:12 records that property and item queries alone skip telemetry while targets, target results and restore still execute work. dot-net.nu-get.cs:6 records that the keys go through the child environment so they stay out of process listings.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.nu-get.cs:162

Violation, constructed. An empty, whitespace or null key is no longer ignored. WithApiKey always sets the variable, so an empty string hides an inherited NUGET_API_KEY and null removes it. The same applies to :168 and :326. Trigger (constructed): a caller passes a blank key and relies on the inherited variable. Round 1 found no org caller that does this. Impact: the push would run without a usable key. Fix if it ever matters: ArgumentException.ThrowIfNullOrWhiteSpace. Recurrence: that guard. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the delta since round 1 (05a5586..e90b0bc; the only product, test and doc changes are in c74ec23) and checked it against the product change in 82276f3. The new tests exercise the real path from WithApiKey and WithSymbolApiKey through CommandOptions and Shell.Run to a child process, and they fail if a variable is dropped or renamed. The stand-in distinguishes push from delete by the second argument, which matches the emitted command. The process-wide path override is cleared in a finally block. The documentation statements match DotNetBuildTelemetry.Tag, the MSBuild query check and the five callers. The new Design lines are accurate. The recorded results for fix pass 2 cover the change: build, the NuGet test file at 18 tests on Linux, and the audit. The Windows branch of the stand-in script was read but has no recorded run. The implementer restatement matches the task. No new findings. M1, M2 and M3 are fixed, and M4 stays wontfix.
