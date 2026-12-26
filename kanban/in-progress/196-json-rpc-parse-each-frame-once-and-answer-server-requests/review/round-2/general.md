# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 3109246745f06ad1aa83db52525dc4f837bf822a..8ad544a819389e92ae16148db809ca1b9b02c291
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/json-rpc/json-rpc-client.cs:322

Violation, fixed. A request or notification sent after the session faulted lost the cause. ThrowIfRefused now takes the session context and throws JsonRpcSessionContext.Failure(...) when FaultException is set, so the message has the shortened line and InnerException has the cause. Other refusals keep their plain reason. The fault effect sets FaultException before the Faulted state is published, so a refusal from that state always sees it. StartupBanner_Should_SurviveSubsequentRefusals covers a second SendAsync and NotifyAsync. The round 2 probe saw the banner and a JsonException on all 3,177 sends and notifications after a banner fault.

### M2 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:13

Opportunity, fixed. JsonRpcInbound is now an abstract class with a private constructor and nested sealed variants. Response and JsonRpcInFlight carry only JsonRpcInbound.JsonRpcResponse (Result or Error), so a notification can no longer complete a request. The raw server id lives only on ServerRequest as RawId. The kind enum and the "null" result fallback are gone. RunReadyAsync and ReadCompleted switch on the variant. The compiler does not check that the RunReadyAsync switch covers every variant, but all of today's variants are handled, and a closed hierarchy was one of the fixes round 1 offered. The departure from the checklist wording about JsonRpcInboundKind is recorded under Spec corrections in work.md.

### M3 — Severity: suggestion — Status: fixed

- Location: documentation/conceptual/design/json-rpc-support-design.md:36

Opportunity, documentation drift, fixed. The design document and the how-to guide now say that a server request is answered with -32601 'Method not found', that the id keeps its JSON type, and that the method is never dispatched. The how-to errors table has a row for a malformed line: a shortened copy of the line in the message and the cause in InnerException. Both match the code.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:119

Violation, constructed. Some odd responses that used to fail only their own request now fault the whole session. Trigger (constructed): a response with both a null result and an error object, an error member that is not an object, or an error message with a lone surrogate escape. Impact: one odd response ends the session. Fix: let a non-null error object win over a null result, and catch InvalidOperationException beside JsonException in ReadInbound. Recurrence: a classification test for each shape. Unchanged since round 1. Rationale: constructed trigger, no org server is known to send these shapes, recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Location: tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs:252

Opportunity. StartupBanner_Should_SurviveSubsequentRefusals can fail intermittently. Trigger (produced, by scheduling under load): the child prints its banner at once, so the read loop can fault the session after Ready but before StartAsync checks the state. StartAsync then throws outside the test's assertions. Checked with one targeted command, because this race was suspected from reading the code: `dotnet run --file /tmp/amuru196-r2.svXN/race.cs`, which repeats the test's child and calls. StartAsync threw in 0 of 100 sequential starts, 1 of 480 with 24 in parallel, and 0 of 480 with 96 in parallel. Impact: a rare false red in the test run. The library is correct in that case, because the exception carries the banner and the JsonException. Fix: have the child read one line before it prints the banner, for example `input(); print('launcher banner', flush=True); input()`. The first send then triggers the fault, and the later send and notification still test the refusal path. Recurrence: the same ordering in any later test whose child faults the session. Rationale for wontfix: seen once in 1,060 starts and only under parallel load, so it should not hold the walk. Apply the one-line fix if it shows up in CI.

## Reviewer notes

Reviewed the fix delta from 771f2fb to 8ad544a: the client, frames, in-flight entry, session activities, context, machine and signals, the three JSON-RPC test files, both documents, and work.md. I read the full JSON-RPC client, frames, context, machine and activities files to check the delta in place.

M1, M2 and M3 are fixed. The fault cause is stored before the Faulted state is published, so a later refusal cannot miss it. Refusals from the idle, stopping and exited states keep their plain reasons unless a fault was recorded. The closed hierarchy limits what a Response can carry, and no reference to the old enum or factory members remains in source, tests or documentation. The test changes follow the type change and do not loosen any assertion.

The goal restatement matches the task. The recorded Results cover the changed code, and the full test run is left to CI. One targeted probe of the new startup-banner test showed a rare start-up race in the test, not in the library, recorded as M5 (nit, wontfix). M4 stays wontfix as a constructed trigger. No finding is open, so the change can go forward with accepted exceptions.
