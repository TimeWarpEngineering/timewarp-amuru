# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 3c1ea6958c93c996a4bd287f1a9ca2eb5beee6fe..ab7779921fd87be4fc2fc327bf2651e84e261b31
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: .editorconfig:311

Opportunity. Four TWA0038 max_lines sections were obsolete after the builder deletions (dot-net.new.cs, dot-net.nu-get.cs, dot-net.workload.cs, dot-net.cli-smoke.cs). Fixed in 4e36515f: all four sections are deleted. The round 3 merge did not change .editorconfig.

### M2 — Severity: suggestion — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs:61

Opportunity. No test checked the nuget, tool and user-secrets sub-verb rows against real builder methods. Fixed in 4e36515f: DotNetSubVerbs_Should_MatchTheirGroupBuilders compares the rows with the public builder methods in both directions. The test is still present after the round 3 merge, and Results record the file passing with 8 tests on the merged tree.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.md:293

Opportunity (documentation drift). The Microsoft documentation list linked pages for removed builders. Fixed in 4e36515f: the list package, remove package and nuget verify links are deleted. The round 3 merge did not change this file.

### M4 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru-analyzers/typed-builder-table.cs:19

Opportunity. DotNetGapVerbs was out of order and its Design text was outdated. Fixed in 4e36515f: list comes before project, and the Design region says to move the verb of a builder with no org caller to this list. The round 3 merge did not change this file.

## Reviewer notes

Reviewed the delta 9c3c8a73..ab777992: the origin/master merge 7209c426 and two kitchen commits. The remerge diff shows one content conflict, in the Tools PublicAPI.Unshipped.txt, and only the conflict markers were removed. The file equals the union of both parents, 722 lines with no duplicates. The diff against the merged master commit 3c1ea695 contains only task 185 product files, so the merge dropped nothing from master. The files behind M1, M3 and M4 are unchanged since round 2. The M2 test file gained only master's Gh.Command exemption and its Design note. No reference to the seven deleted DotNet entry points remains outside the public API manifests. The implementer restatement matches the task, so there is no misread to record. The Results section covers this merge with a build, four targeted test files and an audit. Conclusion: no new findings, clean.
