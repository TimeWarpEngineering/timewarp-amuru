# Review round 3 — merged

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 411f2569aa2da664d33ff4bb9e143cdaca6bbf10..2777d262244da57b837879b4266b452b22e493ca
- Round: 3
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

Violation, fixed in round 2. A request or notification sent after the session faulted lost the cause. ThrowIfRefused now throws JsonRpcSessionContext.Failure(...) when FaultException is set, so the message has the shortened line and InnerException has the cause. StartupBanner_Should_SurviveSubsequentRefusals covers it. The round 3 merge changed no JSON-RPC file, so the fix stands.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:13

Opportunity, fixed in round 2. JsonRpcInbound is a closed class hierarchy, only a Result or Error variant can complete a request, and only ServerRequest carries the raw server id. The departure from the checklist wording is recorded under Spec corrections in work.md. Unchanged by the round 3 merge.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/conceptual/design/json-rpc-support-design.md:36

Opportunity, documentation drift, fixed in round 2. The design document and the how-to guide describe the fixed -32601 'Method not found' reply to server requests, and the how-to errors table covers malformed lines. Unchanged by the round 3 merge.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:119

Violation, constructed. Some odd responses that used to fail only their own request now fault the whole session. Trigger (constructed): a response with both a null result and an error object, an error member that is not an object, or an error message with a lone surrogate escape. Impact: one odd response ends the session. Fix: let a non-null error object win over a null result, and catch InvalidOperationException beside JsonException in ReadInbound. Recurrence: a classification test for each shape. Rationale: constructed trigger, no org server is known to send these shapes, recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs:252

Opportunity. StartupBanner_Should_SurviveSubsequentRefusals can fail intermittently. Trigger (produced, by scheduling under load): the child prints its banner at once, so the session can fault before StartAsync checks the state, and StartAsync then throws outside the test's assertions. Impact: a rare false red in the test run; the library is correct in that case. Fix: have the child read one line before it prints the banner. Recurrence: the same ordering in any later test whose child faults the session. Rationale for wontfix: the round 2 probe saw it once in 1,060 starts and only under parallel load. Apply the one-line fix if it shows up in CI. No completed CI run has shown it so far; the current run is pending.

## Reviewer summary

Round 3 review of task 196 at 2777d26: no new findings and none open. The disposition stays accepted-exceptions, with M4 and M5 as wontfix nits.

The delta since round 2 is a merge of origin/master (411f256) to clear the conflict that turned the CI step red, plus a kanban landing commit. I compared the merge with git's automatic merge. Outside the kanban folder, the only hand-resolved file is `shell-builder-analyzer.cs`, and only its Design comments differ. The shortened comments match the tests they describe. The merge changed no JSON-RPC source, test or document, so the round 2 conclusions on M1, M2 and M3 still hold.

I did not run the build, test or audit gates. After the merge, the implementer recorded a clean build, the analyzer runfile at 24/24, and an audit of 45 checks with no warnings. The JSON-RPC runfiles were not rerun after the merge, and no full `./bin/dev test` run is recorded, so CI has to cover both.

Two things to watch on PR 183 (https://github.com/TimeWarpEngineering/timewarp-amuru/pull/183):
- CI was still pending on the pushed commit eeade05 when I last checked.
- GitHub shows the PR as conflicting. The conflict is only in this task's `work.md`. The local branch tip, 2777d26, merges cleanly with current origin/master (b4f982c), so pushing it should clear the conflict.

The goal restatement matches the task, so I recorded no misread. I updated the review disposition in `work.md` to three rounds and left it unstaged. No product files changed.
