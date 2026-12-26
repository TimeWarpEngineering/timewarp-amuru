# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 64289456ebd8270185a0bf278137dd7944d791f2..3109246745f06ad1aa83db52525dc4f837bf822a
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-amuru/json-rpc/json-rpc-client.cs:79

Violation. A request or notification sent after the session has faulted loses the cause, so RR-jsonrpc-09 is only partly delivered. Trigger (produced: any child that writes a non-JSON line to stdout before the first request, the launcher-banner case RR-jsonrpc-09 names): StartAsync returns once the process has started, the read loop faults on the banner, then SendAsync is refused by the Faulted state and ThrowIfRefused builds a JsonRpcException from MachineStep.Reason alone. Checked with one targeted command, because the existing test only faults while a request is in flight: `dotnet run --file /tmp/amuru196.*/banner.cs`, with a python3 child that prints 'launcher banner', a 1.5 s wait, then SendAsync. It printed `MSG=the session is faulted | INNER=null`. Impact: the caller sees neither the banner nor the exception, and whether it does depends on a race between the banner and the first send. NotifyAsync (line 118) has the same path. Fix: when a Send or Notify is refused and JsonRpcSessionContext.FaultException is set, throw JsonRpcSessionContext.Failure(...) so the message has the excerpt and InnerException has the cause. Keep the plain refusal for the other states. Recurrence: a client test whose child prints a banner at startup, waits for the fault, then asserts the banner text and a JsonException inner exception on SendAsync and NotifyAsync.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:23

Opportunity. The checklist item for RR-jsonrpc-12 asks for ReadInbound to return a closed union and is ticked, but JsonRpcInbound is one class with a kind enum and nullable payload fields. Trigger (produced: every inbound frame uses this type): `new Response(JsonRpcInbound.NotificationJsonRpcInbound)` compiles, although a Response must be a result or an error. ReadCompleted in json-rpc-client.cs has to probe `JsonRpcError is not null` and fall back to `ResultJson ?? "null"`, a case the factories never produce. Id has two meanings: decoded text for a response, a raw JSON token for a server request. Impact: the compiler checks neither the variant handling nor what the Response signal carries, and using Id from the wrong kind would write a wrong id. Fix: make it a closed set of variants (a C# 15 union, or a closed hierarchy with a private constructor): result(id, resultJson), error(id, JsonRpcError), server request(rawId), notification, ignored null-id error, malformed. Have the Response signal and JsonRpcInFlight carry only the result/error variants, and switch on the variant in RunReadyAsync and ReadCompleted. Drop the enum and the "null" fallback. Recurrence: the type itself, since a wrong variant on Response or a missed case fails to compile.

### M3 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/conceptual/design/json-rpc-support-design.md:36

Opportunity, documentation drift. The design document still says 'A notification, a server request, and an error with a null id are ignored. They are not dispatched.' Trigger (produced: any reader of the document at this commit): the code now answers a server request with error -32601 'Method not found' and the original id (json-rpc-session-activities.cs, RunReadyAsync). Impact: the document describes the behavior this task removed. Fix: say that a notification and a null-id error are ignored, and that a server request is not dispatched but gets a fixed -32601 reply. Add the same fact to documentation/developer/how-to-guides/how-to-use-json-rpc.md, beside 'A notification from the child is ignored'. In its errors table, add that a malformed line faults the session with a JsonRpcException whose InnerException is the cause and whose message holds the shortened line. Recurrence: none cheap; ServerRequest_Should_NotCompleteTheClientId already pins the behavior.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:121

Violation, constructed. Some odd responses that used to fail only their own request now fault the whole session and fail every pending request. Trigger (constructed): (a) `{"id":"1","result":null,"error":{...}}`, the JSON-RPC 1.0 shape, which used to surface the server's error and is now Malformed because hasResult == hasError; (b) an error member that is not an object; (c) an error message with a lone surrogate escape, where GetString in ReadError should throw InvalidOperationException, which ReadInbound does not catch, so the fault also has no line excerpt. (c) is from reading the code and was not run. The two org callers of the client in timewarp-ganda start `grok` and `codex app-server`, and nothing shows either sending these shapes. Impact: one odd response ends the session, and in (a) the server's error code is lost. Fix: let a non-null error object win over a null result, and catch InvalidOperationException beside JsonException in ReadInbound. Recurrence: a classification test for each shape. Constructed trigger, recorded once; does not block.

## Reviewer summary

Round 1 review of task 196 at 3109246 finds three open findings, so it needs a fix pass. One is a bug.

Four of the six checklist items are done as written:
- Server requests get a fixed -32601 reply that echoes the raw id token (08).
- Parameters go through the frame's own compact writer (05).
- An empty error message is accepted (06).
- The dead members listed in RR-jsonrpc-11 are gone.

Two items are only partly done:
- **RR-jsonrpc-09 (M1, bug):** the fault cause reaches start failures and requests already in flight. A request sent after the fault still gets a bare "the session is faulted", with no inner exception and no bad line. That is the launcher-banner case the original finding describes. I confirmed it with one targeted run.
- **RR-jsonrpc-12 (M2, suggestion):** the second parse is gone, but the requested closed union is a kind enum plus nullable fields. `Id` means two different things depending on the kind.

M3 is documentation drift: the design doc still says server requests are ignored. M4 records response shapes that now fault the whole session instead of one request. No org server is known to send them, so it is a constructed nit marked wontfix.

The goal restatement matches the task, so I recorded no misread. The recorded Results cover the build, the three JSON-RPC runfiles, the analyzer runfile and the audit. They do not include a full `./bin/dev test` run, which is left to CI. I did not run the build, test or audit gates. My only execution was the M1 check, a small runfile in /tmp against the library project. I changed no files in the worktree.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
