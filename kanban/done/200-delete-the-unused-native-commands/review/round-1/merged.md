# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3c1ea6958c93c996a4bd287f1a9ca2eb5beee6fe..5d281e082ca3391e45a6b8d1dfb1eef7d8b618cd
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt

Violation. Deleting the namespace TimeWarp.Amuru.Native.FileSystem breaks a current org consumer, and the task does not record it. Trigger (produced): timewarp-nuru/master/runfiles/Directory.Build.props:15 has <Using Include="TimeWarp.Amuru.Native.FileSystem" />, and nuru pins TimeWarp.Amuru 3.0.0-beta.18 in Directory.Packages.props:24. When nuru takes the package that contains this change, that global using names a missing namespace. Impact: runfiles/aot-benchmark.cs and runfiles/generate-internals-visible-to.cs stop compiling with CS0234. No code there calls a deleted member, so only the import breaks. This is read from the files, not run. The task 173 nativefs boundary review already noted the import, but work.md does not mention it and a search of nuru's to-do and in-progress cards found no task for it. Fix: do not restore the namespace. File a timewarp-nuru task to delete line 15 (the import is unused, so it can go before the bump), and name that task and the affected file in this task's ## Results. Recurrence: compile nuru's runfiles in its CI so a package bump reports a stale import.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: tests/timewarp-amuru/Directory.Build.props:61

Opportunity. The recorded validation does not cover the shared test change. Trigger (produced): this change removes two global usings (Native.FileSystem and the static Bash aliases) from the props file that every test runfile imports. ## Results records only direct.select-string.cs and direct.replace-in-files.cs. timewarp-amuru.slnx lists only the three source projects, so the recorded ./bin/dev build compiles no tests. Impact: nothing recorded shows that the other test files, including the Tail tests that share the Commands and Direct partial classes, still compile and pass. I searched the tests for the removed alias and type names and found no leftover use, so I expect no failure. Fix: run ./bin/dev test once and record the result under ### How to validate. Recurrence: record the aggregate suite whenever a shared test props file changes.

## Reviewer summary

I reviewed 5d281e08 against master. The deletion is correct and complete inside this repo, but two findings need a fix pass.

What I checked:
- **Removed code:** the file commands, aliases, folder and glob walk, dry-run preview and text `Commands` wrappers are gone. A search of source, tests, samples and tools found no leftover references.
- **Kept code:** the one-path `Direct.SelectString` and `Direct.ReplaceInFiles`, `Tail` and `PathResolver` remain. Both text methods now reject a directory, and each has a test for that.
- **Public API ledger:** every `*REMOVED*` line matches a shipped line, with no duplicates. No deleted member is left unmarked.
- **Ganda:** its three calls use only the kept overloads and options.
- **Goal restatement:** it matches the task, so there is no misread to record.

Findings:
- **M1 (bug):** timewarp-nuru's runfiles still import the deleted `TimeWarp.Amuru.Native.FileSystem` namespace. They will stop compiling when nuru takes the next Amuru package. The task 173 review had noted that import, but this task's `work.md` does not mention it and I found no nuru task for it.
- **M2 (suggestion):** the shared test props changed for every test file, but only two test files were recorded as run. `./bin/dev build` compiles no tests.

I ran no build, test or audit; this was a read of the diff, the code it reaches and the recorded results. I did not edit any files.

## Reviewer detail

fix pass needed for open findings M1, M2
