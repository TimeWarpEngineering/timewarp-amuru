# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 0ef9686e950d3a426a80aabeb2124c73c29d1575..05a5586b7f52fc991ca7504bc3675b9d717e98ec
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs:244

Violation. No test shows that the API keys reach the child process. The old assertion ShouldContain(PushApiKey) proved that Build() had received the key, and the Design note explained it as keeping the guard non-vacuous. This change deletes that note and flips the assertion to ShouldNotContain, and nothing replaces the positive proof. Trigger (produced by any later edit or merge slip): remove the WithEnvironmentVariable call from WithApiKey, or misspell NUGET_API_KEY, at dot-net.nu-get.cs:162, :168 or :326. Every test in the file still passes. Impact: a push or delete runs without a key, which is the failure the task Constraints warn about. It would first show up in a release workflow, and most org repos release through WithApiKey. Fix: add a test for push (both variables) and one for delete that runs the built command against a stand-in dotnet and asserts the child saw the exact values. CliConfiguration.SetCommandPath("dotnet", <temp script that prints the variables>) with CliConfiguration.Reset() in a finally block does this without a feed. Keep the ShouldNotContain checks and restore a Design line saying why the guard is not vacuous. Recurrence: that test.

### M2 — Severity: suggestion — Status: open

- Location: tools/dev-cli/telemetry.md:9

Opportunity, documentation drift. telemetry.md still says Amuru adds three tags to the command span. It does not mention the new dotnet.build event, or that the second command removes all three span tags. dot-net.md:75 also says only that the builder tags the current span. Trigger (produced): this repo's verify-samples command calls DotNet.Build once per sample in one command span (tools/dev-cli/endpoints/verify-samples-command.cs:60), so with two or more samples that span now ends with no build.* tags. The timewarp-state verify-samples command (build, publish, pack, build) behaves the same way. Impact: someone filtering spans on build.command finds nothing for these commands, and no document says to look at the events instead. Fix: in telemetry.md, state that each command adds a dotnet.build event carrying the three values and that the span tags exist only when the span ran one command. Add msbuild to the build.command values and note that property and item queries are skipped. Give dot-net.md one sentence on the event. Recurrence: none needed beyond the existing telemetry tests.

### M3 — Severity: nit — Status: open

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.ms-build.cs:12

Opportunity. The Design regions do not record two decisions made here. dot-net.ms-build.cs:12-13 still says telemetry is the same call dotnet build makes, but Build() now skips it when the command only reads properties or items. The reason that targets, target results and restore still count (they execute work) is only in work.md. The Design region in dot-net.nu-get.cs says nothing about why the keys go through NUGET_API_KEY and NUGET_SYMBOL_API_KEY rather than --api-key. Trigger (produced): a later reader of either file, for example the planned T20 rewrite that turns builder options into one argument list. Impact: that rewrite could put the key back on the command line or tag queries again without contradicting any stated intent. Fix: add one Design line to each file. Recurrence: the command-string tests already guard the key, and the Design line carries the reason.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.nu-get.cs:162

Violation, constructed. An empty, whitespace or null key is no longer ignored. The old Build() skipped --api-key for a blank value. WithApiKey now always sets the variable, so an empty string hides an inherited NUGET_API_KEY and null removes it. The same applies to :168 and :326. Trigger (constructed): a caller passes a blank key and relies on the inherited variable. The org callers whose key handling I read (this repo, timewarp-contracts, heroicons, flexbox, pele, terminal, state, ganda and nuru) check for a blank key first or resolve the variable themselves, and I found no caller that passes one. Impact: the push would run without a usable key. Fix if it ever matters: reject a blank key with ArgumentException.ThrowIfNullOrWhiteSpace. Recurrence: that guard. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer notes

I read the full diff against master, the touched builders, CommandOptions, the changed tests, the kitchen record, and the task 173 disposition and boundary notes. I also searched the org master checkouts for callers.

RR-dotnet-03: Tool().Run() emits `--` only when there are arguments, and the test expects the new form. The only org caller I found that passes its own `--` is timewarp-ganda test-coverage-session.cs:97, and work.md records that it must drop it.

RR-dotnet-07: each command adds one dotnet.build event with the three values, and the second command clears the span tags. Property and item queries are skipped unless a target, a target result or restore is requested, which is a sound reading of 'only query'. Recording still happens in Build(), as before. The org callers I read that print the command string reuse one CommandResult, so they do not record a command twice.

RR-dotnet-04: WithForce, WithNoDependencies and WithNoLogo are gone from DotNet.Run() along with their fields, docs and tests, and the removals are listed in PublicAPI.Unshipped.txt. The same methods on other builders are correctly untouched.

RR-dotnet-08: the keys are set on the child environment and no longer appear in the arguments. The pinned SDK 11.0.101 help, which I ran, confirms both variables. That is one of the proofs the task Constraints accept.

The recorded Results cover the build, four focused test files and the audit. The dot-net.ms-build.cs test file is not in that record although its builder changed. The query and target cases are covered in the build-telemetry tests, and CI runs the rest, so I raise no finding on it.

Conclusion: the code is correct for the cases the org produces. The open items are missing proof that the keys are delivered (M1), telemetry documentation drift (M2) and Design regions (M3).
