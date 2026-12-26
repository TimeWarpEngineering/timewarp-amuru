# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 0ef9686e950d3a426a80aabeb2124c73c29d1575..05a5586b7f52fc991ca7504bc3675b9d717e98ec
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 1 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs:244

Violation. No test shows that the API keys reach the child process. The old assertion ShouldContain(PushApiKey) proved that Build() had received the key, and the Design note explained it as keeping the guard non-vacuous. This change deletes that note and flips the assertion to ShouldNotContain, and nothing replaces the positive proof. Trigger (produced by any later edit or merge slip): remove the WithEnvironmentVariable call from WithApiKey, or misspell NUGET_API_KEY, at dot-net.nu-get.cs:162, :168 or :326. Every test in the file still passes. Impact: a push or delete runs without a key, which is the failure the task Constraints warn about. It would first show up in a release workflow, and most org repos release through WithApiKey. Fix: add a test for push (both variables) and one for delete that runs the built command against a stand-in dotnet and asserts the child saw the exact values. CliConfiguration.SetCommandPath("dotnet", <temp script that prints the variables>) with CliConfiguration.Reset() in a finally block does this without a feed. Keep the ShouldNotContain checks and restore a Design line saying why the guard is not vacuous. Recurrence: that test.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: tools/dev-cli/telemetry.md:9

Opportunity, documentation drift. telemetry.md still says Amuru adds three tags to the command span. It does not mention the new dotnet.build event, or that the second command removes all three span tags. dot-net.md:75 also says only that the builder tags the current span. Trigger (produced): this repo's verify-samples command calls DotNet.Build once per sample in one command span (tools/dev-cli/endpoints/verify-samples-command.cs:60), so with two or more samples that span now ends with no build.* tags. The timewarp-state verify-samples command (build, publish, pack, build) behaves the same way. Impact: someone filtering spans on build.command finds nothing for these commands, and no document says to look at the events instead. Fix: in telemetry.md, state that each command adds a dotnet.build event carrying the three values and that the span tags exist only when the span ran one command. Add msbuild to the build.command values and note that property and item queries are skipped. Give dot-net.md one sentence on the event. Recurrence: none needed beyond the existing telemetry tests.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.ms-build.cs:12

Opportunity. The Design regions do not record two decisions made here. dot-net.ms-build.cs:12-13 still says telemetry is the same call dotnet build makes, but Build() now skips it when the command only reads properties or items. The reason that targets, target results and restore still count (they execute work) is only in work.md. The Design region in dot-net.nu-get.cs says nothing about why the keys go through NUGET_API_KEY and NUGET_SYMBOL_API_KEY rather than --api-key. Trigger (produced): a later reader of either file, for example the planned T20 rewrite that turns builder options into one argument list. Impact: that rewrite could put the key back on the command line or tag queries again without contradicting any stated intent. Fix: add one Design line to each file. Recurrence: the command-string tests already guard the key, and the Design line carries the reason.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.nu-get.cs:162

Violation, constructed. An empty, whitespace or null key is no longer ignored. The old Build() skipped --api-key for a blank value. WithApiKey now always sets the variable, so an empty string hides an inherited NUGET_API_KEY and null removes it. The same applies to :168 and :326. Trigger (constructed): a caller passes a blank key and relies on the inherited variable. The org callers whose key handling I read (this repo, timewarp-contracts, heroicons, flexbox, pele, terminal, state, ganda and nuru) check for a blank key first or resolve the variable themselves, and I found no caller that passes one. Impact: the push would run without a usable key. Fix if it ever matters: reject a blank key with ArgumentException.ThrowIfNullOrWhiteSpace. Recurrence: that guard. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer summary

I reviewed commit 05a5586 against the task, the implementer restatement and the RR-dotnet-03/04/07/08 findings from task 173. The product code does what all four checklist items ask, and the restatement matches the task, so there is no misread to record.

A fix pass is needed for three open findings:
- **M1 (bug):** the rewritten NuGet tests only check that the keys are absent from the command string. No test shows the keys reach the child process, so a dropped key would pass every test and only fail at a release push.
- **M2 (suggestion):** the telemetry docs do not mention the new per-command event, or that the span tags are removed once a second command runs.
- **M3 (nit):** two Design regions do not record the new decisions.

M4 is a constructed nit, recorded once as wontfix: an empty API key now sets an empty variable instead of being ignored.

I ran no build, tests or audit. I ran `dotnet nuget push --help` and `dotnet nuget delete --help` on the pinned SDK 11.0.101. Both say NUGET_API_KEY is read when the key option is omitted, and push also reads NUGET_SYMBOL_API_KEY. I contacted no feed.

Follow-up outside this repo: timewarp-ganda must drop its own `--` in test-coverage-session.cs when it takes this package. work.md already says so. I added a Review note under Results in work.md and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
