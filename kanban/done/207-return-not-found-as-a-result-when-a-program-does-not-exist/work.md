## Session

2026-12-27 · Task 207 · Implementer
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T23:27:42Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 3603b61b-7257-45b7-8efe-ac0618a13ac9, max-turns 80, artifacts verdict.json — 2026-12-26T23:29:55Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T23:38:12Z

## Goal (implementer restatement)

- Return "not found" as a result when a program does not exist.
- RR-x-07: Each caller handles a missing program by hand, and two forgot.
- T65 adds the result to TimeWarp.Amuru.
- T66 deletes the 16 catches in 11 files.
- T12 and T24 fix the two callers that forgot and do not wait for this.
- Check that each place still looks as described before changing it. The review read snapshot 1bd08a7dd.
- Change only what this card names. Stop before a release.

- Round 1 fix pass covers the missing gh verdict, CommandMock parity, strict selector validation and the result documentation.

## Review

- Round 1: Blocked — open M1, M2, M3, M4
- Round 2: Done
## Notes

The existing capture and pipeline tests expected an exception even with validation disabled. The README described the same behavior. The Nuru caller cleanup belongs to T66, with RR-hosts-03 and RR-package-05 handled independently.

## Results

Amuru now reports a missing executable through `CommandOutput.NotFound` under default validation. The result carries the launch diagnostic in `Stderr` and uses the existing `NeverRanExitCode` (-1). A normal child failure or an empty command leaves the flag false. Strict validation propagates the launch exception, with TTY passthrough retaining its result-only behavior. The release workflow uses this flag to distinguish a missing GitHub CLI from a failed request. Tests can simulate a missing executable with `CommandMock.Setup("tool").ProgramNotFound()`.

### How to validate

- Smoke with `await Shell.Builder("nonexistentcommand12345").CaptureAsync()` and repeat with `.WithZeroExitCodeValidation()` before capture.
- Expect a failed result with `NotFound` true, exit -1 and the program name in stderr by default. Expect a Win32Exception under strict validation.
- Smoke the private `LocateCiRunAsync` step with a mocked HEAD and `gh run list`. Expect `GhUnavailable` for `ProgramNotFound()` and `GhFailed` with the diagnostic for exit 1. Both passed in a temporary reflection harness against the rebuilt dev CLI. No release ran.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-mock.cs` passed 23/23.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.capture-async-errors.cs` passed 13/13.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.pipe.cs` passed 14/14.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.select-async.cs` passed 6/6.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.cancellation.cs` passed 8/8.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/fzf-command/fzf-builder.select-async.cs` passed 4/4.
- `ganda repo audit --fix` passed 47 checks with zero failures and two warnings (`pull-request-id-token` and `written-paths`).

### Review disposition

- Two rounds, one `general` reviewer (effort 1, then 2).
- Final counts: 1 bug and 3 suggestions, all fixed. None open, none wontfix.
- Disposition: clean. M1 to M4 were fixed in ea8c1f18, and round 2 raised no new findings.
- Records: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.
