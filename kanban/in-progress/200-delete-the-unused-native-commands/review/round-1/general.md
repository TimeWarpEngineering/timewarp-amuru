# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3c1ea6958c93c996a4bd287f1a9ca2eb5beee6fe..5d281e082ca3391e45a6b8d1dfb1eef7d8b618cd
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: source/timewarp-amuru/public-api/PublicAPI.Unshipped.txt

Violation. Deleting the namespace TimeWarp.Amuru.Native.FileSystem breaks a current org consumer, and the task does not record it. Trigger (produced): timewarp-nuru/master/runfiles/Directory.Build.props:15 has <Using Include="TimeWarp.Amuru.Native.FileSystem" />, and nuru pins TimeWarp.Amuru 3.0.0-beta.18 in Directory.Packages.props:24. When nuru takes the package that contains this change, that global using names a missing namespace. Impact: runfiles/aot-benchmark.cs and runfiles/generate-internals-visible-to.cs stop compiling with CS0234. No code there calls a deleted member, so only the import breaks. This is read from the files, not run. The task 173 nativefs boundary review already noted the import, but work.md does not mention it and a search of nuru's to-do and in-progress cards found no task for it. Fix: do not restore the namespace. File a timewarp-nuru task to delete line 15 (the import is unused, so it can go before the bump), and name that task and the affected file in this task's ## Results. Recurrence: compile nuru's runfiles in its CI so a package bump reports a stale import.

### M2 — Severity: suggestion — Status: open

- Location: tests/timewarp-amuru/Directory.Build.props:61

Opportunity. The recorded validation does not cover the shared test change. Trigger (produced): this change removes two global usings (Native.FileSystem and the static Bash aliases) from the props file that every test runfile imports. ## Results records only direct.select-string.cs and direct.replace-in-files.cs. timewarp-amuru.slnx lists only the three source projects, so the recorded ./bin/dev build compiles no tests. Impact: nothing recorded shows that the other test files, including the Tail tests that share the Commands and Direct partial classes, still compile and pass. I searched the tests for the removed alias and type names and found no leftover use, so I expect no failure. Fix: run ./bin/dev test once and record the result under ### How to validate. Recurrence: record the aggregate suite whenever a shared test props file changes.

## Reviewer notes

Reviewed the whole diff from master to 5d281e08, the remaining Native source files, the two rewritten text test files, the public API ledger, the documentation, the audit baselines, the task 173 decisions behind this task, and org consumers under the local worktrees.

Correctness: SelectString and ReplaceInFiles still compile the pattern before enumeration starts, and still raise path errors during enumeration as before. TextFiles.RequireExisting now accepts files only, so a directory raises FileNotFoundException and no child is read or written. The message says 'Path not found' even when the directory exists; that is documented and tested, so it is not a finding. The atomic write, backup, encoding, newline and symlink paths are unchanged apart from removing dry run and the synchronous copies.

Completeness: no reference to a deleted type or alias remains in source, tests, samples or tools. Every *REMOVED* line matches a shipped line, there are no duplicates, and the only Native entries left are the kept members. The baseline edits only drop entries for deleted files and the shortened test, so no check was weakened. The deleted tests covered deleted code.

Consumers: ganda uses only the one-path overloads with Multiline and MaxReplacements, and all of those stay. timewarp-nuru still imports the deleted namespace (M1).

Record: the build does not compile tests, and only two test files were recorded after a change to the props file shared by all tests (M2).

The documentation matches the code. The goal restatement matches the task, so there is no misread. Conclusion: the deletion is sound; M1 and M2 need a fix pass.
