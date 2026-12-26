# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 3109246745f06ad1aa83db52525dc4f837bf822a..8ad544a819389e92ae16148db809ca1b9b02c291
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 0 | 2 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/json-rpc/json-rpc-client.cs:322

Violation, fixed. A request or notification sent after the session faulted lost the cause. ThrowIfRefused now takes the session context and throws JsonRpcSessionContext.Failure(...) when FaultException is set, so the message has the shortened line and InnerException has the cause. Other refusals keep their plain reason. The fault effect sets FaultException before the Faulted state is published, so a refusal from that state always sees it. StartupBanner_Should_SurviveSubsequentRefusals covers a second SendAsync and NotifyAsync. The round 2 probe saw the banner and a JsonException on all 3,177 sends and notifications after a banner fault.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:13

Opportunity, fixed. JsonRpcInbound is now an abstract class with a private constructor and nested sealed variants. Response and JsonRpcInFlight carry only JsonRpcInbound.JsonRpcResponse (Result or Error), so a notification can no longer complete a request. The raw server id lives only on ServerRequest as RawId. The kind enum and the "null" result fallback are gone. RunReadyAsync and ReadCompleted switch on the variant. The compiler does not check that the RunReadyAsync switch covers every variant, but all of today's variants are handled, and a closed hierarchy was one of the fixes round 1 offered. The departure from the checklist wording about JsonRpcInboundKind is recorded under Spec corrections in work.md.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/conceptual/design/json-rpc-support-design.md:36

Opportunity, documentation drift, fixed. The design document and the how-to guide now say that a server request is answered with -32601 'Method not found', that the id keeps its JSON type, and that the method is never dispatched. The how-to errors table has a row for a malformed line: a shortened copy of the line in the message and the cause in InnerException. Both match the code.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:119

Violation, constructed. Some odd responses that used to fail only their own request now fault the whole session. Trigger (constructed): a response with both a null result and an error object, an error member that is not an object, or an error message with a lone surrogate escape. Impact: one odd response ends the session. Fix: let a non-null error object win over a null result, and catch InvalidOperationException beside JsonException in ReadInbound. Recurrence: a classification test for each shape. Unchanged since round 1. Rationale: constructed trigger, no org server is known to send these shapes, recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs:252

Opportunity. StartupBanner_Should_SurviveSubsequentRefusals can fail intermittently. Trigger (produced, by scheduling under load): the child prints its banner at once, so the read loop can fault the session after Ready but before StartAsync checks the state. StartAsync then throws outside the test's assertions. Checked with one targeted command, because this race was suspected from reading the code: `dotnet run --file /tmp/amuru196-r2.svXN/race.cs`, which repeats the test's child and calls. StartAsync threw in 0 of 100 sequential starts, 1 of 480 with 24 in parallel, and 0 of 480 with 96 in parallel. Impact: a rare false red in the test run. The library is correct in that case, because the exception carries the banner and the JsonException. Fix: have the child read one line before it prints the banner, for example `input(); print('launcher banner', flush=True); input()`. The first send then triggers the fault, and the later send and notification still test the refusal path. Recurrence: the same ordering in any later test whose child faults the session. Rationale for wontfix: seen once in 1,060 starts and only under parallel load, so it should not hold the walk. Apply the one-line fix if it shows up in CI.

## Reviewer summary

Round 2 review of task 196 at 8ad544a: the fix pass resolves M1, M2 and M3, and no finding is open. The disposition is accepted-exceptions, with two nits marked wontfix (M4 and M5).

- M1 (bug) is fixed. A send or notification refused after a fault now throws with the bad line in the message and the original exception as InnerException.
- M2 (suggestion) is fixed. Inbound frames are now a closed class hierarchy, and only a result or an error can complete a request.
- M3 (suggestion) is fixed. The design document and the how-to guide both describe the fixed -32601 reply to server requests, and the how-to errors table covers malformed lines.
- M4 (nit) stays wontfix. Its trigger is constructed.
- M5 (nit) is new and wontfix. The new startup-banner test can fail intermittently, because the banner can fault the session before StartAsync returns.

I ran one targeted command, a throwaway runfile in /tmp that repeated the startup-banner case, to check the suspected race behind M5. StartAsync threw in 1 of 1,060 starts: 0 of 100 sequential, 1 of 480 with 24 in parallel, and 0 of 480 with 96 in parallel. That exception still carried the banner and its cause, so the library behaved correctly. All 3,177 later sends and notifications also carried both, which confirms the M1 fix.

I did not run the build, test or audit gates. The implementer's record covers the build, the three JSON-RPC runfiles (22, 28 and 14 passing), the analyzer runfile (24 passing) and the audit. It does not include a full `./bin/dev test` run, which is left to CI.

The goal restatement matches the task, so I recorded no misread. I added the review disposition to Results in work.md and left it unstaged. No product files changed.
