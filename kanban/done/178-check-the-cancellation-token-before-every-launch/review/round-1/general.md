# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: d7785c46336818f18b3b0787b9fd45496f215c11..4d7631dc6897c586adb4b5021666772f98f9bbdc
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings

No findings on this axis.

## Reviewer notes

Reviewed the product diff, the code it reaches, the task spec and goal restatement, the task 173 source findings (RR-core-01, RR-core-02, RR-core-04, T4), and the recorded results. No findings.

RR-core-02: the token check is the first line of TryExecuteMockAsync. All ten execution modes call it after their null-command check and before starting a process, so it covers the CliWrap, event-stream and TTY paths. It also runs before a mock call is recorded. TtyPassthroughAsync still refuses configured streams and pipelines first, which fits the spec. JsonRpcClientBuilder.StartAsync checks the token before setting Started, and it is the only caller of JsonRpcClient.StartAsync in source.

RR-core-04: the SelectAsync catch now records NeverRanExitCode and keeps the empty return value. Cancellation and CommandExecutionException still propagate.

RR-core-01: CompleteMock applies ThrowIfStrictNonZero in every mode except TTY. It throws before LastOutput is set, which matches the documented contract for real runs. Timeouts keep their existing behavior.

Tests: the old cancellation test accepted either outcome. Its replacement requires OperationCanceledException in all ten modes with zero recorded mock calls. Other new tests cover a missing executable on the three CommandResult launch styles, the JSON-RPC retry, the missing selector, and strict mock exit 7 including TTY. The strict non-zero mock test exercises CaptureAsync and TTY only; the other modes share the same CompleteMock call, confirmed by reading. Existing tests that cancel mid-run or use strict mock timeouts should not be affected.

Other: the two removed regions were empty, and the version bump to beta.19 follows the existing v3.0.0-beta.18 tag. The recorded results cover the changed behavior but not a full suite run, which is left to CI. No gates or targeted commands were run for this review.
