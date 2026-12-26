# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 5d281e082ca3391e45a6b8d1dfb1eef7d8b618cd..c275f4e3c7b31d92656ec5a028490220ecba9516
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt

Violation. Deleting the namespace TimeWarp.Amuru.Native.FileSystem breaks timewarp-nuru's runfiles when nuru takes the next Amuru package, because runfiles/Directory.Build.props:15 still imports it, and the task did not record that. Fixed: timewarp-nuru task 648 is published in nuru's to-do column. It deletes the import before the bump, verifies aot-benchmark.cs and generate-internals-visible-to.cs, and asks for both in CI compilation. ## Results in work.md names the task, the file and the CS0234 risk.

### M2 — Severity: suggestion — Status: fixed

- Location: tests/timewarp-amuru/Directory.Build.props:61

Opportunity. The recorded validation did not cover the shared test props change. Fixed: ### How to validate now records all eight Native text runfiles, including every Tail file, with 135 passing cases (11+20+10+23+7+13+1+50). A search of the remaining tests found no use of the removed namespace or aliases. The record says the aggregate suite is left to PR CI, and the CI workflow pipeline runs clean, build, verify-samples and test.

### M3 — Severity: nit — Status: open

- Location: .editorconfig:313

Opportunity. The change leaves an obsolete line-limit override behind. Trigger (produced): .editorconfig:313-314 still sets dotnet_diagnostic.TWA0038.max_lines = 533 for tests/timewarp-amuru/single-file-tests/native/text/direct.replace-in-files.cs. This task shortened that file to 462 lines and removed its entry from .tools/timewarp/ganda/audit/line-cap-baseline.json. The comment above the block says the overrides are for the files in that baseline and that every other file keeps 500. Impact: the comment is now false for this file, and the analyzer lets it grow to 533 lines before it reports. The source-file-line-cap audit still caps it at 500, so the effect is small. Fix: delete lines 313 and 314. Task 185 deleted the matching overrides for the files it shortened. Recurrence: a proposed ganda repo audit check that every TWA0038.max_lines section has a line-cap-baseline.json entry. This was already present in round 1 and was missed there.

## Reviewer notes

Reviewed the delta from 5d281e08 to c275f4e3: the M1 and M2 record changes, the merge of origin/master (which brought in task 185), the resume note and the cleared blocker. Also re-read the remaining SelectString and ReplaceInFiles source files.

Earlier findings: M1 is fixed by published timewarp-nuru task 648 and the note in ## Results. M2 is fixed by the recorded run of all eight Native text runfiles, with the aggregate suite left to PR CI.

Merge: the only textual conflict was line-cap-baseline.json, and dropping both entries is correct because both files are now under the cap. Outside kanban, the task's diff against master has the same added and removed lines as in round 1, so the merge neither lost nor added product changes. In both packages every *REMOVED* line matches a shipped line, with no duplicates (187 in core, of which 30 were already on master, and 706 in tools). That agrees with the 157 stated in ## Results.

Correctness: both text methods compile the pattern at the call, accept only an existing file, and reject a directory before opening anything. The atomic write, backup, encoding and symlink paths are sound. No reference to a deleted type or alias remains in source, tests, samples or tools.

Obsolete leftovers: one, the TWA0038 line-limit override for direct.replace-in-files.cs in .editorconfig (M3).

The goal restatement matches the task. No build, test or audit was run. Conclusion: the deletion is sound, and M3 is a two-line deletion that needs a fix pass.
