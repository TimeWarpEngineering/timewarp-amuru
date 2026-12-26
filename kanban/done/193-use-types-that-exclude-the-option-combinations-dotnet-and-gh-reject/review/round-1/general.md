# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 923db36a27ca4d0cb13bb52ee2684f0b1e981ba6..5a063ee6717146288a4ab85f089573153445fe16
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru-tools/dot-net-commands/tool-location.cs:20

Opportunity. ToolLocation leaves out the manifest, so the install and uninstall builders still build a location and manifest pair that the SDK rejects. Trigger: `.WithLocation(ToolLocation.Path("./tools")).WithToolManifest("./dotnet-tools.json")`, or the same with `Global()`. Evidence, from one targeted command run to confirm this suspicion (SDK 11.0.101): `dotnet tool uninstall NotARealPackage.Amuru.Test --tool-path <dir> --tool-manifest <file>` and the `--global` form both exit 1 with "Specifying the tool manifest option (--tool-manifest) is only valid with the local option (--local or the default)." The `--local` form gets past that check. Impact: the task's aim is types that exclude what dotnet rejects, and this pair still compiles. Two tests rewritten in this change also assert a rejected command as the expected output: InstallFluentConfiguration_Should_BuildCompleteCommand (tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.tool.cs:51) and the uninstall test near line 206 of the same file. Fix: let the local choice own the manifest, for example `ToolLocation.Local(string? manifest = null)` that emits `--local` and, when given, `--tool-manifest <path>`. Delete WithToolManifest from DotNetToolInstallBuilder and DotNetToolUninstallBuilder, leave Tool().Restore() as it is, and update those two tests, the PublicAPI files and dot-net.md. Recurrence: the compiler rejects the pair.

### M2 — Severity: nit — Status: open

- Location: readme.md:362

Opportunity, documentation drift. The readme says "`WithRepo`, `WithJson`, `WithJq`, and `WithLimit` are on the builders whose `gh` command takes them". This change removed WithJq from GhJsonCommandBuilder, so only Gh.Api(...) still has it. Trigger: a reader writes `Gh.Run().List().WithJson("name").WithJq(".[].name")`. Impact: it does not compile, and the readme never mentions the replacement. gh.md was updated but the readme was not. Fix: say that the list and view builders take the filter as `WithJson(["name"], ".[].name")` and that WithJq is on Gh.Api only. In the example at readme.md:368, change `View("42")` to `View(42)` to show the new number overload. Recurrence: the documentation-examples test compiles code blocks, but this is prose, so no existing check covers it.

## Reviewer notes

Reviewed the full diff from the merge base with master to 5a063ee6: source, public API files, tests, dev CLI and docs. Compared it with task.md, the restated goal, and the T21, RR-dotnet-13 and RR-ghfzf-01/08/13 records from task 173.

dotnet builders: RunTarget and ToolLocation each fill one option slot, so a later choice replaces the earlier one in place. Locals() can no longer run without Clear or List, and the command it returns copies the parent's options and standard input. WithExport is gone and no code still calls it. The Verbosity and TerminalLoggerMode enums reject undefined values and emit lowercase names. The SDK accepts `detailed` for `dotnet new` even though its help omits it. The gap is the tool manifest, which is still a separate option that conflicts with two of the three locations (M1).

gh builders: blank repository, branch, commit, workflow, status, event, label, artifact name and pull request selector values now throw where they are set. Empty titles and bodies reach gh. Download takes a long, View and Merge have int overloads, and jq on the JSON builders can only be set together with fields. The slurp, checks and match-head-commit options were already deleted by task 201, so skipping them is correct. Api().WithMethod, WithInput and WithJq, and Download().WithDirectory, now pass an empty string to gh instead of dropping it. The task does not list those options and I found no caller that passes a blank, so I raised no finding.

Callers and docs: no code in this repo's tests, tools or samples still uses a removed member. The analyzer message, gh.md and dot-net.md match the new API, but the readme does not (M2). Removed members that had shipped have *REMOVED* lines in the public API file.

Recorded results: they cover a clean build, each edited test file and the audit. They do not include a full suite run, which CI has to supply.
