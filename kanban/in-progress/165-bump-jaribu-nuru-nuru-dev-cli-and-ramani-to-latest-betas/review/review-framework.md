# Review framework

## Budget (by-diff)

- Lines changed: 152
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope

**Date:** 2026-12-12
**Host task:** kanban/in-progress/165-bump-jaribu-nuru-nuru-dev-cli-and-ramani-to-latest-betas/
**Diff scope:** branch `task/165-bump-jaribu-nuru-nuru-dev-cli-and-ramani-to-latest` vs `master` (c52712d product commit plus kanban moves)
**Plan / brief:** bump TimeWarp.Jaribu, TimeWarp.Nuru, TimeWarp.Nuru.DevCli, and TimeWarp.Ramani to the newest betas; bump Amuru `<Version>` to 3.0.0-beta.15; no release
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** reviewer claude-opus-5-5 (review oracle, ganda task work)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to
  the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the
  command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
