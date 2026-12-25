# Boundary review: jsonrpc

- Reviewer: claude-opus-5-6 / f61f2a50-b6e0-42b6-ad2e-48e34ee5f609
- Snapshot: `5fd887f`, read in the source checkout
- Scope: the 15 files of the `jsonrpc` row in `scope.md`
- Method: code reading. No build, no test, and no probe was run. Runtime behaviour comes from .NET
  11.0.1 on this machine: `ilspycmd` on `System.Private.CoreLib.dll` and
  `System.Diagnostics.Process.dll`, and `objdump` on `libSystem.Native.so` (Linux x64). Ramani 1.0.0-beta.36
  behaviour comes from its decompiled `MachineMailbox` and from the generator source in
  `timewarp-ramani` master. All of it was read, not executed.

Paths are under `source/timewarp-amuru/json-rpc/` unless written in full. "Org callers" are the two
calls outside this repository, both in `timewarp-ganda/source/timewarp-ganda-usage/`:
`codex-app-server-rate-limits.cs` and `grok-acp-billing.cs`. Each sends two small requests, one after the
other, and disposes the client.

This is the same model as the `core` reviewer, in a separate session. The `core` findings index and
file were read before this unit, so agreement with `core` is not independent.

## Summary

| ID | Kind | Title |
|----|------|-------|
| RR-jsonrpc-01 | Violation | `StartAsync` starts the child when its token is already cancelled |
| RR-jsonrpc-02 | Violation, constructed | `DisposeAsync` leaves the child running when a write to it is blocked |
| RR-jsonrpc-03 | Violation, constructed | A blocked write stops the read loop, so client and child can deadlock |
| RR-jsonrpc-04 | Violation, constructed | Shutdown reaches only the direct child and can wait on stderr without a limit |
| RR-jsonrpc-05 | Violation, constructed | Indented serializer options break the one-line frame |
| RR-jsonrpc-06 | Violation, constructed | An error with an empty message throws `ArgumentException` |
| RR-jsonrpc-07 | Violation, constructed | An observer that throws `OperationCanceledException` stops the stderr drain |
| RR-jsonrpc-08 | Opportunity | Answer a server request with "method not found" instead of dropping it |
| RR-jsonrpc-09 | Opportunity | Keep the exception and the bad line when a session faults |
| RR-jsonrpc-10 | Opportunity | Remove the `Release` signal by letting the client own its entry |
| RR-jsonrpc-11 | Opportunity | Delete code that nothing in production uses |
| RR-jsonrpc-12 | Opportunity | Parse each response once |

RR-jsonrpc-02 to RR-jsonrpc-07 are marked constructed because neither org caller produces the trigger
today. 02, 03, and 04 are the ones that would matter first for a long-lived MCP client.

## Findings

### RR-jsonrpc-01

**Violation.** `StartAsync` starts the child when its token is already cancelled.

- **Location:** `json-rpc-client.cs:161-163`; `json-rpc-client-builder.cs:55`
- **Trigger (produced):** the caller is cancelled just before the call. Both org callers pass a token
  linked to the caller's token, straight after creating a temp directory
  (`codex-app-server-rate-limits.cs:52-60`).
- **Evidence:** `StartAsync` sends `Start` (`:161`) and looks at the caller's token only afterwards, in
  `WaitForReadyOrSettledAsync` (`:163`). The builder does not check it either. The check at
  `json-rpc-child-process.cs:69` reads a different token: the Ramani activity's own. It is linked to the
  machine's host cancellation, and `json-rpc-client.cs:157` passes none.
- **Impact:** a cancelled call still runs `codex app-server`, then has to stop it. If the child becomes
  ready first, `Task.WaitAsync` returns the finished task and the caller gets a live client from a
  cancelled call.
- **Fix:** `cancellationToken.ThrowIfCancellationRequested()` as the first line of
  `JsonRpcClientBuilder.StartAsync`, before `Started` is set.
- **Recurrence:** a client test that starts with a cancelled token and a child that writes a marker file.
- **Boundary note:** same rule as RR-core-02. That finding's evidence says the JSON-RPC path checks the
  token first, citing `json-rpc-child-process.cs:69`. It does not, for the reason above. Synthesis
  should correct that sentence and may merge the two.

### RR-jsonrpc-02

**Violation, constructed.** `DisposeAsync` leaves the child running when a write to it is blocked.

- **Location:** `json-rpc-child-process.cs:74`, `:131`, `:353-362`; `json-rpc-client.cs:136-143`
- **Trigger (constructed):** a child that has stopped reading stdin while more bytes are waiting than the
  pipe holds (64 KiB by default on Linux). A hung MCP server and one large tool argument would do it. The
  org callers send frames far below that.
- **Evidence, in order:**
  1. The write runs `write` and then `poll` with an infinite timeout in native code
     (`SystemNative_WriteToNonblocking`). `SafeFileHandle.ThreadPoolValueTaskSource` checks the token only
     before it starts, so cancelling `RunReadyAsync` does not end the write.
  2. `InputStream` is built with a 4096-byte buffer (`:74`), so it is a `BufferedFileStreamStrategy`. Its
     `WriteAsync` holds a semaphore for the whole write.
  3. `StopAsync` disposes the writer first (`:131`). `DisposeAsync` on that strategy calls `FlushAsync()`,
     which waits for the same semaphore with no token.
  4. SIGTERM and the kill come after that line, so they never run.
  5. `DisposeAsync` on the client times out after the grace period plus 2 seconds and calls `StopAsync`
     again (`json-rpc-client.cs:142`). `Stopped` is already 1 (`json-rpc-child-process.cs:126`), so that call
     returns at once.
- **Impact:** `DisposeAsync` returns normally, the child is still running, and `ExitStatus` stays null.
  One thread pool thread stays blocked. On Linux and Windows the child lives until this process exits;
  on macOS nothing ends it. The file's Design says stop sends SIGTERM and then kills.
- **Fix:** pass `bufferSize: 0` at `:74`. `WriteFrameAsync` already writes whole frames, so the buffer
  does no work, and disposing an unbuffered stream does not wait for the write. The `FlushAsync` at `:98`
  can go too. Then make the fallback in `DisposeAsync` a real one: kill the process, not a second
  `StopAsync` that cannot run.
- **Recurrence:** a client test with a child that never reads stdin, a 1 MiB request, a short timeout, and
  an assertion that `ExitStatus` is set after dispose. That test would also settle this finding.

### RR-jsonrpc-03

**Violation, constructed.** A blocked write stops the read loop, so client and child can deadlock.

- **Location:** `json-rpc-session-activities.cs:41-85`, `:88-99`
- **Trigger (constructed):** overlapping requests, where the client writes a frame larger than the free
  space in the stdin pipe while the child is blocked writing more than one line to a full stdout pipe.
  The Design supports overlapping sends ("two overlapping sends stay in Ready"). The org callers send one
  request at a time.
- **Evidence:** `RunReadyAsync` awaits `DrainOutboundAsync` at the top of each pass. While that write is
  blocked, at most the one read already started can finish. Its line is not classified and no further
  read starts. The child cannot return to stdin until its stdout drains.
- **Impact:** every pending request hangs, or times out when a limit is set. The session stays in `Ready`
  and accepts new sends that can never be written. Disposing it then hits RR-jsonrpc-02.
- **Fix:** keep the one activity, but run a write loop and a read loop inside it and await both. The
  "one Do per state" rule in the Design still holds. This also removes the `Task.WhenAny` bookkeeping.
- **Recurrence:** a fake-seam test whose `WriteFrameAsync` blocks until a response frame has been read. The
  current fake never blocks a write (`json-rpc-session-machine.fake-seam.cs`).

### RR-jsonrpc-04

**Violation, constructed.** Shutdown reaches only the direct child and can wait on stderr without a
limit.

- **Location:** `json-rpc-child-process.cs:124-162`, `:211-237`, `:263-265`
- **Trigger (constructed):** a server started through a launcher that does not `exec`, such as a shell
  script or an `npx` wrapper, or a server that leaves a helper process holding its stderr. The `codex` and
  `grok` launchers on this machine all use `exec`, so the org callers do not produce it.
- **Three symptoms, one cause.** Each way of ending the child has its own policy:
  1. **Kill scope.** `StopAsync` signals the direct child (`:335`) and then uses
     `WaitForExitOrKillOnCancellationAsync`, which sends SIGKILL to that one process id. The
     end-of-stdout path (`:229`) and the rest of Amuru
     (`core/command-result.timeout.cs:208`) use `Kill(entireProcessTree: true)`.
  2. **Unbounded wait.** `StopAsync` awaits `StandardErrorTask` (`:152`). A pending pipe read ignores its
     token once it has started, for the same reason as the write in RR-jsonrpc-02, so it ends only when
     every holder of the pipe closes it. After a session has exited or faulted, `DisposeAsync` awaits
     `StopAsync` directly (`json-rpc-client.cs:130-133`), so it hangs for as long as the helper lives. From
     `Ready` the wait is capped at grace plus 2 seconds.
  3. **Grace period.** After stdout closes, the child gets a fixed 500 ms (`:220`), whatever
     `WithTimeoutGracePeriod` says. The builder's Design calls that option "the child's shutdown grace".
- **Fix:** one `EndChildAsync(grace)` used by both paths: signal, wait for the grace period, then
  `TryKill()` (the tree kill already in this file, `:342`). Put the same 2-second cap on the stderr wait
  that `RememberExitStatusAsync` already has.
- **Recurrence:** client tests for a child that ignores SIGTERM, and for a child that exits while a
  background process holds stderr. No test today reaches the end of the grace period.

### RR-jsonrpc-05

**Violation, constructed.** Indented serializer options break the one-line frame.

- **Location:** `json-rpc-frames.cs:41`, `:62`; `json-rpc-client.cs:300`
- **Trigger (constructed):** `WithJsonSerializerOptions(new() { WriteIndented = true, … })`, or a context
  generated with `WriteIndented = true`. Neither org caller does this, but the setting is common in the org:
  `timewarp-ganda` alone has several such contexts, for example
  `source/timewarp-zana/repo/compliance-json-context.cs:7`.
- **Evidence:** parameters are serialized with the caller's settings, and `Utf8JsonWriter.WriteRawValue`
  copies that text as it is, line breaks included. The seam's Design defines a frame as one JSON object
  plus the newline that ends it (`ijson-rpc-process-seam.cs:7`).
- **Impact:** the child reads several broken lines. It answers with a null-id parse error, which the
  client ignores by design, so the request hangs until its timeout, or forever when none is set.
- **Fix:** write the parameters through the frame's own writer, which is not indented:
  `JsonSerializer.Serialize(utf8JsonWriter, value, jsonTypeInfo)`. This also drops one string copy.
- **Recurrence:** a frame test that serializes parameters with indented options and asserts one line.

### RR-jsonrpc-06

**Violation, constructed.** An error with an empty message throws `ArgumentException`.

- **Location:** `json-rpc-messages.cs:52-60`; `json-rpc-error.cs:16`; `json-rpc-client.cs:275`
- **Trigger (constructed):** a response such as `{"id":"1","error":{"code":-32000,"message":""}}`. No org
  server is known to send one.
- **Evidence:** the parser replaces a missing or null message with a default but passes an empty string
  through. The `JsonRpcError` constructor rejects it with `ArgumentException`, which the `catch` filter at
  `:275` does not list.
- **Impact:** the caller gets an argument error about `message` in place of a `JsonRpcException`, and the
  error code is lost.
- **Fix:** delete the guard in the constructor. The text comes from another process, so an empty value is
  data and not a caller mistake.
- **Recurrence:** a parser test with an empty message.

### RR-jsonrpc-07

**Violation, constructed.** An observer that throws `OperationCanceledException` stops the stderr drain.

- **Location:** `json-rpc-child-process.cs:195`, `:200-202`
- **Trigger (constructed):** an observer that calls `ThrowIfCancellationRequested`. Neither org caller sets
  an observer.
- **Evidence:** the inner `catch` leaves that one exception type out, so it reaches the outer `catch`, which
  returns. The attribute on the method states the rule it breaks: "A standard-error observer must not stop
  the drain. A full stderr pipe would stall the child." (`:167`)
- **Impact:** the child blocks once its stderr pipe is full, and requests hang.
- **Fix:** remove the `when` filter at `:195`. The observer is the only code inside that `try`.
- **Recurrence:** a client test whose observer throws it, followed by a second successful request.

### RR-jsonrpc-08

**Opportunity.** Answer a server request with "method not found" instead of dropping it.

- **Location:** `json-rpc-frames.cs:106-109`; `json-rpc-session-activities.cs:56-67`
- **Evidence:** a frame with both `id` and `method` is classified as `Ignored`, the same as a
  notification. JSON-RPC 2.0 requires a reply to every request that has an id, and MCP lets a server send
  `ping`.
- **Impact:** a server that waits for the reply stops making progress, and the client sees only its own
  timeout. The org callers declare no client capabilities, and nothing shows either server sending a request.
- **History:** task 139 (finding M2) chose to ignore these frames and left routing to task 083. Task 083
  ruled out dispatching server methods. A fixed refusal is not dispatch, and no source shows it was
  considered.
- **Fix:** add a `ServerRequest` member to `JsonRpcInboundKind` and write
  `{"jsonrpc":"2.0","id":…,"error":{"code":-32601,"message":"Method not found"}}`, echoing the id with
  its original JSON type.
- **Recurrence:** extend `ServerRequest_Should_NotCompleteTheClientId` to assert the reply frame.

### RR-jsonrpc-09

**Opportunity.** Keep the exception and the bad line when a session faults.

- **Location:** `json-rpc-session-machine.cs:49`, `:72`, `:80`; `json-rpc-session-context.cs:52`, `:93-104`;
  `json-rpc-session-activities.cs:59`; `json-rpc-client.cs:167`
- **Evidence:** all three fault rows keep `Exception.Message` and drop the exception. A malformed frame is
  reported as "a JSON-RPC frame is not a response", without the text of the frame.
- **Impact:** two common failures are hard to diagnose. When the executable is missing, the caller gets a
  `JsonRpcException` with no inner `Win32Exception`, so it cannot tell "not installed" from "protocol
  failed" without matching text. When a launcher prints a banner on stdout, the session faults and the
  banner is not shown.
- **Fix:** store the exception on the context, pass it as the inner exception, and put a shortened copy
  of the line in the malformed-frame message.
- **Recurrence:** assert `InnerException` in `MissingExecutable_Should_ThrowJsonRpcException` and the line
  text in `MalformedStdout_Should_FaultTheSession`.

### RR-jsonrpc-10

**Opportunity.** Remove the `Release` signal by letting the client own its entry.

- **Location:** `json-rpc-session-machine.cs:29`, `:39`, `:55`, `:67-68`, `:81-82`, `:92-93`, `:105-106`;
  `json-rpc-client.cs:81-94`, `:233`, `:281-289`; `json-rpc-session-context.cs:65-66`, `:106-114`
- **Evidence:** a finished entry has to stay in the map only because the client looks it up by id after
  `Send` is taken. That lookup is the reason for the `Release` signal, its rows in all six states, the
  `ContainsFinished` guard (checked in the client, in the machine, and again in the effect), the
  concurrent map, and one more machine step per request.
- **Fix:** the client creates the `JsonRpcInFlight` and `Send` carries it. The effects that complete, time
  out, or fail an entry also remove it, and the client keeps its own reference to the payload. The map
  then holds pending requests only, and a plain dictionary used by the pump is enough.
- **What it changes:** the Design says "None of these records carries a completion source", and tasks 139
  and 083 repeat it as a rule without a reason. Task 083 later put the completion source on the entry, so
  the rule now protects little. This is a decision to revisit, not a defect.
- **Removes:** one signal, about ten machine rows, one client method, two context methods, and the tests
  that cover only release.

### RR-jsonrpc-11

**Opportunity.** Delete code that nothing in production uses.

- **`ReadFault`** (`json-rpc-session-signals.cs:31`, six rows in the machine): only tests send it. The Design
  keeps it so the fake can inject a fault, but the fake now does that through `EnqueueFault`, which takes
  the real `OnFault` path.
- **`JsonRpcRequest`** (`json-rpc-messages.cs:15-31`): built and taken apart in the next statement
  (`json-rpc-client.cs:77-78`).
- **`JsonRpcFrames.TryReadId(string, …)`** (`json-rpc-frames.cs:71-85`): called only by a test. Without it,
  `Visit` has one caller and needs no type parameter.
- **`JsonRpcInFlight.Id`** (`json-rpc-in-flight.cs:35`): never read.
- **iOS and tvOS branches** (`json-rpc-child-process.cs:218`, `:246-259`, `:276`): the package targets
  `net11.0`, whose platform list in the SDK is Linux, macOS, and Windows. `core/command-result.timeout.cs:208`
  calls `Process.Kill` with no such guard.
- **Small leftovers:** `await Task.CompletedTask` in `DisposeReadersAsync` (`:378`), `PipeEnds.DisposeAll`
  beside `Dispose` (`json-rpc-pipe-ends.cs:87-95`), and the null check on a non-null channel item
  (`json-rpc-session-activities.cs:92-95`).
- **Near copy:** `WriteRequest` and `WriteNotification` differ by one line (`json-rpc-frames.cs:27-69`).
- **Fix:** delete them, and write both frames from one method with an optional id. All of it is internal.
- **Recurrence:** none cheap for members that only tests use.

### RR-jsonrpc-12

**Opportunity.** Parse each response once.

- **Location:** `json-rpc-session-activities.cs:56`; `json-rpc-frames.cs:133`; `json-rpc-messages.cs:39`,
  `:68`; `json-rpc-client.cs:273`
- **Evidence (read in the code):** a response is parsed in full to classify it, parsed in full again to
  find `result` or `error`, copied to a string, and then deserialized from that string.
- **Impact:** two extra passes and one extra copy for each response. The cost for real traffic is a
  hypothesis; a benchmark with a 1 MiB result would settle it. The stronger reason is the shape: the two
  parsers can disagree about what a valid response is. `{"id":"1","error":null}` is a `Response` to the
  first and an exception in the second.
- **Fix:** have `ReadInbound` return a closed union (response with result text, response with error,
  server request, notification, malformed) and carry that on the `Response` signal. `JsonRpcMessages.Parse`
  goes away.

## Rules checked

- **Every (state, signal) pair decided:** `.Exhaustive()` checks this at compile time. No finding.
- **Late response after a timeout:** refused as an unknown id, and the session stays in `Ready`. No finding.
- **Response and timeout at the same moment:** the response wins, as task 083 records. No finding.
- **Dispose racing a child that exits:** a queued `ChildExited` can move `Stopping` to `Exited` and cancel the
  stop activity. That cancels the grace period and kills a child whose stdout has already closed. No finding.
- **`KillOnParentExit` and thread pool threads:** on Linux that signal follows the thread that forked. The
  runtime forks these children on one dedicated native thread that stays alive, so a retiring pool thread
  does not end a session. No finding.
- **The `Task.Yield` loop in `WaitUntilStatePublishedAsync`:** task 083 marked it `wontfix` (M9). Nothing here
  changes that.
- **Trace context:** the child uses the shared `TraceContextPropagation`. Its known defect is RR-core-09.
- **I5 (process start boundary):** holds. `StartChild` is the only use of `ProcessStartInfo` here.
- **Lead from `architecture.md`** (path overrides, mocks, and `.cs` targets): already RR-core-03, which names
  the launch code in this boundary. Not raised again.

## Evidence gaps

- **Should stop give the child time after stdin closes, before SIGTERM?** `StopAsync` closes stdin and
  sends SIGTERM straight away, so a server that exits cleanly at end of input rarely gets to. The Design
  states the order but no reason. Checked: Design regions, tasks 083 and 139. The rule would live in the Design of
  `json-rpc-child-process.cs`.
- **Should a request without a timeout wait forever?** `CommandOptions` says there is no default timeout. No
  source says whether that was meant for a session whose server can go silent.

## Coverage

| Files | Status |
|-------|--------|
| All 15 source files of the boundary | examined, read in full |
| `tests/…/json-rpc/`: both machine test files, the client test file, the fake seam, `json-rpc-fixture.py`, `mcp-stdio-server/` (2 files) | examined, read in full |
| `samples/json-rpc/aot-json-rpc-example.cs` | read in full as evidence; the `docs` boundary owns it |
| `core/shell-builder.cs`, `core/command-options.cs`, `core/command-result.timeout.cs` | neighbour code, excerpts |
| `codex-app-server-rate-limits.cs`, `grok-acp-billing.cs` in `timewarp-ganda` | read in full as consumers |

Status: complete
