# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 6d58d74c455197e01a9b092f6f7a40549af2b2a3..975898a36435f417ad6ad3258a4fac4e57e874a4
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.select-async.cs:74

Opportunity. The new stderr capture in CommandResult.SelectAsync (command-result.cs:749 and :765) has no test that runs a real process. Trigger (produced): a selector starts, writes to stderr and exits non-zero, for example fzf with an unknown option. The existing tests miss this path. NonzeroExit_Should_DistinguishMissAbortAndError uses CommandMock, which returns through CompleteMock before the pipes are built. MissingExecutable covers only the start-error catch. NonZeroExitWithoutValidation_Should_ReturnStdout never looks at stderr. Impact: if FinishCli went back to receiving string.Empty for stderr, every test would still pass, and FzfSelection.Error would fall back to 'fzf exited with code 2.' instead of the error text that RR-ghfzf-09 asks for. The code works today. I checked it with one targeted command, a throwaway runfile calling Fzf.Builder().FromInput(...).WithArguments("--no-such-option").SelectAsync() on fzf 0.75.0, which returned Failed with 'unknown option: --no-such-option'. Fix: extend NonZeroExitWithoutValidation_Should_ReturnStdout to run sh -c "echo selected; echo broken >&2; exit 2", and assert that LastOutput.Stderr is 'broken' and LastOutput.ExitCode is 2. Recurrence: that test.

### M2 — Severity: nit — Status: open

- Location: analysis/architecture/strongly-typed-commands.md:42

Opportunity (documentation drift). The multi-select example still calls .WithMulti(), which this change deletes, so a reader who copies it gets a compile error. Trigger (produced): the document in this repo as it stands. A search of the readme, skills, documentation and analysis folders found no other example that calls a deleted fzf method; the release notes that name FromCommand and FromFiles are history and should stay. Fix: replace .WithMulti() with .WithArgument("--multi"). Recurrence: recommendation T31 of task 173 already plans to compile the examples in the documents.

## Reviewer notes

Reviewed the full diff against origin/master: the fzf builder, FzfSelection, SelectWithFzf, the core CommandResult.SelectAsync change, the public API file, tests, readme and skill. Compared it with task.md, the restatement in work.md, and findings RR-ghfzf-09, 11 and 14 in task 173.

Correctness: every return path of CommandResult.SelectAsync sets LastOutput (null command, mock, start failure, normal finish, timeout), so the null-forgiving read in FzfBuilder.SelectAsync is safe. Caller cancellation and strict validation still throw, as before. Exit codes 0, 1 and 130 map to Selected, NoMatch and Cancelled, and everything else, including never-ran (-1) and timeout (124), maps to Failed with non-empty error text. Items come from stdout lines only and keep their spaces. A run against real fzf confirmed Failed, NoMatch and Selected.

Scope: the retained options are the eight ganda uses plus WithHeader and WithPreview. The wrong Design note, the UseStdin branch and ExtractFzfArguments are gone. The gh part of RR-ghfzf-14 belongs to T14, so leaving it out is right. The deleted tests covered only deleted methods. The shortened Design comment in shell-builder-analyzer.cs changes no test, and work.md gives the 500-line audit limit as the reason.

Consumers: the three ganda call sites in work.md are accurate, and no other org C# code in the master worktrees I searched uses the builder. The recorded gates cover the changed files, including the merge resolution.

Conclusion: no bugs. One missing regression test (M1) and one stale document example (M2) are open.
