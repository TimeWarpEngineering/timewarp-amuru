# Write the execution methods, timeout and standard input once for all builders

## Description

The builders repeat 337 methods that only pass a call on, and not every builder has a timeout or standard input.

## Depends on

- 185
- 186
- 187
- 188

## Checklist

- [x] **RR-core-12:** Write the execution methods, timeout, grace period, standard input and validation once for every builder. See the constraint on how.
- [x] First prove the approach: call both paths below from the released packages against the new build.
- [x] Count the forwarding methods before and after.

## Constraints

- The tests run on released `TimeWarp.Jaribu` and `TimeWarp.Nuru` packages, compiled against an earlier Amuru. Jaribu calls `CaptureAsync` on `DotNet.Builder()` and Nuru calls it on `Shell.Builder()`. With extension members alone, those packages would not find the methods at run time.
- The review recommends a shared base class, as `GhCommandBuilder` has. The other way is extension members with the instance methods kept on `ShellBuilder` and `DotNetBuilder`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T19 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T19 in `repo-review/recommendations.md`, and RR-core-12 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
