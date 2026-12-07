# Round 1 — general
**Date:** 2026-12-07
**Scope reviewed:** branch `task/161-adopt-time-warp-source-generators-1-0-0-beta-21` vs `master` (three-dot), product commit `c7bba15`, plus the kitchen `## Goal (implementer restatement)`, `## Results`, and `### How to validate`.

## Summary

The pin moves `TimeWarp.SourceGenerators` from 1.0.0-beta.17 to 1.0.0-beta.21, and `.editorconfig` under `[*.cs]` has the task's three `none` lines, one per rule, each naming task 162, with no older severity line. The restatement matches the original task: those three findings stay for task 162, and the build still has to pass. beta.21 also enforces TW0007 and TWA0055, which are not in that block. File-level usings moved into each project's `global-usings.cs` (and the `#:include`d fake seam is fully qualified). `GhJsonCommandBuilder.AppendSharedArguments` calls its empty base. `CapturedOutput` drops the span `Write` override so the locked `Write(byte[], int, int)` stays the single write. `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` move to 4.0.0-beta.20, which the Notes allow, and `workflow-command.cs` follows that release's renamed `PackagesArtifactOutcome` members. The recorded build, the aggregate runfile compile, and the runfiles that cover the two behavior edits are enough for this diff. No misread, so `## Learnings` is unchanged.

## Issues

None.
