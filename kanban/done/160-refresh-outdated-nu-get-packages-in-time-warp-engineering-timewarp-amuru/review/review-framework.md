# Review framework

## Budget (by-diff)

- Lines changed: 69
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope

**Date:** 2026-11-29
**Host task:** kanban/in-progress/160-refresh-outdated-nu-get-packages-in-time-warp-engineering-timewarp-amuru/
**Diff scope:** branch `task/160-refresh-outdated-nu-get-packages-in-time-warp` vs `master` (`Directory.Packages.props`, `source/Directory.Build.props`, kitchen `task.md`)
**Plan / brief:** bump four TimeWarp pins to published versions and cut `<Version>` 3.0.0-beta.12
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle (claude, claude-opus-5-5), session id not exposed

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks
- Prior rounds are immutable; new work goes in `round-(N+1)/`
