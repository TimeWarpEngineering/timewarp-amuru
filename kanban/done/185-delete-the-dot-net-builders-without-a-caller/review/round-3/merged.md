# Review round 3 — merged

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 3c1ea6958c93c996a4bd287f1a9ca2eb5beee6fe..ab7779921fd87be4fc2fc327bf2651e84e261b31
- Round: 3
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

Opportunity. Four TWA0038 max_lines sections were obsolete after the builder deletions (dot-net.new.cs, dot-net.nu-get.cs, dot-net.workload.cs, dot-net.cli-smoke.cs). Fixed in 4e36515f: all four sections are deleted. The round 3 merge did not change .editorconfig.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs:61

Opportunity. No test checked the nuget, tool and user-secrets sub-verb rows against real builder methods. Fixed in 4e36515f: DotNetSubVerbs_Should_MatchTheirGroupBuilders compares the rows with the public builder methods in both directions. The test is still present after the round 3 merge, and Results record the file passing with 8 tests on the merged tree.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.md:293

Opportunity (documentation drift). The Microsoft documentation list linked pages for removed builders. Fixed in 4e36515f: the list package, remove package and nuget verify links are deleted. The round 3 merge did not change this file.

### M4 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-analyzers/typed-builder-table.cs:19

Opportunity. DotNetGapVerbs was out of order and its Design text was outdated. Fixed in 4e36515f: list comes before project, and the Design region says to move the verb of a builder with no org caller to this list. The round 3 merge did not change this file.

## Reviewer summary

Round 3 review of task 185 at ab777992. The delta since round 2 is the merge of origin/master (7209c426) plus kitchen files. I found no new problems, and M1 to M4 stay fixed, so the disposition is clean.

The merge had one conflict, in the Tools PublicAPI.Unshipped.txt. I compared the result with both parents: it is their exact union, 722 lines with no duplicates. It keeps the *REMOVED* DotNet lines and both Gh.Command additions from task 187. Outside kanban, the branch differs from the merged master commit only in task 185 files. No conflict markers remain, and the merge did not bring back any use of the seven deleted DotNet entry points.

The analyzer table test now holds both changes: the DotNet sub-verb check from this task and the Gh.Command exemption from master. The local origin/master is three commits ahead with kanban files only, and a read-only merge-tree against it shows no conflict.

I ran no build, test or audit gates. The recorded Results for this merge cover the build, four targeted test files and the audit. The full ./bin/dev test run is not recorded, so CI has to cover it. CI on PR 188 (https://github.com/TimeWarpEngineering/timewarp-amuru/pull/188) was still running on 7209c426 when I checked, so the PR is not yet shown green.

I updated the Review disposition section in work.md for round 3 and left it unstaged for the host.
