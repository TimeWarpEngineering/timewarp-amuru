## Session

2026-12-26 · Task 180 implementation
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:22:08Z

## Goal (implementer restatement)

Fix the arguments, telemetry and API keys of the DotNet builders in use
- **RR-dotnet-03:** `Tool().Run()` loses a tool's `-h` or `--help`. Emit `--` before the tool's arguments when there are any, as `DotNet.Run()` does. ganda then drops its own.
- **RR-dotnet-07:** The `build.*` tags describe only the last of several commands. Add one `ActivityEvent` per command that carries the three values, and keep the tags for commands that run one builder. This needs no `ActivitySource`, which the Design rules out. Skip msbuild calls that only query.
- **RR-dotnet-04:** Three `Run` options are passed to the program instead of to `dotnet run`. Delete all three methods. A method that is documented to send a stray argument has no correct use.
- **RR-dotnet-08:** Pass NuGet API keys through the environment, not the command line. The pinned SDK's help says push and delete read `NUGET_API_KEY`, and push also reads `NUGET_SYMBOL_API_KEY`. Have `WithApiKey` and `WithSymbolApiKey` set those variables on the child process. Callers need no change.

## Notes

- When timewarp-ganda adopts this package, remove its explicit `--` from `tools/dev-cli/endpoints/test-coverage-session.cs` or the tool will receive a second separator.
- Checked task 173 decisions, T6, disposition and boundary findings against the current builders. SDK 11.0.101 resolves under global.json. Both `dotnet nuget push --help` and `dotnet nuget delete --help` say that omitting `--api-key` reads `NUGET_API_KEY`. Push also reads `NUGET_SYMBOL_API_KEY` when `--symbol-api-key` is omitted. No feed was contacted for this check.
- Events are recorded at Build(), matching the existing tag timing. MSBuild target results require target execution. Only property and item queries without targets, target results or restore skip telemetry.

## Results

Tool runs separate tool arguments from SDK options. DotNet.Run removes WithForce, WithNoDependencies and WithNoLogo because they sent stray arguments to programs. Build commands each add an event to the current activity and keep span tags only for a single command. NuGet push and delete pass keys in the child environment so they stay out of command strings.

### How to validate

- Smoke with `dotnet tool run amuru-180-missing -- --help`. Expect a missing-tool diagnostic. Observed “Cannot find a tool” on SDK 11.0.101.
- Expect the focused tests to preserve both publish and build events, skip query-only MSBuild, separate tool arguments and omit keys from command strings.
- `./bin/dev build` passed with zero warnings and errors after correcting a TWA0023 local name.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.build-telemetry.cs` passed all 16 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.tool.cs` passed all 28 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.run.cs` passed all 13 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs` passed all 16 tests.
- `ganda repo audit --fix` passed 44 checks with zero failures and one notice for the live task 184 worktree.
