# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3db052729c40997bd3f001c0ecc30a61578a93d0..305f1ea955d17156286ba17908f085085b472841
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 2 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: .editorconfig:311

Opportunity. Four TWA0038 max_lines sections are obsolete after this change, but only their entries in line-cap-baseline.json were removed. Trigger (produced by this change): lines 311-316 and 319-320 still raise the limit for dot-net.new.cs (514, now 396 lines), dot-net.nu-get.cs (1093, now 338 lines), dot-net.workload.cs (1188, file deleted) and dot-net.cli-smoke.cs (510, now 344 lines). Impact: the comment above them says the sections are for the files in the baseline and that every other file keeps 500. That is no longer true, and dot-net.nu-get.cs could grow back to 1093 lines without a TWA0038 build error. One section also names a file that does not exist. Fix: delete these four sections and keep the three for files still in the baseline (command-result.cs, direct.replace-in-files.cs, workflow-command.cs). Recurrence: a ganda repo audit check (proposed) that every TWA0038 max_lines section names a file in line-cap-baseline.json.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs:67

Opportunity. The change replaces the verb-only nuget, tool and user-secrets rows with sub-verb rows that name nested methods, such as DotNet.NuGet().Locals(), DotNet.Tool().Uninstall() and DotNet.UserSecrets().List(). The drift test checks only the top-level method (NuGet, Tool, UserSecrets). Trigger: a later task removes or renames a nested method such as DotNetToolBuilder.Uninstall, or adds one without a row. Impact: every table test still passes while AMURU0001, an error, tells callers to use a method that does not exist, or never names the new one. This is the wrong advice the task set out to prevent. Fix: add a DotNet equivalent of EveryGhSubVerb_Should_BeAMethodOnItsGroup for the nuget, tool and user-secrets rows, mapping them to DotNetNuGetBuilder, DotNetToolBuilder and DotNetUserSecretsBuilder. Also check that each public method on those three types that returns a sub-builder has a row. Recurrence: that test.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.md:306

Opportunity (documentation drift). The Microsoft documentation list says option meanings match the dotnet CLI, but it still links pages for builders this change removed: dotnet list package (line 304), dotnet remove package (line 306) and dotnet nuget verify (line 308). Impact: a reader infers typed builders that no longer exist. Fix: delete the remove package and nuget verify links. Delete the list package link too, or keep it only as the reference for the DotNet.Builder().WithArguments("list", "package", ...) example. Recurrence: none needed beyond task 203, which compiles the document examples.

### M4 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-amuru-analyzers/typed-builder-table.cs:109

Opportunity. DotNetGapVerbs was in alphabetical order before this change. The new entries break that: project now comes before list, reference and remove. The Design region at line 21 also still says gap verbs have no typed builder yet and shrink as builders land, but this change grew the list on purpose by deleting builders without a caller. Impact: the list is harder to scan for duplicates, and the Design text no longer explains why watch, sln or workload is there. Fix: move list before project, and state in the Design region that a verb whose builder has no org caller belongs in this list (task 173 decision 2, task 185). Recurrence: none needed.

## Reviewer summary

Round 1 review of task 185 at 305f1ea9. The deletion itself is correct and complete. All seven DotNet builder files, their tests and their analyzer rows are gone, along with the listed NuGet, Tool, New and UserSecrets subcommands. The seven verbs are in DotNetGapVerbs.

I searched the org checkouts for C# callers of the removed entry points, subcommands and builder types and found none. The only UserSecrets calls in the results end in List(). Every *REMOVED* line in the Tools PublicAPI.Unshipped.txt has a matching line in PublicAPI.Shipped.txt. A read-only merge-tree against the local origin/master (36 commits ahead of the merge base) produced a merged tree. The implementer restatement matches the task, so there is no misread to record.

Four findings are open, none of them a runtime bug:
- M1 (suggestion): stale .editorconfig line-limit sections, including one for the deleted workload file.
- M2 (suggestion): no test checks the new DotNet sub-verb rows against real builder methods.
- M3 (nit): dot-net.md still links Microsoft pages for removed builders.
- M4 (nit): the gap verb list is out of order and its Design text is out of date.

I ran no build, test or audit gates. I relied on the recorded Results, which cover the build, every retained test file the change edits, the analyzer table test and the audit. The full ./bin/dev test run is not in that record, so CI has to cover it.

## Reviewer detail

fix pass needed for open findings M1, M2, M3, M4
