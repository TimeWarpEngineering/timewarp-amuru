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

Before production edits, 🧪 Testing SendAsync_Given_...

Test: Blocked Write_ Should_ Still End Child
  ✓ PASSED

Test: Blocked Write_ Should_ Still Read Responses
  ✓ PASSED

Test: Inherited Stderr_ Should_ Bound Dispose
  ✓ PASSED

Test: Cancelled Start_ Should_ Leave Builder Available For Retry
  ✓ PASSED

Test: Add_ Should_ Return The Sum
  ✓ PASSED

Test: No Parameters_ Should_ List Tools
  ✓ PASSED

Test: Error Response_ Should_ Expose The Json Rpc Error
  ✓ PASSED

Test: Standard Error_ Should_ Stay Off The Result
  ✓ PASSED

Test: Initialize And Tools List_ Should_ Match The Mcp Shapes
  ✓ PASSED

Test: Concurrent Adds_ Should_ Correlate By Id
  ✓ PASSED

Test: Request Timeout_ Should_ Throw Timeout Exception
  ✓ PASSED

Test: Caller Cancellation_ Should_ Throw Operation Canceled Exception
  ✓ PASSED

Test: Dispose_ Should_ Record Exit Status
  ✓ PASSED

Test: Child Exit_ Should_ Record The Exit Code
  ✓ PASSED

Test: Child Signal_ Should_ Fail The Request
  ✓ PASSED

Test: Missing Executable_ Should_ Throw Json Rpc Exception
  ✓ PASSED

Test: Start Without Serializer_ Should_ Throw Invalid Operation Exception
  ✓ PASSED

Test: Serializer Options_ Should_ Return The Sum
  ✓ PASSED

Test: Missing Serializer Metadata_ Should_ Throw Json Rpc Exception
  ✓ PASSED

Test: Malformed Stdout_ Should_ Fault The Session
  ✓ PASSED

Test: Startup Banner_ Should_ Survive Subsequent Refusals
  ✓ PASSED

Test: Send After Dispose_ Should_ Throw Object Disposed Exception
  ✓ PASSED

Test: Closed Stdout_ Should_ End The Session
  ✓ PASSED

Test: Real Mcp Server_ Should_ Initialize And List Tools
  ✓ PASSED

Test: Configured Standard Input_ Should_ Refuse As Json Rpc Client
  ✓ PASSED

╭─────────────────────────────────────────────────────────────────────┬────────┬──────────┬────────────────────────╮
│ Test                                                                │ Status │ Duration │ Message                │
├─────────────────────────────────────────────────────────────────────┼────────┼──────────┼────────────────────────┤
│ Blocked Write_ Should_ Still End Child                              │ [32m✓ Pass[0m │    1.37s │ Completed successfully │
│ Blocked Write_ Should_ Still Read Responses                         │ [32m✓ Pass[0m │    0.07s │ Completed successfully │
│ Inherited Stderr_ Should_ Bound Dispose                             │ [32m✓ Pass[0m │    2.16s │ Completed successfully │
│ Cancelled Start_ Should_ Leave Builder Available For Retry          │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Add_ Should_ Return The Sum                                         │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ No Parameters_ Should_ List Tools                                   │ [32m✓ Pass[0m │    0.05s │ Completed successfully │
│ Error Response_ Should_ Expose The Json Rpc Error                   │ [32m✓ Pass[0m │    0.05s │ Completed successfully │
│ Standard Error_ Should_ Stay Off The Result                         │ [32m✓ Pass[0m │    0.07s │ Completed successfully │
│ Initialize And Tools List_ Should_ Match The Mcp Shapes             │ [32m✓ Pass[0m │    0.05s │ Completed successfully │
│ Concurrent Adds_ Should_ Correlate By Id                            │ [32m✓ Pass[0m │    0.03s │ Completed successfully │
│ Request Timeout_ Should_ Throw Timeout Exception                    │ [32m✓ Pass[0m │    0.31s │ Completed successfully │
│ Caller Cancellation_ Should_ Throw Operation Canceled Exception     │ [32m✓ Pass[0m │    0.21s │ Completed successfully │
│ Dispose_ Should_ Record Exit Status                                 │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Child Exit_ Should_ Record The Exit Code                            │ [32m✓ Pass[0m │    0.15s │ Completed successfully │
│ Child Signal_ Should_ Fail The Request                              │ [32m✓ Pass[0m │    0.05s │ Completed successfully │
│ Missing Executable_ Should_ Throw Json Rpc Exception                │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Start Without Serializer_ Should_ Throw Invalid Operation Exception │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Serializer Options_ Should_ Return The Sum                          │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ Missing Serializer Metadata_ Should_ Throw Json Rpc Exception       │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Malformed Stdout_ Should_ Fault The Session                         │ [32m✓ Pass[0m │    0.03s │ Completed successfully │
│ Startup Banner_ Should_ Survive Subsequent Refusals                 │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ Send After Dispose_ Should_ Throw Object Disposed Exception         │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Closed Stdout_ Should_ End The Session                              │ [32m✓ Pass[0m │    2.86s │ Completed successfully │
│ Real Mcp Server_ Should_ Initialize And List Tools                  │ [32m✓ Pass[0m │    0.75s │ Completed successfully │
│ Configured Standard Input_ Should_ Refuse As Json Rpc Client        │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
╰─────────────────────────────────────────────────────────────────────┴────────┴──────────┴────────────────────────╯

[1mTotal:[0m 25
[32mPassed:[0m 25 reproduced all three findings. RR-jsonrpc-02 left ExitStatus null, RR-jsonrpc-03 timed out on wait-for-write, and RR-jsonrpc-04 exceeded four seconds waiting on inherited stderr. The closed-stdout fixture now ignores SIGTERM so it exercises escalation after grace.

## Results

The JSON-RPC client retains each request while the pump tracks only pending ids. Independent read and write loops keep responses moving during blocked writes. Shutdown uses unbuffered stdin, a shared grace period and tree kill, and a bounded stderr wait. Observer cancellation no longer stops stderr draining. JSON-RPC launches share command overrides and script handling with ordinary commands and reject strict mock execution.

### How to validate

Smoke — Run the following gates in order. The Python fixture exercises a 1 MiB blocked write, inherited stderr and a child ignoring SIGTERM.

Expect — Responses arrive during blocked writes, disposal records child exit and returns within bounds, and completed entries leave the map without losing payloads.

- Building TimeWarp.Amuru...
  Determining projects to restore...
  All projects are up-to-date for restore.
  timewarp-amuru-analyzers -> /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-amuru/task-197-json-rpc-let-the-client-own-its-requests-and-make/source/timewarp-amuru-analyzers/bin/Release/netstandard2.0/timewarp-amuru-analyzers.dll
  timewarp-amuru -> /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-amuru/task-197-json-rpc-let-the-client-own-its-requests-and-make/source/timewarp-amuru/bin/Release/net11.0/timewarp-amuru.dll
  timewarp-amuru-tools -> /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-amuru/task-197-json-rpc-let-the-client-own-its-requests-and-make/source/timewarp-amuru-tools/bin/Release/net11.0/timewarp-amuru-tools.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.33
✅ Build completed successfully! passed with zero warnings and errors.
- 🧪 Testing SendAsync_Given_...

Test: Blocked Write_ Should_ Still End Child
  ✓ PASSED

Test: Blocked Write_ Should_ Still Read Responses
  ✓ PASSED

Test: Inherited Stderr_ Should_ Bound Dispose
  ✓ PASSED

Test: Cancelled Start_ Should_ Leave Builder Available For Retry
  ✓ PASSED

Test: Add_ Should_ Return The Sum
  ✓ PASSED

Test: No Parameters_ Should_ List Tools
  ✓ PASSED

Test: Error Response_ Should_ Expose The Json Rpc Error
  ✓ PASSED

Test: Standard Error_ Should_ Stay Off The Result
  ✓ PASSED

Test: Initialize And Tools List_ Should_ Match The Mcp Shapes
  ✓ PASSED

Test: Concurrent Adds_ Should_ Correlate By Id
  ✓ PASSED

Test: Request Timeout_ Should_ Throw Timeout Exception
  ✓ PASSED

Test: Caller Cancellation_ Should_ Throw Operation Canceled Exception
  ✓ PASSED

Test: Dispose_ Should_ Record Exit Status
  ✓ PASSED

Test: Child Exit_ Should_ Record The Exit Code
  ✓ PASSED

Test: Child Signal_ Should_ Fail The Request
  ✓ PASSED

Test: Missing Executable_ Should_ Throw Json Rpc Exception
  ✓ PASSED

Test: Start Without Serializer_ Should_ Throw Invalid Operation Exception
  ✓ PASSED

Test: Serializer Options_ Should_ Return The Sum
  ✓ PASSED

Test: Missing Serializer Metadata_ Should_ Throw Json Rpc Exception
  ✓ PASSED

Test: Malformed Stdout_ Should_ Fault The Session
  ✓ PASSED

Test: Startup Banner_ Should_ Survive Subsequent Refusals
  ✓ PASSED

Test: Send After Dispose_ Should_ Throw Object Disposed Exception
  ✓ PASSED

Test: Closed Stdout_ Should_ End The Session
  ✓ PASSED

Test: Real Mcp Server_ Should_ Initialize And List Tools
  ✓ PASSED

Test: Configured Standard Input_ Should_ Refuse As Json Rpc Client
  ✓ PASSED

╭─────────────────────────────────────────────────────────────────────┬────────┬──────────┬────────────────────────╮
│ Test                                                                │ Status │ Duration │ Message                │
├─────────────────────────────────────────────────────────────────────┼────────┼──────────┼────────────────────────┤
│ Blocked Write_ Should_ Still End Child                              │ [32m✓ Pass[0m │    1.13s │ Completed successfully │
│ Blocked Write_ Should_ Still Read Responses                         │ [32m✓ Pass[0m │    0.03s │ Completed successfully │
│ Inherited Stderr_ Should_ Bound Dispose                             │ [32m✓ Pass[0m │    2.15s │ Completed successfully │
│ Cancelled Start_ Should_ Leave Builder Available For Retry          │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Add_ Should_ Return The Sum                                         │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ No Parameters_ Should_ List Tools                                   │ [32m✓ Pass[0m │    0.05s │ Completed successfully │
│ Error Response_ Should_ Expose The Json Rpc Error                   │ [32m✓ Pass[0m │    0.03s │ Completed successfully │
│ Standard Error_ Should_ Stay Off The Result                         │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ Initialize And Tools List_ Should_ Match The Mcp Shapes             │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ Concurrent Adds_ Should_ Correlate By Id                            │ [32m✓ Pass[0m │    0.03s │ Completed successfully │
│ Request Timeout_ Should_ Throw Timeout Exception                    │ [32m✓ Pass[0m │    0.31s │ Completed successfully │
│ Caller Cancellation_ Should_ Throw Operation Canceled Exception     │ [32m✓ Pass[0m │    0.21s │ Completed successfully │
│ Dispose_ Should_ Record Exit Status                                 │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Child Exit_ Should_ Record The Exit Code                            │ [32m✓ Pass[0m │    0.13s │ Completed successfully │
│ Child Signal_ Should_ Fail The Request                              │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ Missing Executable_ Should_ Throw Json Rpc Exception                │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Start Without Serializer_ Should_ Throw Invalid Operation Exception │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Serializer Options_ Should_ Return The Sum                          │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ Missing Serializer Metadata_ Should_ Throw Json Rpc Exception       │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Malformed Stdout_ Should_ Fault The Session                         │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ Startup Banner_ Should_ Survive Subsequent Refusals                 │ [32m✓ Pass[0m │    0.02s │ Completed successfully │
│ Send After Dispose_ Should_ Throw Object Disposed Exception         │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Closed Stdout_ Should_ End The Session                              │ [32m✓ Pass[0m │    2.74s │ Completed successfully │
│ Real Mcp Server_ Should_ Initialize And List Tools                  │ [32m✓ Pass[0m │    0.40s │ Completed successfully │
│ Configured Standard Input_ Should_ Refuse As Json Rpc Client        │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
╰─────────────────────────────────────────────────────────────────────┴────────┴──────────┴────────────────────────╯

[1mTotal:[0m 25
[32mPassed:[0m 25 passed 25 tests.
- 🧪 Testing SendAsync_Given_...

Test: Definition_ Should_ Build
  ✓ PASSED

Test: Frame_ Should_ Be Newline Delimited Json
  ✓ PASSED

Test: Idle_ Start_ Should_ Enter Starting
  ✓ PASSED

Test: Idle_ Illegal Signals_ Should_ Be Refused
  ✓ PASSED

Test: Starting_ Completion_ Should_ Enter Ready Without Host Started
  ✓ PASSED

Test: Starting_ Send_ Should_ Refuse Because The Child Is Not Ready
  ✓ PASSED

Test: Starting_ Second Start_ Should_ Refuse
  ✓ PASSED

Test: Starting_ Child Exited_ Should_ Enter Exited
  ✓ PASSED

Test: Starting_ Other Signals_ Should_ Be Refused
  ✓ PASSED

Test: Ready_ Send_ Should_ Record The Id And Write The Frame
  ✓ PASSED

Test: Ready_ Overlapping Sends_ Should_ Stay Ready
  ✓ PASSED

Test: Ready_ Response_ Should_ Complete The Id
  ✓ PASSED

Test: Ready_ Unknown Response_ Should_ Refuse
  ✓ PASSED

Test: Ready_ Request Timeout_ Should_ Complete The Id And Stay Ready
  ✓ PASSED

Test: Ready_ Unknown Request Timeout_ Should_ Refuse
  ✓ PASSED

Test: Ready_ Child Exited_ Should_ Fail Every In Flight Id
  ✓ PASSED

Test: Ready_ Dispose_ Should_ Enter Stopping And Stop The Seam
  ✓ PASSED

Test: Ready_ Read Exception_ Should_ Fault The Session
  ✓ PASSED

Test: Ready_ Inbound Frame_ Should_ Complete The Id
  ✓ PASSED

Test: Ready_ End Of Stream_ Should_ Fail In Flight Ids
  ✓ PASSED

Test: Ready_ Start_ Should_ Refuse Because Already Running
  ✓ PASSED

Test: Stopping_ Child Exited From Ready Request_ Should_ Fail The Id
  ✓ PASSED

Test: Stopping_ Send_ Should_ Refuse
  ✓ PASSED

Test: Stopping_ Other Signals_ Should_ Be Refused
  ✓ PASSED

Test: Exited_ Send And Start_ Should_ Be Refused
  ✓ PASSED

Test: Exited_ Other Signals_ Should_ Be Refused
  ✓ PASSED

Test: Faulted_ Send And Start_ Should_ Be Refused
  ✓ PASSED

Test: Faulted_ Other Signals_ Should_ Be Refused
  ✓ PASSED

╭────────────────────────────────────────────────────────────────┬────────┬──────────┬────────────────────────╮
│ Test                                                           │ Status │ Duration │ Message                │
├────────────────────────────────────────────────────────────────┼────────┼──────────┼────────────────────────┤
│ Definition_ Should_ Build                                      │ [32m✓ Pass[0m │    0.05s │ Completed successfully │
│ Frame_ Should_ Be Newline Delimited Json                       │ [32m✓ Pass[0m │    0.02s │ Completed successfully │
│ Idle_ Start_ Should_ Enter Starting                            │ [32m✓ Pass[0m │    0.04s │ Completed successfully │
│ Idle_ Illegal Signals_ Should_ Be Refused                      │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Starting_ Completion_ Should_ Enter Ready Without Host Started │ [32m✓ Pass[0m │    0.02s │ Completed successfully │
│ Starting_ Send_ Should_ Refuse Because The Child Is Not Ready  │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Starting_ Second Start_ Should_ Refuse                         │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Starting_ Child Exited_ Should_ Enter Exited                   │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Starting_ Other Signals_ Should_ Be Refused                    │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Ready_ Send_ Should_ Record The Id And Write The Frame         │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Ready_ Overlapping Sends_ Should_ Stay Ready                   │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Ready_ Response_ Should_ Complete The Id                       │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Ready_ Unknown Response_ Should_ Refuse                        │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Ready_ Request Timeout_ Should_ Complete The Id And Stay Ready │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Ready_ Unknown Request Timeout_ Should_ Refuse                 │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Ready_ Child Exited_ Should_ Fail Every In Flight Id           │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Ready_ Dispose_ Should_ Enter Stopping And Stop The Seam       │ [32m✓ Pass[0m │    0.02s │ Completed successfully │
│ Ready_ Read Exception_ Should_ Fault The Session               │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Ready_ Inbound Frame_ Should_ Complete The Id                  │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Ready_ End Of Stream_ Should_ Fail In Flight Ids               │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Ready_ Start_ Should_ Refuse Because Already Running           │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Stopping_ Child Exited From Ready Request_ Should_ Fail The Id │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Stopping_ Send_ Should_ Refuse                                 │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Stopping_ Other Signals_ Should_ Be Refused                    │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Exited_ Send And Start_ Should_ Be Refused                     │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Exited_ Other Signals_ Should_ Be Refused                      │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Faulted_ Send And Start_ Should_ Be Refused                    │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Faulted_ Other Signals_ Should_ Be Refused                     │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
╰────────────────────────────────────────────────────────────────┴────────┴──────────┴────────────────────────╯

[1mTotal:[0m 28
[32mPassed:[0m 28 passed 28 tests.
- 🧪 Testing SendAsync_Given_Guard_...

Test: Ready_ Notify_ Should_ Write A Frame Without An Id
  ✓ PASSED

Test: Notify_ Should_ Be Refused When The Child Is Not Ready Or Has Exited
  ✓ PASSED

Test: Inbound Frame_ Should_ Classify Response Notification And Request
  ✓ PASSED

Test: Duplicate Pending Id_ Should_ Refuse
  ✓ PASSED

Test: Finished Id_ Should_ Allow Reuse
  ✓ PASSED

Test: Next Send_ Should_ Keep An Unread Result
  ✓ PASSED

Test: Stopping_ Should_ Drop A Finished Id
  ✓ PASSED

Test: Faulted_ Should_ Drop The Failed Id
  ✓ PASSED

Test: Exited_ Should_ Drop The Failed Id
  ✓ PASSED

Test: Notification_ Should_ Leave The Pending Id
  ✓ PASSED

Test: Null Id Error_ Should_ Leave The Pending Id
  ✓ PASSED

Test: Server Request_ Should_ Not Complete The Client Id
  ✓ PASSED

Test: Malformed Frame_ Should_ Fault The Session
  ✓ PASSED

Test: Stopping Completion_ Should_ Fail The Pending Id
  ✓ PASSED

╭──────────────────────────────────────────────────────────────────────┬────────┬──────────┬────────────────────────╮
│ Test                                                                 │ Status │ Duration │ Message                │
├──────────────────────────────────────────────────────────────────────┼────────┼──────────┼────────────────────────┤
│ Ready_ Notify_ Should_ Write A Frame Without An Id                   │ [32m✓ Pass[0m │    0.05s │ Completed successfully │
│ Notify_ Should_ Be Refused When The Child Is Not Ready Or Has Exited │ [32m✓ Pass[0m │    0.02s │ Completed successfully │
│ Inbound Frame_ Should_ Classify Response Notification And Request    │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Duplicate Pending Id_ Should_ Refuse                                 │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Finished Id_ Should_ Allow Reuse                                     │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Next Send_ Should_ Keep An Unread Result                             │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Stopping_ Should_ Drop A Finished Id                                 │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Faulted_ Should_ Drop The Failed Id                                  │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Exited_ Should_ Drop The Failed Id                                   │ [32m✓ Pass[0m │    0.00s │ Completed successfully │
│ Notification_ Should_ Leave The Pending Id                           │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Null Id Error_ Should_ Leave The Pending Id                          │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Server Request_ Should_ Not Complete The Client Id                   │ [32m✓ Pass[0m │    0.02s │ Completed successfully │
│ Malformed Frame_ Should_ Fault The Session                           │ [32m✓ Pass[0m │    0.01s │ Completed successfully │
│ Stopping Completion_ Should_ Fail The Pending Id                     │ [32m✓ Pass[0m │    0.02s │ Completed successfully │
╰──────────────────────────────────────────────────────────────────────┴────────┴──────────┴────────────────────────╯

[1mTotal:[0m 14
[32mPassed:[0m 14 passed 14 tests.
- 🧪 Testing StartAsync_Given_...

Test: Strict Mock_ Should_ Refuse Real Launch
  ✓ PASSED

Test: Override_ Should_ Launch Configured Command
  ✓ PASSED

Test: Cancelled Observer_ Should_ Still Receive Next Line
  ✓ PASSED

╭─────────────────────────────────────────────────────┬────────┬──────────┬────────────────────────╮
│ Test                                                │ Status │ Duration │ Message                │
├─────────────────────────────────────────────────────┼────────┼──────────┼────────────────────────┤
│ Strict Mock_ Should_ Refuse Real Launch             │ [32m✓ Pass[0m │    0.02s │ Completed successfully │
│ Override_ Should_ Launch Configured Command         │ [32m✓ Pass[0m │    0.08s │ Completed successfully │
│ Cancelled Observer_ Should_ Still Receive Next Line │ [32m✓ Pass[0m │    0.03s │ Completed successfully │
╰─────────────────────────────────────────────────────┴────────┴──────────┴────────────────────────╯

[1mTotal:[0m 3
[32mPassed:[0m 3 passed 3 tests.
- `ganda repo audit --fix` passed 44 checks with no failures and one warning about the live task 195 kitchen.
