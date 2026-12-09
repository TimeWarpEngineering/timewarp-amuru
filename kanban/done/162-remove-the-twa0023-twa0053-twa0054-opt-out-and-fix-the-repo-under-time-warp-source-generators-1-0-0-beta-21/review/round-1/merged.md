# Round 1 — merged findings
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
- Description: The package-layout sentence still says core enforces XML docs (CS1591). This change adds `CS1591` to the root `Directory.Build.props` `<NoWarn>` and deletes every `///` comment under `source/`. An agent that follows AGENTS.md will put those comments back, and TWA0053 reports an XML doc comment that sits outside a Purpose, Design, or Open Questions region. The two texts use CS1591 in opposite ways.
- Suggestion: Change that sentence so it matches the recorded choice: CS1591 is silenced, and the shipped projects do not carry XML docs. Leave the docs deleted.
- Source: general
- Disposition notes: fixed in fix pass 2. AGENTS.md:15 now says CS1591 is silenced in the root `Directory.Build.props`, shipped projects carry no `///` XML docs because TWA0053 reports them, and a member's why goes in `#region Design`. Docs stay deleted.

## Duplicates / conflicts

- One reviewer. Nothing to collapse.

## Evidence

No screenshots were listed under evidence/. None were viewed.
