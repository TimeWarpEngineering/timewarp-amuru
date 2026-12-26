# Collect output lines in one place and delete unused core code

## Description

`RunAndCaptureAsync` loses the order, times and trailing blank lines that `CaptureAsync` keeps. Some core code has no user.

## Depends on

- 178

## Checklist

- [x] **RR-core-13:** `RunAndCaptureAsync` should collect lines the way `CaptureAsync` does. Share one line collector between both methods and add the terminal write to it. Delete the two string builders and `FinishCli`'s string overload where it is no longer used.
- [x] **RR-core-15:** Delete the code and public members the finding lists. Nothing uses them, and a breaking change is allowed while the package is in beta.
- [x] **RR-docs-09:** Delete `cliwrap-exit-code-tests/` and record the real cause. Delete the folder (9 files, 615 lines). Add one line to the Design of `command-result.cs`: every mode connects stdout and stderr, because CliWrap makes a child fail when its output is not connected. The Design does not say this today, so a later cleanup could remove a pipe that looks unused.
- [x] **RR-core-08:** A failed directory restore skips the script's `onExit`. Give the restore and the `onExit` call separate `try` blocks.
- [x] **RR-core-10:** A relative path override breaks when the current directory changes. Store `Path.GetFullPath(path)`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T23 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T23 in `repo-review/recommendations.md`, and RR-core-13, RR-core-15, RR-docs-09, RR-core-08, RR-core-10 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.

## Resume note

2026-12-26

```text
Master moved while this card waited to merge, and the pull request conflicts with it. Fetch and merge origin/master first, and resolve so that both changes stand: the merged tasks 177, 186 and 196 and this card's work. Regenerate or merge the public API files so that they match the merged code. Build, run the tests that cover the merged files, commit and push. Earlier review findings are fixed, so do not reopen them unless the merge brings one back.
```
