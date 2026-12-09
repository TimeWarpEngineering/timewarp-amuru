# Round 2 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: suggestion — Status: fixed
- File: AGENTS.md:15
- Description: Round 1: the package-layout sentence still said core enforces XML docs (CS1591) after the task silenced that warning and deleted the `///` comments. Round 2: `dd43f4e` replaces that sentence. It says CS1591 is silenced in the root `Directory.Build.props`, shipped projects carry no `///` XML docs because TWA0053 reports a comment outside a Purpose, Design, or Open Questions region, and a member's why goes in `#region Design` as a `- Member: text` bullet. That matches the `NoWarn` entry and the Design-region bullets in source.
- Suggestion: none remaining.
- Source: general
- Disposition notes: fixed in fix pass 2, commit `dd43f4e`. Re-verified in round 2 by reading `AGENTS.md` and `Directory.Build.props`. No new findings on the delta.

## Duplicates / conflicts

- One reviewer. M1 is the only id. Nothing new to collapse.

## Evidence

No screenshots were listed under evidence/. None were viewed.
