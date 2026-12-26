# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 64289456ebd8270185a0bf278137dd7944d791f2..3109246745f06ad1aa83db52525dc4f837bf822a
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: source/timewarp-amuru/json-rpc/json-rpc-client.cs:79

Violation. A request or notification sent after the session has faulted loses the cause, so RR-jsonrpc-09 is only partly delivered. Trigger (produced: any child that writes a non-JSON line to stdout before the first request, the launcher-banner case RR-jsonrpc-09 names): StartAsync returns once the process has started, the read loop faults on the banner, then SendAsync is refused by the Faulted state and ThrowIfRefused builds a JsonRpcException from MachineStep.Reason alone. Checked with one targeted command, because the existing test only faults while a request is in flight: `dotnet run --file /tmp/amuru196.*/banner.cs`, with a python3 child that prints 'launcher banner', a 1.5 s wait, then SendAsync. It printed `MSG=the session is faulted | INNER=null`. Impact: the caller sees neither the banner nor the exception, and whether it does depends on a race between the banner and the first send. NotifyAsync (line 118) has the same path. Fix: when a Send or Notify is refused and JsonRpcSessionContext.FaultException is set, throw JsonRpcSessionContext.Failure(...) so the message has the excerpt and InnerException has the cause. Keep the plain refusal for the other states. Recurrence: a client test whose child prints a banner at startup, waits for the fault, then asserts the banner text and a JsonException inner exception on SendAsync and NotifyAsync.

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:23

Opportunity. The checklist item for RR-jsonrpc-12 asks for ReadInbound to return a closed union and is ticked, but JsonRpcInbound is one class with a kind enum and nullable payload fields. Trigger (produced: every inbound frame uses this type): `new Response(JsonRpcInbound.NotificationJsonRpcInbound)` compiles, although a Response must be a result or an error. ReadCompleted in json-rpc-client.cs has to probe `JsonRpcError is not null` and fall back to `ResultJson ?? "null"`, a case the factories never produce. Id has two meanings: decoded text for a response, a raw JSON token for a server request. Impact: the compiler checks neither the variant handling nor what the Response signal carries, and using Id from the wrong kind would write a wrong id. Fix: make it a closed set of variants (a C# 15 union, or a closed hierarchy with a private constructor): result(id, resultJson), error(id, JsonRpcError), server request(rawId), notification, ignored null-id error, malformed. Have the Response signal and JsonRpcInFlight carry only the result/error variants, and switch on the variant in RunReadyAsync and ReadCompleted. Drop the enum and the "null" fallback. Recurrence: the type itself, since a wrong variant on Response or a missed case fails to compile.

### M3 — Severity: suggestion — Status: open

- Location: documentation/conceptual/design/json-rpc-support-design.md:36

Opportunity, documentation drift. The design document still says 'A notification, a server request, and an error with a null id are ignored. They are not dispatched.' Trigger (produced: any reader of the document at this commit): the code now answers a server request with error -32601 'Method not found' and the original id (json-rpc-session-activities.cs, RunReadyAsync). Impact: the document describes the behavior this task removed. Fix: say that a notification and a null-id error are ignored, and that a server request is not dispatched but gets a fixed -32601 reply. Add the same fact to documentation/developer/how-to-guides/how-to-use-json-rpc.md, beside 'A notification from the child is ignored'. In its errors table, add that a malformed line faults the session with a JsonRpcException whose InnerException is the cause and whose message holds the shortened line. Recurrence: none cheap; ServerRequest_Should_NotCompleteTheClientId already pins the behavior.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:121

Violation, constructed. Some odd responses that used to fail only their own request now fault the whole session and fail every pending request. Trigger (constructed): (a) `{"id":"1","result":null,"error":{...}}`, the JSON-RPC 1.0 shape, which used to surface the server's error and is now Malformed because hasResult == hasError; (b) an error member that is not an object; (c) an error message with a lone surrogate escape, where GetString in ReadError should throw InvalidOperationException, which ReadInbound does not catch, so the fault also has no line excerpt. (c) is from reading the code and was not run. The two org callers of the client in timewarp-ganda start `grok` and `codex app-server`, and nothing shows either sending these shapes. Impact: one odd response ends the session, and in (a) the server's error code is lost. Fix: let a non-null error object win over a null result, and catch InvalidOperationException beside JsonException in ReadInbound. Recurrence: a classification test for each shape. Constructed trigger, recorded once; does not block.

## Reviewer notes

I reviewed the diff from merge base 6428945 to 3109246: all of source/timewarp-amuru/json-rpc, the three JSON-RPC runfiles, the analyzer runfile's comment edit, the JSON-RPC documentation, the task 173 findings behind T24, and the two org callers in timewarp-ganda.

Sound: the server-request reply is written from the single read/write activity, so it cannot interleave with another frame. It echoes the raw id token, and the tests assert the reply for both a string id and a number id. Request and notification frames share one writer that ignores the caller's indentation, and both a frame test and a public client test cover that. FaultException is stored before the in-flight entry completes, so a waiting caller sees the cause. The ReadFault signal, JsonRpcRequest, TryReadId, JsonRpcInFlight.Id, the iOS and tvOS branches and the small leftovers are gone, and the machine is still declared Exhaustive. The test edits follow the changed signatures. The removed ReadFault tests covered only the deleted signal, and the fault path is still tested through EnqueueFault. The public API signatures are unchanged.

Not sound: the fault cause is lost for calls made after the fault (M1, confirmed by one targeted run). The requested closed union was delivered as an enum with nullable fields (M2). The design document still describes the old behavior (M3). Stricter classification widens the effect of a few odd response shapes that no org server is known to send (M4, constructed, wontfix).

The goal restatement matches the task. The recorded Results cover the change with targeted runfiles; a full test run is not recorded there and is left to CI.
