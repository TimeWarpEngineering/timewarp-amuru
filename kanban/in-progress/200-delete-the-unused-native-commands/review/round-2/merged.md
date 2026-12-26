# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 5d281e082ca3391e45a6b8d1dfb1eef7d8b618cd..c275f4e3c7b31d92656ec5a028490220ecba9516
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt

Violation. Deleting the namespace TimeWarp.Amuru.Native.FileSystem breaks timewarp-nuru's runfiles when nuru takes the next Amuru package, because runfiles/Directory.Build.props:15 still imports it, and the task did not record that. Fixed: timewarp-nuru task 648 is published in nuru's to-do column. It deletes the import before the bump, verifies aot-benchmark.cs and generate-internals-visible-to.cs, and asks for both in CI compilation. ## Results in work.md names the task, the file and the CS0234 risk.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tests/timewarp-amuru/Directory.Build.props:61

Opportunity. The recorded validation did not cover the shared test props change. Fixed: ### How to validate now records all eight Native text runfiles, including every Tail file, with 135 passing cases (11+20+10+23+7+13+1+50). A search of the remaining tests found no use of the removed namespace or aliases. The record says the aggregate suite is left to PR CI, and the CI workflow pipeline runs clean, build, verify-samples and test.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: .editorconfig:313

Opportunity. The change leaves an obsolete line-limit override behind. Trigger (produced): .editorconfig:313-314 still sets dotnet_diagnostic.TWA0038.max_lines = 533 for tests/timewarp-amuru/single-file-tests/native/text/direct.replace-in-files.cs. This task shortened that file to 462 lines and removed its entry from .tools/timewarp/ganda/audit/line-cap-baseline.json. The comment above the block says the overrides are for the files in that baseline and that every other file keeps 500. Impact: the comment is now false for this file, and the analyzer lets it grow to 533 lines before it reports. The source-file-line-cap audit still caps it at 500, so the effect is small. Fix: delete lines 313 and 314. Task 185 deleted the matching overrides for the files it shortened. Recurrence: a proposed ganda repo audit check that every TWA0038.max_lines section has a line-cap-baseline.json entry. This was already present in round 1 and was missed there.

## Reviewer summary

I reviewed c275f4e3 against round 1's 5d281e08. Both earlier findings are fixed. I found one new nit, a leftover setting the deletion made obsolete, and it needs a two-line fix.

**Earlier findings**
- **M1 is fixed.** timewarp-nuru task 648 now exists in nuru's to-do column on GitHub. It covers deleting the unused import at `runfiles/Directory.Build.props:15` and checking both affected runfiles. `## Results` names the task, the file and the CS0234 risk.
- **M2 is fixed.** All eight Native text runfiles are recorded as passing, and the counts add up to 135. I found no removed namespace or alias in the other tests. The full suite was not run locally; the record leaves it to PR CI, whose pipeline does run the tests.

**Merge from master**
- The only conflict was in the line-cap baseline, and it was resolved correctly by dropping both obsolete entries.
- Outside the kanban folder, this task's change against master is line for line the same as in round 1. The other product changes came from task 185, which was reviewed separately.
- The public API files merged cleanly. Core has 187 `*REMOVED*` lines, 157 of them from this task, and each one matches a shipped line.

**New finding**
- **M3 (nit):** `.editorconfig` still allows `direct.replace-in-files.cs` 533 lines. The file is now 462 lines and this task removed its baseline entry, so the override should go too. Round 1 missed this.

The goal restatement still matches the task, so there is no misread to record. I ran no build, test or audit, and I edited no files. No PR is open for this branch yet, so there is no CI result.

## Reviewer detail

fix pass needed for open findings M3
