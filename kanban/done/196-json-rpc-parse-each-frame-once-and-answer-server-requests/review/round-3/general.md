# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 411f2569aa2da664d33ff4bb9e143cdaca6bbf10..2777d262244da57b837879b4266b452b22e493ca
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/json-rpc/json-rpc-client.cs:322

Violation, fixed in round 2. A request or notification sent after the session faulted lost the cause. ThrowIfRefused now throws JsonRpcSessionContext.Failure(...) when FaultException is set, so the message has the shortened line and InnerException has the cause. StartupBanner_Should_SurviveSubsequentRefusals covers it. The round 3 merge changed no JSON-RPC file, so the fix stands.

### M2 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:13

Opportunity, fixed in round 2. JsonRpcInbound is a closed class hierarchy, only a Result or Error variant can complete a request, and only ServerRequest carries the raw server id. The departure from the checklist wording is recorded under Spec corrections in work.md. Unchanged by the round 3 merge.

### M3 — Severity: suggestion — Status: fixed

- Location: documentation/conceptual/design/json-rpc-support-design.md:36

Opportunity, documentation drift, fixed in round 2. The design document and the how-to guide describe the fixed -32601 'Method not found' reply to server requests, and the how-to errors table covers malformed lines. Unchanged by the round 3 merge.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru/json-rpc/json-rpc-frames.cs:119

Violation, constructed. Some odd responses that used to fail only their own request now fault the whole session. Trigger (constructed): a response with both a null result and an error object, an error member that is not an object, or an error message with a lone surrogate escape. Impact: one odd response ends the session. Fix: let a non-null error object win over a null result, and catch InvalidOperationException beside JsonException in ReadInbound. Recurrence: a classification test for each shape. Rationale: constructed trigger, no org server is known to send these shapes, recorded once; does not block.

### M5 — Severity: nit — Status: wontfix

- Location: tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs:252

Opportunity. StartupBanner_Should_SurviveSubsequentRefusals can fail intermittently. Trigger (produced, by scheduling under load): the child prints its banner at once, so the session can fault before StartAsync checks the state, and StartAsync then throws outside the test's assertions. Impact: a rare false red in the test run; the library is correct in that case. Fix: have the child read one line before it prints the banner. Recurrence: the same ordering in any later test whose child faults the session. Rationale for wontfix: the round 2 probe saw it once in 1,060 starts and only under parallel load. Apply the one-line fix if it shows up in CI. No completed CI run has shown it so far; the current run is pending.

## Reviewer notes

Reviewed the delta since round 2: merge commit eeade05 (origin/master 411f256 into the task branch) and kanban commit 2777d26. I compared the merge with git's automatic merge of the same parents. The only differences are this task's work.md and the Design comments in shell-builder-analyzer.cs, where the resolution keeps master's compact text and rewords one bullet to say that argument two is the gh sub-verb. That matches GhSubVerbLaterInTheLine_Should_MatchOnlyTheSecondArgument. No assertion or executable line changed in the resolution, and no conflict markers remain.

No JSON-RPC source, test or document changed in the merge, so M1, M2 and M3 stay fixed and M4 and M5 stay wontfix. Outside the kanban folder, the branch differs from master only in this task's files. The other product changes in the delta came from master through their own tasks and were not reviewed here.

The recorded post-merge validation covers the build, the analyzer runfile and the audit. The JSON-RPC runfiles were not rerun after the merge, which is acceptable because none of their files changed and CI runs the suite. GitHub reports PR 183 as conflicting at the pushed commit eeade05, only in this task's work.md. The local tip merges cleanly with current origin/master. There are no new findings and none are open.
