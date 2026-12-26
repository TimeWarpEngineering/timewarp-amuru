# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 923db36a27ca4d0cb13bb52ee2684f0b1e981ba6..5a063ee6717146288a4ab85f089573153445fe16
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/tool-location.cs:20

Opportunity. ToolLocation leaves out the manifest, so the install and uninstall builders still build a location and manifest pair that the SDK rejects. Trigger: `.WithLocation(ToolLocation.Path("./tools")).WithToolManifest("./dotnet-tools.json")`, or the same with `Global()`. Evidence, from one targeted command run to confirm this suspicion (SDK 11.0.101): `dotnet tool uninstall NotARealPackage.Amuru.Test --tool-path <dir> --tool-manifest <file>` and the `--global` form both exit 1 with "Specifying the tool manifest option (--tool-manifest) is only valid with the local option (--local or the default)." The `--local` form gets past that check. Impact: the task's aim is types that exclude what dotnet rejects, and this pair still compiles. Two tests rewritten in this change also assert a rejected command as the expected output: InstallFluentConfiguration_Should_BuildCompleteCommand (tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.tool.cs:51) and the uninstall test near line 206 of the same file. Fix: let the local choice own the manifest, for example `ToolLocation.Local(string? manifest = null)` that emits `--local` and, when given, `--tool-manifest <path>`. Delete WithToolManifest from DotNetToolInstallBuilder and DotNetToolUninstallBuilder, leave Tool().Restore() as it is, and update those two tests, the PublicAPI files and dot-net.md. Recurrence: the compiler rejects the pair.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: readme.md:362

Opportunity, documentation drift. The readme says "`WithRepo`, `WithJson`, `WithJq`, and `WithLimit` are on the builders whose `gh` command takes them". This change removed WithJq from GhJsonCommandBuilder, so only Gh.Api(...) still has it. Trigger: a reader writes `Gh.Run().List().WithJson("name").WithJq(".[].name")`. Impact: it does not compile, and the readme never mentions the replacement. gh.md was updated but the readme was not. Fix: say that the list and view builders take the filter as `WithJson(["name"], ".[].name")` and that WithJq is on Gh.Api only. In the example at readme.md:368, change `View("42")` to `View(42)` to show the new number overload. Recurrence: the documentation-examples test compiles code blocks, but this is prose, so no existing check covers it.

## Reviewer summary

Round 1 review of task 193 at 5a063ee6. The change does what all four checklist items ask. The goal restatement repeats the checklist word for word, so there is no misread to record. No bugs found. Two findings are open and need a fix pass.

M1 (suggestion): the new ToolLocation still lets a caller combine `--tool-path` or `--global` with `--tool-manifest`. The SDK rejects both pairs, and two tests this change rewrote assert such a command as the expected output.

M2 (nit): readme.md still says WithJq is on the list and view builders, where this change removed it.

I ran no build, full test run or audit; those rest on the recorded results. That record covers a clean build, every test file the change edited, and the audit. It does not include a full `./bin/dev test` run, so that is left to CI.

I ran two targeted SDK checks:
- `dotnet new console --dry-run --verbosity detailed`, because its help text omits `detailed`. The SDK accepts it, so the shared Verbosity enum is fine there.
- `dotnet tool uninstall` of a package that does not exist, with each location plus `--tool-manifest`. This confirmed M1.

The branch is 11 commits behind master. A read-only merge-tree check reported no conflicts.

## Reviewer detail

fix pass needed for open findings M1, M2
