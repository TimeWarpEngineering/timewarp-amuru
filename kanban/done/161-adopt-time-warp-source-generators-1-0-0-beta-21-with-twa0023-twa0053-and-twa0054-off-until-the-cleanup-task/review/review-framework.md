# Review framework — task 161

**Date:** 2026-12-07
**Host task:** kanban/in-progress/161-adopt-time-warp-source-generators-1-0-0-beta-21-with-twa0023-twa0053-and-twa0054-off-until-the-cleanup-task/
**Diff scope:** branch `task/161-adopt-time-warp-source-generators-1-0-0-beta-21` vs `master` (three-dot). Product commit `c7bba15`. 194 lines, 33 files.
**Plan / brief:** Pin `TimeWarp.SourceGenerators` at 1.0.0-beta.21 and switch TWA0023, TWA0053, and TWA0054 off in `.editorconfig` until task 162. Do not fix those three rules here. Notes allow other stale pins in the same change when they build clean.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** implementer session e00f10e9-39fc-4195-8931-de4b16e5d629 (claude-opus-5-5). Review oracle: Grok 4.7 in Cursor; this node was not given a separate vendor session id.

## Budget (by-diff)

- Lines changed: 194
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
