# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 305f1ea955d17156286ba17908f085085b472841..9c3c8a73750502d0c06754f0eb01412d4db1087b
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: .editorconfig:311

Opportunity. Four TWA0038 max_lines sections were obsolete after the builder deletions (dot-net.new.cs, dot-net.nu-get.cs, dot-net.workload.cs, dot-net.cli-smoke.cs). Fixed in 4e36515f: all four sections are deleted, so those paths use the default 500-line limit. The three remaining sections match the C# files still in line-cap-baseline.json.

### M2 — Severity: suggestion — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs:61

Opportunity. No test checked the nuget, tool and user-secrets sub-verb rows against real builder methods. Fixed in 4e36515f: DotNetSubVerbs_Should_MatchTheirGroupBuilders reflects over DotNetNuGetBuilder, DotNetToolBuilder and DotNetUserSecretsBuilder and requires the sub-verbs and replacement text to equal the table rows. A missing row and a stale row both fail. Results record the file passing with 8 tests.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.md:293

Opportunity (documentation drift). The Microsoft documentation list linked pages for removed builders. Fixed in 4e36515f: the list package, remove package and nuget verify links are deleted, and every remaining link has a typed builder.

### M4 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru-analyzers/typed-builder-table.cs:19

Opportunity. DotNetGapVerbs was out of order and its Design text was outdated. Fixed in 4e36515f: list now comes before project, and the Design region says to remove a builder with no org caller and move its verb to this list, citing task 173 decision 2 and task 185.

## Reviewer notes

Reviewed the delta since round 1 (305f1ea9..9c3c8a73): the fix commit 4e36515f, the merge of origin/master 5da507ff, and the kanban landing commits.

Fixes: M1 to M4 are each resolved in the code. The new sub-verb test filters out the fluent methods that return the group type itself, then compares the remaining methods that return a builder with the table rows. I compared the public methods on the three group builders with the rows by reading them, and they agree: Push and Locals; Install, Uninstall, Run and Restore; List.

Document deletions in the fix commit: four documents were removed to match task 183. They are also absent on origin/master, and no file outside kanban links to them.

Merge: the only file with a combined diff is this task's work.md. The root overview stays deleted, as master has it. The net change against dde0c4dc outside kanban is 36 files, all belonging to this task. A read-only merge-tree against the current local origin/master (beaf2dae) found no conflict.

Leftover references: removed builder names appear outside kanban and the public API manifests only in release notes for past versions, which are history. All 706 *REMOVED* lines in the Tools manifest match a line in PublicAPI.Shipped.txt, and the change adds no other public API lines.

Spec: the implementer restatement still matches the task, so there is no misread to record.

Recorded gates: Results cover the build and audit on the merged tree, and the changed test files before the merge. The full test run is not recorded and is left to CI. I ran no gates and no targeted test command.

Conclusion: no open findings.
