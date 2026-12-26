# Check the cancellation token before every launch

## Description

A command whose token is already cancelled still starts, so a `git push` can take effect after it was cancelled. A selection that never started also looks the same as an empty one.

## Checklist

- [x] **RR-core-02:** Call `cancellationToken.ThrowIfCancellationRequested()` once after the null-command check, before mock matching, on all three launch paths. Do the same as the first line of `JsonRpcClientBuilder.StartAsync`, before `Started` is set.
- [x] **RR-core-04:** Record `CommandOutput.Empty(NeverRanExitCode)` with `Remember` in the catch. Keep the empty return value: task 111-001 chose it on purpose.
- [x] **RR-core-01:** Call the same non-zero check from `CompleteMock` for every mode except TTY, using the existing `throwOnStrictTimeout` argument (rename it to cover both).

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T4 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T4 in `repo-review/recommendations.md`, and RR-core-02, RR-core-04, RR-core-01 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
