# Decide timeout and strict-exit results in one place

## Description

Two code paths decide how a command ends, and they can disagree about a timeout or a strict exit code. A tested state machine for this exists, but only in the tests.

## Depends on

- 191
- 195

## Checklist

- [x] **RR-core-11:** Benchmark `CaptureAsync` on `true` with the completion machine driving it and without. Record both numbers.
- [ ] If the machine costs no measurable time per command, move it into `core/`, add the abandoned-stream signal and the drain deadline it lacks, let both runners feed it, and delete the flags and catch filters it replaces. That closes RR-core-05, RR-core-06 and RR-core-14.
- [x] If it does cost time, leave it in the tests and fix the three on their own. RR-core-05: read `command.Validation` in `ThrowIfStrictNonZero`. RR-core-06: decide in the catch with a local flag. RR-core-14: carry the limit and the grace period as one value.
- [x] Record the numbers and the choice in `work.md` and in the Design region.

## Constraints

- Steven's decision: benchmark first, then decide on the result.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T30 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T30 in `repo-review/recommendations.md`, and RR-core-11 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
