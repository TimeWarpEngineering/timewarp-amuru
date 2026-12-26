## Goal (implementer restatement)

JSON-RPC: let the client own its requests and make shutdown safe
A blocked write can stop the read loop or leave the child process running after the client is closed.
- **RR-jsonrpc-10:** Remove the `Release` signal by letting the client own its entry. The client creates the `JsonRpcInFlight` and `Send` carries it. The effects that complete, time out, or fail an entry also remove it, and the client keeps its own reference to the payload. The map then holds pending requests only, and a plain dictionary used by the pump is enough.
- **RR-jsonrpc-02:** `DisposeAsync` leaves the child running when a write to it is blocked. Pass `bufferSize: 0` at `:74`. `WriteFrameAsync` already writes whole frames, so the buffer does no work, and disposing an unbuffered stream does not wait for the write. The `FlushAsync` at `:98` can go too. Then make the fallback in `DisposeAsync` a real one: kill the process, not a second `StopAsync` that cannot run.
- **RR-jsonrpc-03:** A blocked write stops the read loop, so client and child can deadlock. Keep the one activity, but run a write loop and a read loop inside it and await both. The "one Do per state" rule in the Design still holds. This also removes the `Task.WhenAny` bookkeeping.
- **RR-jsonrpc-04:** Shutdown reaches only the direct child and can wait on stderr without a limit. One `EndChildAsync(grace)` used by both paths: signal, wait for the grace period, then `TryKill()` (the tree kill already in this file, `:342`). Put the same 2-second cap on the stderr wait that `RememberExitStatusAsync` already has.
- **RR-jsonrpc-07:** An observer that throws `OperationCanceledException` stops the stderr drain. Remove the `when` filter at `:195`. The observer is the only code inside that `try`.
- **RR-core-03:** `AsJsonRpcClient` skips path overrides, strict mocks, and the `.cs` host rewrite. Move executable resolution (override, `.cs` handling) out of `CommandExtensions.Run` into one function that returns the resolved executable and arguments, and call it from both launch paths. Under a strict mock, make `AsJsonRpcClient` or its start throw, as `Pipe` does.
- RR-jsonrpc-02, RR-jsonrpc-03 and RR-jsonrpc-04 were read in the code and never run. Write the failing test first. If a test passes without a change, record that and close the finding.

## Session

2026-12-26. Checked task 173 decisions, T25 and the six findings against the post-196 code. Server refusals now need to share the outbound queue.

Before production edits, `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs` reproduced all three findings. RR-jsonrpc-02 left ExitStatus null, RR-jsonrpc-03 timed out on wait-for-write, and RR-jsonrpc-04 exceeded four seconds waiting on inherited stderr. The closed-stdout fixture now ignores SIGTERM so it exercises escalation after grace.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:25:28Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session e005b7cc-1b62-4260-9fa6-78b1c40181a5, max-turns 120, artifacts verdict.json — 2026-12-26T06:28:41Z

Round 1 fixes — Updated the how-to for shutdown and strict mocks (M1), checked both ordinary command paths (M2), and corrected the ResolveCommand design notes (M3).
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:31:00Z

## Results

The JSON-RPC client retains each request while the pump tracks only pending ids. Independent read and write loops keep responses moving during blocked writes. Shutdown uses unbuffered stdin, a shared grace period and tree kill, and a bounded stderr wait. Observer cancellation no longer stops stderr draining. JSON-RPC launches share command overrides and script handling with ordinary commands and reject strict mock execution.

Review disposition: clean after two rounds with one general reviewer (effort 2, then 1). Two suggestions (M1, M2) and one nit (M3) were raised and all three are fixed. None are open or wontfix. The framework is `review/review-framework.md` and the last merged findings are `review/round-2/merged.md`.

### How to validate

The walk reserves the full suite for PR CI. The fix pass ran the two ordinary command tests below sequentially because this dev CLI has no test files parameter. The JSON-RPC results are from the implementation pass.

Smoke — Run the following gates in order. The Python fixture exercises a 1 MiB blocked write, inherited stderr and a child ignoring SIGTERM.

Expect — Responses arrive during blocked writes, disposal records child exit and returns within bounds, and completed entries leave the map without losing payloads. Ordinary commands pass arguments unchanged to `argv-echo.cs` and use the configured executable path.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs` passed 25 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.cs` passed 28 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.guard.cs` passed 14 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.start-async.cs` passed 3 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-arguments.round-trip.cs` passed 4 tests including 100 randomized iterations.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/configuration/cli-configuration.set-command-path.cs` passed 5 tests.
- `ganda repo audit --fix` passed with 44 checks, zero failures and one warning about the live task 198 worktree being off origin-home.

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
