# Boundary review: build

- Reviewer: claude-opus-5-6 / 95dc937a-3209-475b-87ef-05211aa22ffa
- Snapshot: `5fd887f`, read in the source checkout
- Scope: the `build` row in `scope.md` (analyzer, dev CLI, CI, hooks, manifests, test infrastructure)
- Method: code reading, plus three read-only checks. No build, test, or audit was run.
  1. The build configuration recorded in the published DLLs in the NuGet cache on this machine.
  2. The log of CI run 51326372205 (master, 2026-12-23, commit `cff65b9`, same code as the snapshot).
  3. A text search of the `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 source that this repository compiles.

Paths are repository paths. "Org callers" means the `master` checkouts under
`/home/steve/worktrees/github.com/TimeWarpEngineering/` on this machine, searched on 2026-12-23. Those repositories
are evidence only and were not reviewed.

This is the same model as the earlier boundary reviewers, in a separate session. The findings index was read
before this unit, so agreement with those reviews is not independent.

## Summary

| ID | Kind | Title |
|----|------|-------|
| RR-build-01 | Violation | The published packages contain Debug builds |
| RR-build-02 | Violation | A failed `dev build` or `dev test` exits before its telemetry and its failure banner |
| RR-build-03 | Violation | Five `.editorconfig` settings groups do not apply to the files they name |
| RR-build-04 | Opportunity | Stream child output instead of printing it at the end |
| RR-build-05 | Opportunity | Delete the AMURU0001 exception for DevCli files, which no longer need it |
| RR-build-06 | Opportunity | Keep one release pipeline in `TimeWarp.Nuru.DevCli` |
| RR-build-07 | Opportunity | Name `DotNet.Builder()` in the analyzer messages when no typed builder exists |
| RR-build-08 | Opportunity | Delete leftover build settings and code |

## Findings

### RR-build-01

**Violation.** The published packages contain Debug builds.

- **Location:** `Directory.Build.props:14`; `source/timewarp-amuru/timewarp-amuru.csproj:8`;
  `source/timewarp-amuru-tools/timewarp-amuru-tools.csproj:8`; `tools/dev-cli/endpoints/test-command.cs:44-47`;
  `tests/timewarp-amuru/Directory.Build.props:14-15`
- **Trigger (produced):** every release so far that could be checked.
- **Evidence, measured:** every `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` version in this machine's NuGet cache,
  from 1.0.0 to 3.0.0-beta.18, records the configuration `Debug`. For 1.0.0, beta.17, and beta.18 the cache
  metadata confirms that they came from nuget.org. The beta.18 DLLs also carry the flag that turns off JIT
  optimization. The packed analyzer DLL is a Debug build in every version that has one. The cached versions
  checked of Nuru, Jaribu, Ramani, and Terminal are Release builds.
- **Cause, read in the code:**
  1. `dev workflow` builds the solution in Release. That writes both packages to `artifacts/packages`, as the
     CI log shows.
  2. The test step then runs `run-tests.cs` without a configuration, so it builds in Debug.
  3. The tests reference both projects, and packing on build is on for every configuration. The Debug build
     therefore writes packages with the same names over the Release ones.
  4. CI uploads that folder, and the release publishes the upload. The verify step compares file names only
     (`tools/dev-cli/endpoints/workflow-command.cs:435-459`), so it cannot notice.
- **Known elsewhere:** `timewarp-nuru` found and fixed this same defect in its task 503, and `timewarp-terminal`
  copied the fix. The comment at `timewarp-nuru/source/Directory.Build.props:32-36` describes it. This
  repository did not get the fix.
- **Impact:** every consumer gets unoptimized code from `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools`, and the
  analyzer runs unoptimized in every consumer build. How much time that costs is not measured. A benchmark of
  one command capture on both builds would settle it.
- **Fix:**
  1. Set `GeneratePackageOnBuild` only when the configuration is `Release`, as Nuru does.
  2. Delete the unconditional `GeneratePackageOnBuild` line in both csproj files. It would override the condition.
  3. Add `.WithConfiguration("Release")` to `dev test`, as Ramani and Taratibu do. Without it, the tests still
     check a different build from the one that ships.
- **Recurrence:** the release verify step should open each package and refuse a DLL that is not a Release build.
  It belongs in `TimeWarp.Nuru.DevCli`, next to `nupkg-layout-check.cs`, so that every repository gets it.

### RR-build-02

**Violation.** A failed `dev build` or `dev test` exits before its telemetry and its failure banner.

- **Location:** `tools/dev-cli/endpoints/build-command.cs:27`, `:35`, `:55`;
  `tools/dev-cli/endpoints/test-command.cs:26`, `:35`, `:53`
- **Trigger (produced):** any failing build or test.
- **Evidence:**
  - Both handlers call `Environment.Exit(1)`. Nuru sends the telemetry after the handler returns
    (`FlushTelemetryAsync`, called from the generated run method) and has no hook on process exit.
  - The Design in `tools/dev-cli/dev.cs:12-13` says dev "exports one command span per route".
  - `workflow` runs these two handlers in the same process, so its `StopOnFailure("Build")` and
    `StopOnFailure("Test")` checks (`workflow-command.cs:199`, `:217`) can never see a failure.
  - The `finally` in `test-command.cs` that restores the current directory is skipped too. That is harmless,
    because the process is ending.
- **Impact:** when an OTLP endpoint is set, a failing run can lose its command span, and failing runs are the ones
  worth looking up. In CI, the "Pipeline FAILED" banner never appears for a failed build or test. The exit code
  is still correct.
- **Fix:** set `Environment.ExitCode = 1` and return, as `verify-samples-command.cs` and `workflow-command.cs` do.
- **Recurrence:** add `M:System.Environment.Exit(System.Int32)` to `BannedSymbols.txt`. `source/`, `samples/`, and
  `tests/` have no use of it today.

### RR-build-03

**Violation.** Five `.editorconfig` settings groups do not apply to the files they name.

- **Location:** `source/.editorconfig:12-15`; `.editorconfig:306`, `:315`, `:322`, `:327`
- **Trigger (produced):** every build.
- **Evidence:**
  - **RS0026.** The comment says the shipped overload sets need this rule off. The line sits below the section
    header for `json-rpc-session-machine.cs` (`:6`), so it applies to that one file.
  - **Four capitalized sections.** `[Scripts/*.cs]`, `[Tests/**.cs]`, `[Samples/**.cs]`, and `[Source/**.cs]` name
    folders that are lowercase here, and `Scripts` does not exist. The compiler matches these names with exact
    case. `source/` files carry their own CA1031 suppressions, which fits: the `[Source/**.cs]` section that turns
    CA1031 off has no effect.
- **Impact:** nothing fails today. As far as I know, RS0026 reports only API that is not yet in the shipped list,
  so the first new overload with optional parameters would fail the build although the file says the rule is off.
  The four sections tell a reader that rules are relaxed when they are enforced.
- **Fix:** delete the four sections. Correcting their case would relax rules that the code already meets. For
  RS0026, delete the entry, or move it into the `[*.cs]` section if new overloads of that kind are wanted.
- **Recurrence:** a proposed `ganda repo audit` check that reports an `.editorconfig` section matching no
  tracked file.

### RR-build-04

**Opportunity.** Stream child output instead of printing it at the end.

- **Location:** `tools/dev-cli/endpoints/build-command.cs:38-48`; `tools/dev-cli/endpoints/test-command.cs:44-48`;
  `tools/dev-cli/endpoints/verify-samples-command.cs:60-65`; `tools/dev-cli/services/process-helpers.cs`
- **Evidence:** all three commands capture the whole output and then print it. In CI run 51326372205 the test step
  printed nothing from 11:59:16 to 12:00:59, then about 6,000 lines at once.
- **Impact:** a test run that hangs or is cancelled shows no output, so nobody can see which test it was in.
- **Fix:** use `RunAsync`, which streams to the terminal and returns the exit code. The release steps already use
  it. `ProcessHelpers` then has no caller and can be deleted.
- **Recurrence:** none needed after the helper is gone.

### RR-build-05

**Opportunity.** Delete the AMURU0001 exception for DevCli files, which no longer need it.

- **Location:** `tools/dev-cli/Directory.Build.targets:11-45`
- **Evidence:** the target lowers AMURU0001 for four DevCli files that had raw `dotnet` or `gh` calls. Its comment
  says to remove it when no such file is left. In the pinned version, 4.0.0-beta.28, all four use the typed
  `DotNet` and `Gh` builders, and their remaining raw calls run `git`.
- **Impact:** about 35 lines of MSBuild that generate a config file on every build. A new raw call in one of those
  files would go unreported here.
- **Fix:** delete the target and its comment.
- **Recurrence:** none needed after the deletion.

### RR-build-06

**Opportunity.** Keep one release pipeline in `TimeWarp.Nuru.DevCli`.

- **Location:** `tools/dev-cli/endpoints/workflow-command.cs:228-779`;
  `tools/dev-cli/endpoints/workflow-command.outcomes.cs`
- **Evidence:**
  - Nine org repositories have their own `CheckTagPinAsync`, `CheckHeadAncestorOfMasterAsync`, `LocateCiRunAsync`,
    and `DownloadPackagesArtifactAsync`: this one, `timewarp-builder`, `timewarp-multiavatar`, `timewarp-muundo`,
    `timewarp-ramani`, `timewarp-taratibu`, `timewarp-pele`, `timewarp-nuru`, and `Roslynk`. The match is by method
    name. The bodies were not compared line by line.
  - DevCli already owns the parts around them: `CiRunPromotion`, `TagAssertion`, `PropsVersionReader`,
    `PackableProjectService`, and the `release` command.
  - No test here covers this code, and it is the only code that publishes.
  - RR-build-01 shows the cost of copies: two repositories have the fix, and this one does not.
- **Fix:** move the release mode into DevCli as one tested service. A repository then supplies only what differs,
  such as the feed and the site to notify. About 600 lines leave this repository.
- **Recurrence:** the shared package is the prevention. A fix there reaches every repository with a version bump.
- **Boundary note:** the work is mostly in `timewarp-nuru`. RR-build-01 should not wait for it.

### RR-build-07

**Opportunity.** Name `DotNet.Builder()` in the analyzer messages when no typed builder exists.

- **Location:** `source/timewarp-amuru-analyzers/shell-builder-analyzer.cs:184-193`;
  `source/timewarp-amuru-analyzers/typed-builder-table.cs:106-123`
- **Evidence:**
  - `DotNet.Builder()` is the escape hatch for arguments that no typed builder covers
    (`source/timewarp-amuru-tools/dot-net-commands/dot-net.base.cs:2`). `timewarp-architecture` uses it that way in
    several files. No analyzer message names it.
  - AMURU0002 says only "file a task". With warnings as errors, which is the org default, the caller's build is
    blocked until that task ships.
  - A known verb with an unknown sub-verb, such as `package update`, gives the AMURU0001 error "Use the DotNet.*
    builders", although no typed builder covers it.
  - `Shell.Builder("dotnet").WithArguments("app.dll")` is told to use `DotNet.Tool().Run("app.dll")`, which is a
    different operation. No org repository has this call today.
- **Fix:** in both messages, say "use `DotNet.Builder()` until a typed builder exists". Treat a first argument that
  ends in `.dll` as the known gap `exec`.
- **Recurrence:** the existing message tests in `single-file-tests/analyzers/shell-builder-analyzer.cs`, with one
  case for each of these inputs.

### RR-build-08

**Opportunity.** Delete leftover build settings and code.

- **Location and evidence:**
  - `Directory.Packages.props:35-37`: a comment about self pins for hook runfiles. The pins are gone, and the hooks
    are shell scripts.
  - `tools/Directory.Build.props:7-12`: repeats four settings from the root file and turns warnings as errors off.
    The only project below it turns them on again (`tools/dev-cli/Directory.Build.props:6`), so the "Relaxed
    settings" comment is wrong.
  - `tools/dev-cli/Directory.Build.props:23`, `:30`: silences RCS1046, but Roslynator is removed for `tools/`.
  - `tools/dev-cli/global-usings.cs:27`: `global using static System.Console`. No file in the dev CLI or in the
    DevCli content makes a bare console call, and `System.Console` is banned here.
  - `tools/dev-cli/endpoints/build-command.cs:18-19`: a `verbose` constant that is always false.
  - `tests/timewarp-amuru/Directory.Build.props:55`, `:63`: the same `Using` twice.
  - `source/timewarp-amuru-analyzers/AnalyzerReleases.Shipped.md`: empty, although the three rules have shipped
    since 3.0.0-beta.10 or earlier. They are still listed as unshipped, so a later change to a rule's severity
    is not recorded as a change.
  - `DevCli`, `DevCli.Commands`, and `DevCli.Endpoints`: three namespaces for five local commands, with no rule for
    which one to use.
- **Impact:** small. Each one is a fact that a reader has to check and then ignore.
- **Fix:** delete them, move the three analyzer rules to the shipped file, and use one namespace.
- **Recurrence:** the suppression baseline already lists RCS1046 and would drop it. The rest are one-time deletions.

## Rules checked

- **I4, analyzer tables match the library:** tests check that every `DotNet` and `Gh` builder has a row, and that
  every row, `Git` rows included, names a real method. No finding.
- **AMURU0003 names a helper only for the same git command:** each row was compared with the `git` arguments in
  `git-commands/`, and none differs. If RR-gitrepo-10 is accepted, the rows for the deleted helpers go too.
- **I6, one version for both packages:** the release evaluates each project's version and refuses a different one.
  No finding.
- **Release gates:** a git error is never reported as "no tag" or "not on master". A missing `gh` gets its own
  message, because a program that cannot start throws. No finding.
- **Break-glass publishing:** it needs both the mode and the typed confirmation, and a manual run without them never
  publishes. No finding.
- **Keep the last two package uploads:** a commit's upload is deleted after two newer ones, so an older commit cannot
  be released without a CI re-run. Task 113 chose this because of the storage quota, and the release message says to
  re-run. No finding.
- **CI token rights:** pull request runs also get the right to request a publishing token. A person who can push a
  branch can edit the workflow file as well, so splitting the job adds protection only together with a GitHub
  environment named in the nuget.org policy. That policy is not visible from here. No finding.
- **Hooks:** the six scripts are short dispatchers to `ganda hook`. The two that guard commits and pushes fail closed,
  and the other four never block. No finding.
- **Trace context in `dev`:** an invalid `TRACEPARENT` is ignored. The code sets a private field of `Activity`, which
  a .NET update could rename. The Design states why. No finding.

## Evidence gaps

- **What should ship, a Release build?** No source in this repository says so. RR-build-01 rests on the pipeline's own
  text, which says a release promotes the packages that the Release build made and the tests checked, and on the
  same defect being fixed in Nuru. The rule would live in the Design of `workflow-command.cs` and in the verify step.
- **How the dev CLI's release path is tested.** No test and no stated reason for having none. Checked:
  `workflow-command.cs` Design and `tests/`.

## Leads for other boundaries

Not findings, and no ids.

- `docs`: `documentation/developer/guides/releasing.md:48` says the build step produces the packages. Until
  RR-build-01 is fixed, the test step replaces them.
- `docs`: `BannedSymbols.txt:2` points to the `amuru` skill. The skill is named `tw-amuru`.
- `core`: `DotNetBuild_Should_BeCallable` in `single-file-tests/core/shell-builder.tty-passthrough-async.cs` ignores the
  exit code and asserts nothing.

## Coverage

| Files | Status |
|-------|--------|
| Analyzer project, all 7 files | examined, read in full |
| `tools/`, all 14 files | examined, read in full |
| `workflow.yml`, the 6 hooks, the 3 `.tools/` files | examined, read in full |
| Manifests: root, `source/`, `tests/`, `samples/`, `msbuild/`, and the csproj files | examined, read in full; `timewarp-amuru.slnx` was read by inventory only |
| Root `.editorconfig` | severities, section headers, and the last 70 lines; the style options in between were not read |
| Test infrastructure: props, runner, fixture, helpers; both `analyzers/` test files | examined, read in full |
| `tests/timewarp-amuru/command-completion/` | not read here; `core` examined it |
| `TimeWarp.Nuru.DevCli` content and other org repositories | excerpts, as evidence |

50 files were read in full, which is 10 over the budget of 40 per reviewer. Many of them are under 30 lines.

Status: complete
