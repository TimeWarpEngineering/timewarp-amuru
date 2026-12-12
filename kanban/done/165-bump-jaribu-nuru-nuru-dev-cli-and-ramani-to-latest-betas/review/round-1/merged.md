# Round 1 — merged findings
**Date:** 2026-12-12
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues

### M1 — Severity: nit — Status: wontfix
- File: kanban/in-progress/165-bump-jaribu-nuru-nuru-dev-cli-and-ramani-to-latest-betas/task.md (Requirements, Checklist "Tests pass")
- Description: The task requires the full test suite to pass. `## Results` ran four
  standalone runfiles and deferred the full `./bin/dev test` run to CI, but the checklist
  marks "Tests pass" done. A Jaribu bump touches every test file.
- Suggestion: Run the full suite, or rely on PR CI.
- Source: general
- Disposition notes: wontfix (reviewer/orchestrator). The gap is stated openly in
  `## Results`. The plain `ganda task work` merge waits for green CI, and CI runs the
  aggregate suite on the PR, so a red full suite cannot merge. A fix pass would only re-run
  what CI already gates.

## Evidence

No screenshots were listed under `evidence/` for this review. This is a package-version
bump with no UI.

## Duplicates / conflicts

- None (single reviewer).
