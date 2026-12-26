# Replace the seven `TestSkipped` calls with the new skip

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- TimeWarpEngineering/timewarp-jaribu#099

This waits for the next release of `TimeWarp.Jaribu` with the tasks above in it. Steven decides about releases.

## Checklist

- [ ] **RR-runner-09:** Runtime skip; `TestSkipped` prints SKIPPED and the test passes.

## What to do

- Move the calls to the new skip in the same change that updates the Jaribu package, because the old method is gone.
- The challenger did not reopen these seven sites. Search for them again first.

## Findings

### RR-runner-09

- **Where:** `test-helpers.cs:39-43`
- **Fix:** add a runtime skip, such as `TestRunner.Skip(reason)`, which throws a type the outcome
  mapping turns into Skipped. Move the seven amuru sites to it and delete `TestSkipped`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot b64f65aa9.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T6 of the repository review in TimeWarpEngineering/timewarp-jaribu#094. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
