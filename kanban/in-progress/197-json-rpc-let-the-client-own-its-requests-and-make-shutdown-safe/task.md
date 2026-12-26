# JSON-RPC: let the client own its requests and make shutdown safe

## Description

A blocked write can stop the read loop or leave the child process running after the client is closed.

## Depends on

- 196

## Checklist

- [x] **RR-jsonrpc-10:** Remove the `Release` signal by letting the client own its entry. The client creates the `JsonRpcInFlight` and `Send` carries it. The effects that complete, time out, or fail an entry also remove it, and the client keeps its own reference to the payload. The map then holds pending requests only, and a plain dictionary used by the pump is enough.
- [x] **RR-jsonrpc-02:** `DisposeAsync` leaves the child running when a write to it is blocked. Pass `bufferSize: 0` at `:74`. `WriteFrameAsync` already writes whole frames, so the buffer does no work, and disposing an unbuffered stream does not wait for the write. The `FlushAsync` at `:98` can go too. Then make the fallback in `DisposeAsync` a real one: kill the process, not a second `StopAsync` that cannot run.
- [x] **RR-jsonrpc-03:** A blocked write stops the read loop, so client and child can deadlock. Keep the one activity, but run a write loop and a read loop inside it and await both. The "one Do per state" rule in the Design still holds. This also removes the `Task.WhenAny` bookkeeping.
- [x] **RR-jsonrpc-04:** Shutdown reaches only the direct child and can wait on stderr without a limit. One `EndChildAsync(grace)` used by both paths: signal, wait for the grace period, then `TryKill()` (the tree kill already in this file, `:342`). Put the same 2-second cap on the stderr wait that `RememberExitStatusAsync` already has.
- [x] **RR-jsonrpc-07:** An observer that throws `OperationCanceledException` stops the stderr drain. Remove the `when` filter at `:195`. The observer is the only code inside that `try`.
- [x] **RR-core-03:** `AsJsonRpcClient` skips path overrides, strict mocks, and the `.cs` host rewrite. Move executable resolution (override, `.cs` handling) out of `CommandExtensions.Run` into one function that returns the resolved executable and arguments, and call it from both launch paths. Under a strict mock, make `AsJsonRpcClient` or its start throw, as `Pipe` does.

## Constraints

- RR-jsonrpc-02, RR-jsonrpc-03 and RR-jsonrpc-04 were read in the code and never run. Write the failing test first. If a test passes without a change, record that and close the finding.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T25 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T25 in `repo-review/recommendations.md`, and RR-jsonrpc-10, RR-jsonrpc-02, RR-jsonrpc-03, RR-jsonrpc-04, RR-jsonrpc-07, RR-core-03 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
