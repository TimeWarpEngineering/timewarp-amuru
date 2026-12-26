# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 305f1ea955d17156286ba17908f085085b472841..9c3c8a73750502d0c06754f0eb01412d4db1087b
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 2 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: .editorconfig:311

Opportunity. Four TWA0038 max_lines sections were obsolete after the builder deletions (dot-net.new.cs, dot-net.nu-get.cs, dot-net.workload.cs, dot-net.cli-smoke.cs). Fixed in 4e36515f: all four sections are deleted, so those paths use the default 500-line limit. The three remaining sections match the C# files still in line-cap-baseline.json.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs:61

Opportunity. No test checked the nuget, tool and user-secrets sub-verb rows against real builder methods. Fixed in 4e36515f: DotNetSubVerbs_Should_MatchTheirGroupBuilders reflects over DotNetNuGetBuilder, DotNetToolBuilder and DotNetUserSecretsBuilder and requires the sub-verbs and replacement text to equal the table rows. A missing row and a stale row both fail. Results record the file passing with 8 tests.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.md:293

Opportunity (documentation drift). The Microsoft documentation list linked pages for removed builders. Fixed in 4e36515f: the list package, remove package and nuget verify links are deleted, and every remaining link has a typed builder.

### M4 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-analyzers/typed-builder-table.cs:19

Opportunity. DotNetGapVerbs was out of order and its Design text was outdated. Fixed in 4e36515f: list now comes before project, and the Design region says to remove a builder with no org caller and move its verb to this list, citing task 173 decision 2 and task 185.

## Reviewer summary

Round 2 review of task 185 at 9c3c8a73. All four round 1 findings are fixed and I found no new problems, so the disposition is clean.

I reviewed the fix commit (4e36515f) and the merge of origin/master at dde0c4dc (5da507ff).
- M1: the four obsolete line-limit sections are gone from .editorconfig. The three that remain match the C# files still in line-cap-baseline.json.
- M2: a new test compares the nuget, tool and user-secrets analyzer rows with the public builder methods in both directions.
- M3: the three links for removed builders are gone from dot-net.md.
- M4: the gap verb list is back in order and its Design text explains why verbs are moved there.

The merge resolution is sound. Outside kanban, the branch differs from dde0c4dc only in task 185 files. Master has since moved on with the Tail work from task 198, and a read-only merge-tree against the current local origin/master found no conflict.

I ran no build, test or audit gates and relied on the recorded Results. They cover the build and audit on the merged tree, plus the analyzer table test (8 passed) from the fix pass. The full ./bin/dev test run is not recorded, so CI has to cover it. gh listed no pull request for this branch yet.

I added a Review disposition section to the Results in work.md and left it unstaged for the host.
