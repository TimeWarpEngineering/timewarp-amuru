# Review framework

## Budget (by-diff)

- Lines changed: 137
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope

**Date:** 2026-12-10
**Host task:** kanban/in-progress/164-update-cli-wrap-to-3-11-0-and-bump-the-amuru-version/
**Diff scope:** branch `task/164-update-cli-wrap-to-3-11-0-and-bump-the-amuru` vs `master`
**Plan / brief:** CliWrap 3.10.5 → 3.12.0, Amuru `<Version>` 3.0.0-beta.13 → 3.0.0-beta.14, no release
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle (claude, model claude-opus-5-5), headless `ganda task work`

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Re-verify claims by reading the diff and the kitchen `## Results` / `### How to validate`
- No full build, test run, audit, or hooks; those belong to the recorded results, the host audit node, and CI
- Prior rounds are immutable; new work goes in `round-(N+1)/`
