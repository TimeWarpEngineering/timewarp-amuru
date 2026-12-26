# Let a failed dev build or test finish its reporting

## Description

A failed `dev build` or `dev test` exits at once, so its telemetry and failure banner are lost. A hang shows nothing, because output is printed only at the end. Several build settings also do nothing.

## Depends on

- 174

## Checklist

- [x] **RR-build-02:** A failed `dev build` or `dev test` exits before its telemetry and its failure banner. Set `Environment.ExitCode = 1` and return, as `verify-samples-command.cs` and `workflow-command.cs` do.
- [x] **RR-build-03:** Delete the four sections at `.editorconfig:306-327`. Correcting their case would relax rules the code already meets. Delete the RS0026 entry in `source/.editorconfig` too, or make it cover the files it is meant for.
- [x] **RR-build-04:** Stream child output instead of printing it at the end. Use `RunAsync`, which streams to the terminal and returns the exit code. The release steps already use it. `ProcessHelpers` then has no caller and can be deleted.
- [x] **RR-build-05:** Delete the AMURU0001 exception for DevCli files, which no longer need it. Delete the target and its comment.
- [x] **RR-build-08:** Delete the leftover settings and code the finding lists, move the three analyzer rules to the shipped file, and use one namespace.
- [x] Add `Environment.Exit` to `BannedSymbols.txt`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T7 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T7 in `repo-review/recommendations.md`, and RR-build-02, RR-build-03, RR-build-04, RR-build-05, RR-build-08 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
