## Session

2026-12-26 · Implementer · Task 191
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T07:19:21Z
- Review oracle: round 1, effort 3, roster general, reviewed 3397c132. Four findings open (M1 bug, M2 to M4 suggestions). Disposition waits for the fix pass.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 623e4b3c-a1ca-416c-8afe-ac954218e7df, max-turns 200, artifacts verdict.json — 2026-12-26T07:23:11Z
- Fix pass 2 addressed the four findings from round 1.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T07:37:12Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T07:40:56Z
- Conflict: verify found origin/master (671ac1d88) conflicting in source/timewarp-amuru-tools/public-api/PublicAPI.Unshipped.txt, source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T07:37:16Z

## Goal (implementer restatement)

Write the execution methods, timeout and standard input once for all builders
- **RR-core-12:** Write the execution methods, timeout, grace period, standard input and validation once for every builder. See the constraint on how.
- First prove the approach: call both paths below from the released packages against the new build.
- Count the forwarding methods before and after.
- The tests run on released `TimeWarp.Jaribu` and `TimeWarp.Nuru` packages, compiled against an earlier Amuru. Jaribu calls `CaptureAsync` on `DotNet.Builder()` and Nuru calls it on `Shell.Builder()`. With extension members alone, those packages would not find the methods at run time.
- The review recommends a shared base class, as `GhCommandBuilder` has. The other way is extension members with the instance methods kept on `ShellBuilder` and `DotNetBuilder`.

## Review

- Round 1: Blocked — open M1, M2, M3, M4
- Round 2: Done
## Notes

Read task 173's decisions, T19, disposition and RR-core-12. Tasks 185–188 are done. At cab481f8 the Tools count for `return await Build().XAsync(cancellationToken)` was 126 (24 each for Run, Capture, Passthrough and TtyPassthrough, 23 Select, 7 RunAndCapture). Afterward it is zero. The six modes now have six shared implementations in core, alongside four streaming methods. Gh's four separate tracing wrappers were outside this count. Fzf still translates selection into FzfSelection.

Before converting other builders, moved CaptureAsync to an instance base on ShellBuilder and DotNetBuilder. A temporary net11.0 console referenced both local projects and the released Jaribu 1.0.0-beta.27 and Nuru 4.0.0-beta.31 packages. Both probes passed on the prototype and on the final build. The final probe also reflected over both assemblies. All 39 public concrete types with a parameterless Build returning CommandResult implement ICommandBuilder of their own type and inherit CaptureAsync from CommandBuilder. The checked-in test uses generic calls across the four families so the trimmed test build needs no dynamic type discovery.

## Results

All command builders now share execution, streaming, validation, timeouts, grace periods and text input. Nested dotnet verbs inherit their group's configuration. Gh keeps a span around each execution, including streaming. Fzf keeps its typed selection result and appends FromInput lines to configured text. The change removes 126 direct Tools forwarders and preserves the released Jaribu and Nuru calls to CaptureAsync.

### Round 1 disposition

- M1 fixed. Fzf inserts a missing newline before the first appended item. The regression starts with unterminated text.
- M2 fixed. The dotnet and gh references, execution guide, README and tw-amuru skill describe the shared APIs and distinguish the NuGet flag from the process timeout.
- M3 addressed with the affected files below. The walk reserves the full suite for PR CI.
- M4 fixed. Stream setup failures record an error. Breaking after the first line records elapsed time on one span without reporting an exit code.

### Review disposition

- Outcome: clean. Two rounds, effort 3, roster general. Round 2 reviewed 4324facf.
- Final counts: 1 bug and 3 suggestions fixed, 0 open, 0 wontfix. Round 2 raised no new findings.
- The full suite has not run on this branch. Pull request CI runs it.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.

### How to validate

- Smoke — `./bin/dev build` passed with zero errors and warnings. Expect both packages to build.
- Smoke — In a console with the references above, prepend two executable fixtures to PATH. Invoke the released private static methods via reflection. Call RunfileCoverage.BuildFileBasedLaunchAsync with probe.cs, a temporary source root, null entry file, temporary working directory, null terminal and CancellationToken.None. Expect the dotnet fixture to record `build probe.cs --artifacts-path ...` before intentionally exiting 1. Call ReplConsoleReader.GetLinuxClipboardAsync with no arguments. Expect the pwsh fixture's sentinel text. Both passed without MissingMethodException.
- Smoke — Run each command below sequentially. This dev CLI has no test files parameter. Expect separate fzf lines, one span per gh execution, and unchanged shell and dotnet behavior.

- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-builder.cs` passed 4/4.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.telemetry.cs` passed 16/16.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.arguments.cs` passed 18/18.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.typed-results.cs` passed 8/8.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs` passed 8/8.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.cancellation.cs` passed 8/8.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.capture-async-errors.cs` passed 9/9.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.capture-async.cs` passed 12/12.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.configuration.cs` passed 7/7.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.passthrough-async.cs` passed 5/5.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.pipe.cs` passed 14/14.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.run-and-capture-async.cs` passed 3/3.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.run-async.cs` passed 1/1.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.select-async.cs` passed 5/5.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.standard-input-file.cs` passed 9/9.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.standard-output-tee.cs` passed 13/13.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.stream-async.cs` passed 4/4.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.to-command-string.cs` passed 6/6.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.trace-context.cs` passed 11/11.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.tty-passthrough-async.cs` passed 11/11.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-arguments.round-trip.cs` passed 4/4.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-timeout.cs` passed 16/16.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-timeout.descendants.cs` passed 3/3.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-timeout.modes.cs` passed 14/14.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.add-package.cs` passed 8/8.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.build-telemetry.cs` passed 16/16.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.build.cs` passed 14/14.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.clean.cs` passed 7/7.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.cli-smoke.cs` passed 12/12.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.dev-certs.cs` passed 12/12.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.format.cs` passed 7/7.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.ms-build.cs` passed 15/15.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.new.cs` passed 7/7.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs` passed 6/6.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.pack.cs` passed 10/10.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.publish.cs` passed 10/10.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.restore.cs` passed 6/6.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.run.cs` passed 13/13.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.standard-input.cs` passed 6/6.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.test.cs` passed 16/16.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.timeout.cs` passed 2/2.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.tool.cs` passed 17/17.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.user-secrets.cs` passed 5/5.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.validation.cs` passed 8/8.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/fzf-command/fzf-builder.from-input.cs` passed 4/4.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/fzf-command/fzf-builder.select-async.cs` passed 4/4.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/fzf-command/fzf-builder.validation.cs` passed 1/1.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/fzf-command/fzf-builder.with-field.cs` passed 1/1.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/fzf-command/fzf-builder.with-layout.cs` passed 1/1.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/fzf-command/fzf-builder.with-preview.cs` passed 1/1.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/direct.replace-in-files.cs` passed 23/23. Expect temporary directories to be cleaned up even on failure.
- The first audit found that task 200 had removed the 533-line exception on origin/master. Shared temporary-directory cleanup brings this branch’s test to 491 lines and removes the same exception. The rebuild passed with zero warnings and errors.
- Smoke — `ganda repo audit --fix` passed all 45 checks with zero warnings. Expect exit 0.

### Merge verification

Merged origin/master at 6eb6e80d into task 191. Both unshipped API files contain the union of the two branches' entries. The literal replacement test keeps the new dollar-sign assertions and shared directory cleanup.

Smoke — Build both packages, then run the following files sequentially. Expect the API analyzers to accept both manifests, builder execution and Gh spans to work, and replacement text to retain literal dollar signs.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-builder.cs` passed 4/4.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.telemetry.cs` passed 16/16.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.arguments.cs` passed 16/16.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.typed-results.cs` passed 2/2.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/direct.replace-in-files.cs` passed 22/22.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/direct.select-string.cs` passed 12/12.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 20/20.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.
