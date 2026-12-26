# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 6d58d74c455197e01a9b092f6f7a40549af2b2a3..975898a36435f417ad6ad3258a4fac4e57e874a4
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/core/shell-builder.select-async.cs:74

Opportunity. The new stderr capture in CommandResult.SelectAsync (command-result.cs:749 and :765) has no test that runs a real process. Trigger (produced): a selector starts, writes to stderr and exits non-zero, for example fzf with an unknown option. The existing tests miss this path. NonzeroExit_Should_DistinguishMissAbortAndError uses CommandMock, which returns through CompleteMock before the pipes are built. MissingExecutable covers only the start-error catch. NonZeroExitWithoutValidation_Should_ReturnStdout never looks at stderr. Impact: if FinishCli went back to receiving string.Empty for stderr, every test would still pass, and FzfSelection.Error would fall back to 'fzf exited with code 2.' instead of the error text that RR-ghfzf-09 asks for. The code works today. I checked it with one targeted command, a throwaway runfile calling Fzf.Builder().FromInput(...).WithArguments("--no-such-option").SelectAsync() on fzf 0.75.0, which returned Failed with 'unknown option: --no-such-option'. Fix: extend NonZeroExitWithoutValidation_Should_ReturnStdout to run sh -c "echo selected; echo broken >&2; exit 2", and assert that LastOutput.Stderr is 'broken' and LastOutput.ExitCode is 2. Recurrence: that test.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: analysis/architecture/strongly-typed-commands.md:42

Opportunity (documentation drift). The multi-select example still calls .WithMulti(), which this change deletes, so a reader who copies it gets a compile error. Trigger (produced): the document in this repo as it stands. A search of the readme, skills, documentation and analysis folders found no other example that calls a deleted fzf method; the release notes that name FromCommand and FromFiles are history and should stay. Fix: replace .WithMulti() with .WithArgument("--multi"). Recurrence: recommendation T31 of task 173 already plans to compile the examples in the documents.

## Reviewer summary

Round 1 review of task 186 at 975898a. The implementation is correct and matches both the task and its restatement, so there is no misread to record. I found no bugs. Two small findings are open, one suggestion and one nit, and both need a fix pass.

**What the change does**
- The fzf builder is now one file with the ganda options, `WithHeader`, `WithPreview` and the new `WithArgument`/`WithArguments`.
- `FromCommand`, `FromFiles`, `FromStdin` and the options nobody calls are gone.
- `FzfBuilder.SelectAsync` returns an `FzfSelection` with status Selected, NoMatch, Cancelled or Failed.
- The core `CommandResult.SelectAsync` keeps its string return. It now records startup errors and stderr in `LastOutput`.

**Checks I ran**
- A throwaway runfile outside the repo ran `FzfBuilder.SelectAsync` against real fzf 0.75.0, to check the untested stderr path. An unknown option gave Failed with the text "unknown option: --no-such-option", a filter miss gave NoMatch, and a match kept its surrounding spaces.
- A shell run under a pseudo-terminal showed that fzf 0.75 draws its interface on the terminal device, not on stderr. The skill's advice to use `CaptureAsync` for custom output formats therefore works on this version.
- The three ganda call sites listed in `work.md` match ganda master.
- The branch merges with origin/master without conflicts.

I did not run the build, the test suite or the audit. The recorded gates in `work.md` cover the change.

**Open findings**
- **M1:** no test covers stderr captured from a real failing process.
- **M2:** an analysis document still shows the deleted `WithMulti()`.

## Reviewer detail

fix pass needed for open findings M1, M2
