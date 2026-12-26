## Session

2026-12-26. Verified task 173 decisions, T4, disposition and boundary findings against the claimed source.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:22:01Z

## Goal (implementer restatement)

Check the cancellation token before every launch
A command whose token is already cancelled still starts, so a `git push` can take effect after it was cancelled. A selection that never started also looks the same as an empty one.
- **RR-core-02:** Call `cancellationToken.ThrowIfCancellationRequested()` once after the null-command check, before mock matching, on all three launch paths. Do the same as the first line of `JsonRpcClientBuilder.StartAsync`, before `Started` is set.
- **RR-core-04:** Record `CommandOutput.Empty(NeverRanExitCode)` with `Remember` in the catch. Keep the empty return value: task 111-001 chose it on purpose.
- **RR-core-01:** Call the same non-zero check from `CompleteMock` for every mode except TTY, using the existing `throwOnStrictTimeout` argument (rename it to cover both).

## Results

Commands now reject an already-cancelled token before matching mocks or launching a process. A cancelled JSON-RPC start leaves the builder available for retry. SelectAsync still returns an empty string on a failed start and now records NeverRanExitCode. Strict validation rejects non-zero mock exits while TTY continues to report the exit code.

### How to validate

Smoke — Run the four standalone test files below in sequence. The dev CLI has no files parameter for test.

Expect — Pre-cancelled calls throw without recording a mock call or attempting a missing executable. A JSON-RPC retry succeeds. A missing selector records -1. A strict mock exit of 7 throws except in TTY mode.

- `./bin/dev build` passed with zero warnings and errors after removing two empty regions to meet TWA0038.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.cancellation.cs` passed 8 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-mock.cs` passed 21 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.select-async.cs` passed 5 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs` passed 21 tests.
- `ganda repo audit --fix` passed 44 checks with zero failures and one warning about the live task 184 walk.
