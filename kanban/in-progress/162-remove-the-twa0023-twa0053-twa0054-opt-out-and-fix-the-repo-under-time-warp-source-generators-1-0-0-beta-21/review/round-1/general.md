# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/162-remove-the-twa0023-twa0053-twa0054-opt-out-and-fix` vs `origin/master`

## Summary

The change removes the three task-162 severity lines for TWA0023, TWA0053, and TWA0054, renames internal identifiers so they end with the type name, deletes XML docs and restating comments, and keeps shipped public names with `[TypeStemIdentifier("Shipped public API name")]`. That attribute matches the beta.21 analyzer opt-out (simple name, non-empty reason). All 122 uses sit on public members. PublicAPI files are unchanged. Line-cap entries match the current file lengths and only move downward. The CS1591 silence is the choice the task allows, and `## Results` records the IntelliSense loss. The implementer restatement matches the task. One agent-guide sentence still says core enforces CS1591.

Recorded gates cover the build (0 warnings, 0 errors), sample compile, and the Jaribu aggregate (1,115 total, 1,114 passed, 1 skipped, 0 failed) plus two focused runfiles. This review did not re-run those gates. `ganda repo audit` stays on the open checklist for the host audit node. The hand edit to `.timewarp/suppression-baseline.json` drops the three TWA keys and adds `Directory.Build.props` / `CS1591`: 1, which matches the new `NoWarn` entry.

## Issues

### Issue 1 — Severity: suggestion
- File: AGENTS.md:15
- Description: The package-layout sentence still says core enforces XML docs (CS1591). This change adds `CS1591` to the root `Directory.Build.props` `<NoWarn>` and deletes every `///` comment under `source/`. An agent that follows AGENTS.md will put those comments back, and TWA0053 reports an XML doc comment that sits outside a Purpose, Design, or Open Questions region. The two texts use CS1591 in opposite ways.
- Suggestion: Change that sentence so it matches the recorded choice: CS1591 is silenced, and the shipped projects do not carry XML docs. Leave the docs deleted.
- Status: open
