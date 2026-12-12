# Round 1 — general
**Date:** 2026-12-12
**Scope reviewed:** branch vs `master`: `Directory.Packages.props`, `source/Directory.Build.props`, kanban move of task 165

## Summary

The change pins TimeWarp.Jaribu 1.0.0-beta.22, TimeWarp.Nuru and TimeWarp.Nuru.DevCli
4.0.0-beta.22, and TimeWarp.Ramani 1.0.0-beta.30 in central package management. It also moves
the Amuru `<Version>` from 3.0.0-beta.14 to 3.0.0-beta.15. No source call sites changed. No
other file in the repo pins the old versions: `rg "beta\.(20|21|29)"` outside `kanban/`
finds nothing. The only `#:package TimeWarp.Nuru` directive has no version. No release was
cut. The `## Results` record covers the build, the targeted Ramani and Jaribu tests,
verify-samples, check-version, outdated, and the dev CLI rebuild, and it says what Ramani
consumers see. Risk is low. The one gap is that the task requires the full test suite to
pass and the record defers that run to CI.

## Issues

### Issue 1 — Severity: nit
- File: kanban/in-progress/165-bump-jaribu-nuru-nuru-dev-cli-and-ramani-to-latest-betas/task.md (Requirements, Checklist "Tests pass")
- Description: The requirement says "the full test suite passes", and the checklist item
  "Tests pass" is ticked. `## Results` records that the full `./bin/dev test` was not run;
  only four standalone runfiles ran. A Jaribu bump touches every test file, so the recorded
  result does not cover the whole change. The record is honest about the gap. The
  restatement narrowed the requirement to "covering tests" (see `## Learnings`).
- Suggestion: Run the full suite, or rely on the PR CI aggregate run. A plain
  `ganda task work` waits for green CI before it merges.
- Status: open
