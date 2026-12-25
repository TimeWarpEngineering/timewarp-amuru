# Boundary review: dotnet

- Reviewer: claude-opus-5-6 / 4b4d46b2-5ba9-435e-8847-8f1d912dd81e
- Snapshot: `5fd887f`, read in the source checkout
- Scope: the 38 files of the `dotnet` row in `scope.md`
- Method: code reading, plus probes of the pinned SDK (11.0.101). No build or test of this repository was run.

Paths are under `source/timewarp-amuru-tools/dot-net-commands/` unless written in full. "Org callers" means
the `master`, `dev`, and `main` checkouts (and `wasmi/timewarp`) under
`/home/steve/worktrees/github.com/TimeWarpEngineering/` on this machine, without this repository, searched for `.cs`
files on 2026-12-23. Those repositories are evidence only and were not reviewed.

**Probes.** They ran in empty temporary folders outside every repository. Each builder's flags were compared
with the SDK's `--help`. A flag that help does not list was then passed to the real command: either with an
invalid extra option, so the command stopped at argument parsing, or against a throwaway project. "Measured"
below means one of these probes. They ran `dotnet` directly with the arguments the builder emits.

This is the same model as the earlier boundary reviewers, in a separate session. The findings index was read
before this unit, so agreement with those reviews is not independent.

## Summary

| ID | Kind | Title |
|----|------|-------|
| RR-dotnet-01 | Violation, constructed | `ListPackages` with a project always fails |
| RR-dotnet-02 | Violation, constructed | `ToListAsync` returns the CLI's help text as packages when the command fails |
| RR-dotnet-03 | Violation | `Tool().Run()` loses a tool's `-h` or `--help` |
| RR-dotnet-04 | Violation, constructed | Three `Run` options are passed to the program instead of to `dotnet run` |
| RR-dotnet-05 | Violation, constructed | `Workload().Repair().WithTempDir()` always fails |
| RR-dotnet-06 | Violation, constructed | A property value that contains a semicolon is rejected |
| RR-dotnet-07 | Violation | The `build.*` tags describe only the last of several commands |
| RR-dotnet-08 | Opportunity | Pass NuGet API keys through the environment, not the command line |
| RR-dotnet-09 | Opportunity | Delete the builders no org repository calls |
| RR-dotnet-10 | Opportunity | Hold each builder's options as data, not as a field, a method, and an `if` |
| RR-dotnet-11 | Opportunity | Give every builder a timeout and standard input |
| RR-dotnet-12 | Opportunity | Check every builder's arguments against the pinned SDK |
| RR-dotnet-13 | Opportunity | Use types that exclude option combinations the CLI rejects |
| RR-dotnet-14 | Opportunity | Make `WithArguments` mean the same thing on every builder |
| RR-dotnet-15 | Opportunity | Documentation drift: `dot-net.md` disagrees with the builders |

## Findings

### RR-dotnet-01

**Violation, constructed.** `ListPackages` with a project always fails.

- **Location:** `dot-net.list-packages.cs:166-171`
- **Trigger (constructed):** `DotNet.ListPackages("app.csproj")` or `.WithProject(…)`. No org repository calls
  `ListPackages`. The call needs no special setup, though: every use with a project fails.
- **Evidence (measured):** the builder emits `dotnet list package app.csproj`. The SDK answers
  "Unrecognized command or argument 'app.csproj'" and exits 1. Its usage line puts the project first:
  `dotnet list [<PROJECT | SOLUTION | FILE>] package`.
- **Impact:** the builder works only on the project in the working directory. Analyzer rule rows for `dotnet list package` and
  `dotnet package list` send callers here (`source/timewarp-amuru-analyzers/typed-builder-table.cs:60`, `:67`).
  Six tests assert the broken text.
- **Fix:** insert the project before `package`, as `AddPackage` and `RemovePackage` already do. If RR-dotnet-09
  is accepted, delete the builder instead.
- **Recurrence:** RR-dotnet-12.

### RR-dotnet-02

**Violation, constructed.** `ToListAsync` returns the CLI's help text as packages when the command fails.

- **Location:** `dot-net.list-packages.cs:277-281`
- **Trigger (constructed):** any failing `ListPackages` call that ends in `ToListAsync()`. No org caller.
- **Evidence:** the method splits stdout and ignores the exit code. For the command in RR-dotnet-01, stdout held 69
  non-blank lines of usage text (measured), and all of them would come back as entries.
- **Impact:** the caller cannot tell a failure from a result. Two smaller problems share the cause: success output
  also includes headings and restore messages, and on Windows each entry would keep its `\r`.
- **Fix:** delete the method. `(await builder.CaptureAsync()).GetLines()` gives the lines and keeps `Success`.
- **Recurrence:** none needed. No other builder in this folder has such a method.

### RR-dotnet-03

**Violation.** `Tool().Run()` loses a tool's `-h` or `--help`.

- **Location:** `tool/dot-net.tool.run.cs:48-51`; Design at `:6-7`
- **Trigger (produced):** `timewarp-flexbox/runfiles/test.cs:35-39` passes its own arguments to `fixie`. A user who asks
  that script for fixie's help hits this.
- **Evidence (measured):** `dotnet tool run <name> --help` and `-h` print the help of `dotnet tool run` and exit 0,
  and the tool never starts. With `--` before the arguments, the SDK passes them on. The Design says no separator
  is needed "because `dotnet tool run` forwards the remainder to the tool", which is false for the options
  `dotnet tool run` has itself. By its help text, `--allow-roll-forward` is one more.
- **Workaround in use:** ganda adds the separator itself: `.WithArguments(["--", .. arguments])`
  (`timewarp-ganda/tools/dev-cli/endpoints/test-coverage-session.cs:97`).
- **Impact:** the caller sees success and the wrong output. The test `RunWithArguments_Should_AppendToolArguments`
  asserts the broken form, `dotnet tool run my-tool --version --help extra`.
- **Fix:** emit `--` before the tool's arguments when there are any, as `DotNet.Run()` does. ganda then drops its own.
- **Recurrence:** a smoke test that runs a missing tool with `--help` and expects "Cannot find a tool".

### RR-dotnet-04

**Violation, constructed.** Three `Run` options are passed to the program instead of to `dotnet run`.

- **Location:** `dot-net.run.cs:233-246`, `:259-262`; `dot-net.run.options.cs` (`WithForce`)
- **Trigger (constructed):** `WithForce()`, `WithNoDependencies()`, or `WithNoLogo()` on `DotNet.Run()`. No org caller uses
  one of them.
- **Evidence (measured):** `dotnet run` has none of these options. A file-based program started with
  `--force --no-dependencies … -- a` received `--force`, `--no-dependencies`, and `a` as its arguments. `--nologo`
  behaves the same.
- **Impact:** the option has no effect on the build, and a program that rejects unknown options fails.
- **Intent:** the Design and `dot-net.md` record that `--nologo` is forwarded (task 153), so that one is known. Neither
  mentions the other two.
- **Fix:** delete all three methods. A method that is documented to send a stray argument has no correct use.
- **Recurrence:** RR-dotnet-12, with a program that prints its arguments.

### RR-dotnet-05

**Violation, constructed.** `Workload().Repair().WithTempDir()` always fails.

- **Location:** `dot-net.workload.cs:717`, `:830-834`
- **Trigger (constructed):** any call to it. No org repository uses `DotNet.Workload()`.
- **Evidence (measured):** the SDK rejects `--temp-dir` on `workload repair` as unrecognized. Install, update, and
  restore do accept it. The test `RepairWithComprehensiveOptions_Should_IncludeAllOptions` asserts it.
- **Fix:** delete the method, or the whole builder with RR-dotnet-09.
- **Recurrence:** RR-dotnet-12.

### RR-dotnet-06

**Violation, constructed.** A property value that contains a semicolon is rejected.

- **Location:** the `--property:` line in `dot-net.build.cs:255`, `dot-net.clean.cs:166`, `dot-net.pack.cs:290`,
  `dot-net.publish.cs:275`, `dot-net.restore.cs:231`, `dot-net.run.cs:271`, and `dot-net.test.cs:278`; the `-p:` line in
  `dot-net.ms-build.cs`
- **Trigger (constructed):** `DotNet.Build().WithProperty("DefineConstants", "A;B")`. No org caller passes a literal
  semicolon.
- **Evidence (measured on `dotnet build`):** `--property:Foo=A;B` fails with "MSB1006: Property is not valid. Switch: B".
  `--property:Foo=A%3BB` succeeds. MSBuild reads the semicolon as the start of the next property. The other builders
  use the same form and were not each probed.
- **Impact:** the call fails with an error that names neither the property nor the cause. A value such as `A;B=1` would
  silently set a second property.
- **Fix:** write `;` as `%3B` in one shared function that formats a property. Callers who already escape are
  unaffected.
- **Recurrence:** a command-string test with a semicolon value.

### RR-dotnet-07

**Violation.** The `build.*` tags describe only the last of several commands.

- **Location:** `dot-net.build-telemetry.cs:48-60`
- **Trigger (produced):** `dev verify-samples` in `timewarp-state`
  (`tools/dev-cli/endpoints/verify-samples-command.cs`). One command builds the samples, publishes one, packs, then builds
  the packaged samples.
- **Evidence:** every builder writes the same three tags on the same command span, and `SetTag` replaces the earlier
  value. That span ends as `build.command=build`, with no trace of the publish or the pack.
- **Impact:** a search for publishes in SigNoz misses this one, and its time is counted as a build. Telling them apart is
  what task 144 added the tags for.
- **Same cause, two smaller cases:**
  - `build.configuration` is written only when it is known. A later command without one keeps the earlier
    command's value next to its own name.
  - `DotNet.MsBuild().WithGetProperty(…)` only reads a property, yet it sets `build.command=msbuild`.
- **Fix:** add one `ActivityEvent` per command that carries the three values, and keep the tags for commands that run
  one builder. This needs no `ActivitySource`, which the Design rules out. Skip msbuild calls that only query.
- **Recurrence:** a telemetry test that runs a publish and then a build on one activity.
- **Note:** the tags are written by `Build()`, so building a command without running it also tags the span.

### RR-dotnet-08

**Opportunity.** Pass NuGet API keys through the environment, not the command line.

- **Location:** `dot-net.nu-get.cs:232-242` (push), `:367-371` (delete)
- **Evidence:**
  - `WithApiKey` puts the key in the arguments. While the push runs, other processes on the machine can read it.
  - `ToCommandString()` returns the key; a test asserts that it does.
  - With `WithZeroExitCodeValidation()`, a failed push throws CliWrap's exception. CliWrap 3.12.0 has a "Command:" part in
    that message, so it probably includes the arguments. That was read from the assembly's strings, not run.
- **Who is affected:** 17 files in other org repositories call `WithApiKey`, as does this repository's release workflow. None of those files uses the
  validation method, so the exception case does not happen today. No leak was found.
- **Fix:** the pinned SDK's help says push and delete read `NUGET_API_KEY`, and push also reads `NUGET_SYMBOL_API_KEY`.
  Have `WithApiKey` and `WithSymbolApiKey` set those variables on the child process. Callers need no change.
- **Limit:** an SDK that does not read the variables would push without a key. The oldest one that does was not checked.
- **Not covered:** the passwords of `AddSource` and `UpdateSource`, and the value of `UserSecrets().Set`, are also
  arguments. None has an org caller.
- **Recurrence:** turn the test around: `ToCommandString()` must not contain the key.

### RR-dotnet-09

**Opportunity.** Delete the builders no org repository calls.

- **Location:** `dot-net.workload.cs`, `dot-net.watch.cs`, `dot-net.sln.cs`, `dot-net.reference.cs`,
  `dot-net.package-search.cs`, `dot-net.list-packages.cs`, `dot-net.remove-package.cs`
- **Evidence:** those seven files are 2,855 of the folder's 9,593 lines of C#, and no org caller was found for any of them.
  Three findings in this review (01, 02, 05) are in them, which is what unused code would be expected to hide. Other
  builders are partly unused:
  - `NuGet()`: only `Push` and `Locals` have callers. `Delete`, `Verify`, `Why`, and the six source commands have none.
  - `Tool()`: `Run`, `Restore`, `Install`, and `Uninstall` have callers. `Update`, `List`, and `Search` have none.
  - `New()`: `Search` and `Update` have none.
  - `UserSecrets()`: only `List` has callers.
- **Cost of keeping them:** each SDK release can break them, and only text tests would say so.
- **Fix:** delete them, their tests, and their rows in the analyzer's table. `DotNet.Builder().WithArguments(…)` still
  reaches every command. Add a builder back when a repository needs it, as tasks 151, 153, and 154 did for others.
- **Counterpoint for the disposition:** task 151 added `Verify` on purpose after a survey of raw calls. Check with its
  consumer before deleting that one.
- **Recurrence:** none cheap. A scheduled search for unused public API across org repositories would find them.

### RR-dotnet-10

**Opportunity.** Hold each builder's options as data, not as a field, a method, and an `if`.

- **Location:** every builder in the folder
- **Evidence:** an option takes about 12 lines in three places: a private field, a `With…` method, and an `if` block in
  `Build()`. There are about 320 such fields. Seven files repeat the same property loop. Four builders are split
  into `.options.cs` files only because of the file length limit, as their Design regions say.
- **What it costs:** the parts can disagree, and nothing compares the flag with the CLI. The wrong flags in 04 and 05 sit
  among hundreds of blocks that look the same.
- **Fix:** give the builders one small argument list with three operations: set a flag, set a value (a later call
  replaces it), and add a repeated value. Each `With…` method becomes one line that names its flag, and `Build()`
  writes positionals and then the list. The fields and the `if` blocks go.
- **Not proposed:** a source generator. The one-line form may be short enough that generation adds little. Decide after
  RR-dotnet-09 and RR-core-12, which remove most of the lines first.
- **Side effect:** options would appear in call order, so many command-string tests need new expected text.
- **Recurrence:** the shape of the code. The flag and the method are on the same line.

### RR-dotnet-11

**Opportunity.** Give every builder a timeout and standard input.

- **Location:** all 65 classes in the folder that build a command
- **Evidence:** 4 of the 65 have `WithTimeout` (`Builder`, `Build`, `Run`, `Test`), and 2 have `WithStandardInput` (`Builder`,
  `Run`). `CommandOptions` and `Shell.Run` support both for any command. Org code works around the gap:
  - `timewarp-state/scripts/e2e-dev-certs.cs:13-14` drops `DotNet.DevCerts()` for a raw argument list. Its Design names the
    missing standard input and timeout.
  - `timewarp-architecture/tools/dev-cli/endpoints/run-command.cs:34-35` bounds `user-secrets list` with a linked
    cancellation token, because "the builder has no WithTimeout".
  - `timewarp-mediator/tools/dev-cli/endpoints/verify-samples-command.cs:145-151` does the same for a publish.
- **History:** tasks 153 and 154 each added such options for the few builders a caller needed that week.
- **Fix:** together with RR-core-12. If the shared interface owns the options value, timeout, grace period, standard
  input, and validation can each be written once.
- **Recurrence:** the reflection test RR-core-12 proposes.

### RR-dotnet-12

**Opportunity.** Check every builder's arguments against the pinned SDK.

- **Location:** `tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.cli-smoke.cs`
- **Evidence:** task 087 fixed eight wrong flags that had shipped because the tests compared only text. Its checklist asks
  for "at least one smoke test per builder" and is ticked. The smoke file has no case for `ListPackages`,
  `AddPackage`, `RemovePackage`, `PackageSearch`, `Reference`, `Sln`, `New`, `Workload`, `UserSecrets`, `Format`, or
  `MsBuild`. `dot-net.validation.cs` runs the list commands of some of these against the SDK, with no options set. The smoke
  cases that exist cover few options each. 01, 04, and 05 are the same kind of defect.
- **Fix, two cheap checks:**
  - For commands that `dotnet` parses itself: set every option, add an option that does not exist, and run it. The SDK lists
    every argument it does not know and stops before doing anything. The test expects only the invented one. This
    worked for `list package`, `reference`, `tool`, and most `workload` commands. It did not work for
    `workload search` and `workload restore`, which did not reject it.
  - For commands that hand arguments on to MSBuild (`build`, `pack`, `publish`, `restore`, `clean`, `test`): run them on a
    project file with empty targets and expect exit 0.
- **Recurrence:** this is the check that stops 01, 04, and 05 from coming back, and it reports a flag an SDK update removes.

### RR-dotnet-13

**Opportunity.** Use types that exclude option combinations the CLI rejects.

- **Location:** `tool/dot-net.tool.install.cs`, `tool/dot-net.tool.update.cs`, `tool/dot-net.tool.uninstall.cs`,
  `tool/dot-net.tool.list.cs`; `dot-net.nu-get.cs` (`Delete`, `Locals`); `dot-net.dev-certs.cs:97-101`, `:160-164`;
  `dot-net.run.cs:57-77`
- **Evidence, five shapes of one problem:**
  1. **Tool location:** `Global()` and `Local()` clear each other, but `WithToolPath` clears neither. `--global --tool-path x`
     is emitted, and the Design leaves it "for the CLI to reject". Four builders repeat this.
  2. **`NuGet().Locals()`:** with neither `Clear` nor `List` it runs a command that always fails (measured). With both, `List` is
     dropped without a word.
  3. **`WithExport()`:** it does nothing except throw when `WithExportPath` is missing. `WithExportPath` alone already
     exports.
  4. **`Run`:** `WithProject` and `WithFile` guard against each other at run time, in three places.
  5. **Text for closed sets:** 18 `WithVerbosity(string)` methods and 6 `WithTerminalLogger(string)` methods accept any text. Org
     callers write quiet as both `"q"` and `"quiet"`.
- **Fix:** a `ToolLocation` value (`Global`, `Local`, `Path(…)`); `Locals().Clear(…)` and `.List(…)` that return the
  runnable command; delete `WithExport()`; one run target that is a project or a file; enums for verbosity and logger
  mode. Breaking changes are allowed here.
- **Recurrence:** the compiler rejects the combination.

### RR-dotnet-14

**Opportunity.** Make `WithArguments` mean the same thing on every builder.

- **Location:** `dot-net.run.cs:131-135`; `dot-net.base.cs:48-56`; `dot-net.test.options.cs`; `dot-net.watch.cs`;
  `tool/dot-net.tool.run.cs`
- **Evidence:** on `Run` a second call replaces the first. On the other four it adds to it. Null is accepted by `Run`,
  `Test`, and the base builder, and throws on `Watch` and `Tool().Run()`. `Test` alone rejects blank text.
- **Impact:** `DotNet.Run().WithArguments("a").WithArguments("b")` silently loses `a`. No org caller was seen to do this, but
  that was not searched for exhaustively.
- **Fix:** append everywhere, and take a non-null `params` list. An empty string is a valid program argument, so do not
  reject it.
- **Recurrence:** one shared implementation, which RR-dotnet-10 gives.

### RR-dotnet-15

**Opportunity (documentation drift).** `dot-net.md` disagrees with the builders.

- **Location:** `dot-net.md:25`, `:262`, the `ListPackages` section, and "Shared builder members"
- **Evidence:**
  - Test, Run, Publish, and others are said to "expose `RunAsync` and `CaptureAsync` only". They also have
    `PassthroughAsync`, `TtyPassthroughAsync`, and `SelectAsync`.
  - The `RunAndCaptureAsync` list leaves out `Format`.
  - The `WithProperty` list leaves out `MsBuild`.
  - `WithWorkingDirectory` and `WithEnvironmentVariable` are said to be on "every builder in this reference". No
    sub-builder has them (`NuGet().Push(…)`, for example).
  - The `ListPackages` example with a project fails (RR-dotnet-01).
- **Also seen:** `tools/dev-cli/telemetry.md:13` lists the `build.command` values without `msbuild`, which task 151 added.
- **Fix:** correct the text. The hand-kept lists of which builder has which method can go once RR-core-12 and
  RR-dotnet-11 make the answer "all of them".
- **Recurrence:** those two findings remove the reason for the lists.

## Rules checked

- **Flags in general:** apart from 01, 04, and 05, every flag was either in the SDK's help or accepted when probed. That
  includes flags help does not show, such as `--force`, `--source`, `--no-cache`, and `--nologo` on pack, publish, and
  restore. Not probed: the source commands' and `sln`'s positional order, which match the help text.
- **`--tl:<mode>`:** one token on all six builders. No finding.
- **`dotnet reference --project X add Y`:** accepted (measured), although help now shows `--project` after `add`. No finding.
- **No raw process start:** every builder goes through `Shell.Run` (I2, I5). No finding.
- **Tools does not use Ramani (I3):** holds here. No finding.
- **Telemetry holds no secret:** only the command word, configuration, and a bool are written. Tests cover it. No finding.
- **Child builders:** each copies the parent's options when created, and `CommandOptions` methods return new values, so a
  later change to the parent does not reach the child. `dot-net.md` says so. The watch builders share their parent on
  purpose, and their Design says so. No finding.
- **Lead: `type-stem-identifier-attribute.cs`:** settled in the `gitrepo` review. This folder only uses the attribute.

## Evidence gaps

- **Which test platform is `DotNet.Test()` for?** `WithFilter`, `WithLogger`, `WithCollect`, `WithBlame`, and `WithSettings` are
  VSTest options. Eleven org repositories select Microsoft.Testing.Platform in `global.json`, and several pass its
  options through `WithArguments`. The Design allows that but does not say what the typed options mean there. Not
  measured: what each one does under that platform. The rule would live in the Design of `dot-net.test.cs`.
- **Should Tools cover the whole `dotnet` CLI or only what the org calls?** RR-dotnet-09 depends on the answer. Checked: the
  Design regions, tasks 087, 151, and 153. The rule would live in the Design of `dot-net.cs`.

## Leads for other boundaries

Not findings, and no ids.

- `ghfzf`: `gh-commands/gh.telemetry.cs:36-73` sets tags on the current activity the same way as RR-dotnet-07. Check what
  several `gh` calls in one command leave behind.
- `docs`: `skills/tw-amuru/SKILL.md:153` lists builders that RR-dotnet-09 would delete.

## Coverage

| Files | Status |
|-------|--------|
| All 38 files of the boundary, `dot-net.md` included | examined. `dot-net.workload.cs` was read without its identical execution methods |
| Tests: `cli-smoke`, `build-telemetry`, `run`, `list-packages` | read in full |
| Tests: `tool`, `workload`, `nuget`, `watch`, `test`, `build`, `publish`, `validation` | test names and expected commands |
| The other 15 test files | not read (budget) |
| Kitchens of tasks 087, 144, 151, and 153 | 144 and most of 087 read; the others in excerpts |
| Org repositories | excerpts, as consumers |

42 files were read in full or nearly so, 2 over the budget.

Status: complete
