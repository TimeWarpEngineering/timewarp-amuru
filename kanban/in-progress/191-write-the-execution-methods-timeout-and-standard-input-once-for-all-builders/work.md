## Session

2026-12-26 · Implementer · Task 191
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T07:19:21Z
- Review oracle: round 1, effort 3, roster general, reviewed 3397c132. Four findings open (M1 bug, M2 to M4 suggestions). Disposition waits for the fix pass.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 623e4b3c-a1ca-416c-8afe-ac954218e7df, max-turns 200, artifacts verdict.json — 2026-12-26T07:23:11Z

## Goal (implementer restatement)

Write the execution methods, timeout and standard input once for all builders
- **RR-core-12:** Write the execution methods, timeout, grace period, standard input and validation once for every builder. See the constraint on how.
- First prove the approach: call both paths below from the released packages against the new build.
- Count the forwarding methods before and after.
- The tests run on released `TimeWarp.Jaribu` and `TimeWarp.Nuru` packages, compiled against an earlier Amuru. Jaribu calls `CaptureAsync` on `DotNet.Builder()` and Nuru calls it on `Shell.Builder()`. With extension members alone, those packages would not find the methods at run time.
- The review recommends a shared base class, as `GhCommandBuilder` has. The other way is extension members with the instance methods kept on `ShellBuilder` and `DotNetBuilder`.

## Review

- Round 1: Blocked — open M1, M2, M3, M4

## Notes

Read task 173's decisions, T19, disposition and RR-core-12. Tasks 185–188 are done. At cab481f8 the Tools count for `return await Build().XAsync(cancellationToken)` was 126 (24 each for Run, Capture, Passthrough and TtyPassthrough, 23 Select, 7 RunAndCapture). Afterward it is zero. The six modes now have six shared implementations in core, alongside four streaming methods. Gh's four separate tracing wrappers were outside this count. Fzf still translates selection into FzfSelection.

Before converting other builders, moved CaptureAsync to an instance base on ShellBuilder and DotNetBuilder. A temporary net11.0 console referenced both local projects and the released Jaribu 1.0.0-beta.27 and Nuru 4.0.0-beta.31 packages. Both probes passed on the prototype and on the final build. The final probe also reflected over both assemblies. All 39 public concrete types with a parameterless Build returning CommandResult implement ICommandBuilder of their own type and inherit CaptureAsync from CommandBuilder. The checked-in test uses generic calls across the four families so the trimmed test build needs no dynamic type discovery.

## Results

All command builders now share execution, streaming, validation, timeouts, grace periods and text input. Nested dotnet verbs inherit their group's configuration. Gh keeps a span around each execution, including streaming. Fzf keeps its typed selection result and appends FromInput lines to configured text. The change removes 126 direct Tools forwarders and preserves the released Jaribu and Nuru calls to CaptureAsync.

### How to validate

- Smoke — `./bin/dev build` passed with zero errors and warnings. Expect both packages to build.
- Smoke — `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-builder.cs` passed 4/4. Expect shared execution, child input snapshots, distinct NuGet and process timeouts, and typed fzf selection.
- Smoke — `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.telemetry.cs` passed 15/15. Expect one span with the exit code for streamed output and no payload in tags.
- Smoke — In a console with the references above, prepend two executable fixtures to PATH. Invoke the released private static methods via reflection. Call RunfileCoverage.BuildFileBasedLaunchAsync with probe.cs, a temporary source root, null entry file, temporary working directory, null terminal and CancellationToken.None. Expect the dotnet fixture to record `build probe.cs --artifacts-path ...` before intentionally exiting 1. Call ReplConsoleReader.GetLinuxClipboardAsync with no arguments. Expect the pwsh fixture's sentinel text. Both passed without MissingMethodException.
- Smoke — `ganda repo audit --fix` passed 44 checks with zero failures and one non-blocking advisory. Expect exit 0.
