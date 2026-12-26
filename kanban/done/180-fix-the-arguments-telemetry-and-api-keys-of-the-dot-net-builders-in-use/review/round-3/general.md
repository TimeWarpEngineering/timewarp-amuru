# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: 7b9e6975a1d80761c2c3dcffa8ca321536953b16..35baa01f2fb934c9a1575c7fa5da0d364ee2aa5c
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs:233

Violation in round 1: no test showed that the API keys reach the child process. Fixed in c74ec23: the push and delete tests run the built command against a stand-in dotnet that exits non-zero unless the child sees the exact key values. The round 3 merge did not touch this file, so the fix stands.

### M2 — Severity: suggestion — Status: fixed

- Location: tools/dev-cli/telemetry.md:9

Opportunity in round 1: the telemetry docs did not mention the dotnet.build event or the cleared span tags. Fixed in c74ec23 in telemetry.md and dot-net.md. The merge did not touch either file. The verify-samples command that telemetry.md names as an example still calls DotNet.Build once per sample after the merge, so the text is still accurate.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.ms-build.cs:12

Opportunity in round 1: the Design regions did not record the query skip or the reason the keys go through the environment. Fixed in c74ec23 in dot-net.ms-build.cs and dot-net.nu-get.cs. The merge did not touch either file.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.nu-get.cs:162

Violation, constructed. An empty, whitespace or null key is no longer ignored. WithApiKey always sets the variable, so an empty string hides an inherited NUGET_API_KEY and null removes it. The same applies to :168 and :326. Trigger (constructed): a caller passes a blank key and relies on the inherited variable. Round 1 found no org caller that does this. Impact: the push would run without a usable key. Fix if it ever matters: ArgumentException.ThrowIfNullOrWhiteSpace. Recurrence: that guard. Rationale for wontfix: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the delta e90b0bc..35baa01, which is merge commit c200713 of master at 7b9e697 plus kanban commits. I compared the merge commit with git's own automatic merge of the two parents to isolate the hand edits. There are three: work.md, PublicAPI.Unshipped.txt and the Design region of shell-builder-analyzer.cs. The API file is the union of both sides with no conflict markers, and its WorktreeAddNewBranchAsync entry matches the merged source signature. The analyzer test edit removes comment text only and brings the file from 503 lines on master to 495, under the 500-line TWA0038 limit, without raising the limit or changing a test. This task's builder, test and telemetry doc files are identical to round 2. In source, samples, tools and tests, the remaining WithForce, WithNoDependencies and WithNoLogo definitions are on other builders, and the recorded build is clean. The fix pass 3 record covers the merge: build, three focused test files and audit. The implementer restatement still matches the task, so there is no misread to record. No new findings. M1, M2 and M3 stay fixed, and M4 stays wontfix. CI for c200713 was still pending at review time.
