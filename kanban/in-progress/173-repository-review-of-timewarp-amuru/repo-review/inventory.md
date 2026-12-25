# Inventory

Snapshot `5fd887f` (see `scope.md`). Read in the source checkout. No build, test, or audit was run;
`ganda repo audit --list-checks` and `ganda why` were the only tool commands.

## Projects and packages

| Unit | Manifest | Kind | Ships as |
|------|----------|------|----------|
| `timewarp-amuru` | `source/timewarp-amuru/timewarp-amuru.csproj` | library, `net11.0`, AOT compatible | `TimeWarp.Amuru` |
| `timewarp-amuru-tools` | `source/timewarp-amuru-tools/timewarp-amuru-tools.csproj` | library, `net11.0`, AOT compatible | `TimeWarp.Amuru.Tools` |
| `timewarp-amuru-analyzers` | `source/timewarp-amuru-analyzers/timewarp-amuru-analyzers.csproj` | Roslyn analyzer, `netstandard2.0`, `IsPackable=false` | inside `TimeWarp.Amuru`, `analyzers/dotnet/cs` (`timewarp-amuru.csproj:54-66`) |
| dev CLI | `tools/dev-cli/dev.cs`, `tools/dev-cli/Directory.Build.props` | runfile, Native AOT, Nuru | not shipped (`bin/dev`) |
| test suite | `tests/timewarp-amuru/multi-file-runners/run-tests.cs`, `tests/timewarp-amuru/Directory.Build.props` | Jaribu runfiles | not shipped |
| samples | 3 runfiles under `samples/` | compiled by `dev verify-samples` | not shipped |
| CliWrap comparison | 8 runfiles under `cliwrap-exit-code-tests/` | in no solution, no `dev` command, and not in the CI path | not shipped |

- `timewarp-amuru.slnx` holds the three `source/` projects only.
- One version for both packages: `source/Directory.Build.props:9` (`3.0.0-beta.18`).
- Central package management: `Directory.Packages.props`. Sources: nuget.org only (`nuget.config:5-6`).
- SDK pin: `global.json:3` (`11.0.100`, `latestFeature`, no prerelease).
- No non-.NET manifest. `tests/.../json-rpc/json-rpc-fixture.py` is a Python child used as a fixture.

## Ownership

From types, namespaces, and Purpose and Design regions.

| Area | Namespace | Owns |
|------|-----------|------|
| `core/` | `TimeWarp.Amuru` | command construction (`command-extensions.cs`), the `Shell` and `ShellBuilder` entry (`shell.cs`, `shell-builder.cs`), execution and capture (`command-result.cs`), timeout classification (`command-result.timeout.cs`), trace context hand-off (`trace-context-propagation.cs`) |
| `testing/` | `TimeWarp.Amuru.Testing` | `AsyncLocal` command mocks |
| `cli-configuration.cs` | `TimeWarp.Amuru` | process-wide command path overrides |
| `script-context.cs`, `app-context-extensions.cs` | `TimeWarp.Amuru` | runfile working directory scope and entry point metadata |
| `json-rpc/` | public types in `TimeWarp.Amuru`, internals in `TimeWarp.Amuru.JsonRpc` | JSON-RPC 2.0 client over one child process; session state is a Ramani machine (`json-rpc-session-machine.cs`) |
| `native/file-system/` | `TimeWarp.Amuru.Native.FileSystem` | file commands in two forms: `Commands` (returns `CommandOutput`) and `Direct` (throws, typed) |
| `native/text/` | `TimeWarp.Amuru.Native.Text` | `SelectString`, `ReplaceInFiles`, `Tail`, same two forms |
| `native/aliases/bash.cs` | `TimeWarp.Amuru.Native.Aliases` | bash names over the native commands |
| `native/path-resolver.cs` | `TimeWarp.Amuru` | PATH lookup |
| Tools `dot-net-commands/` | `TimeWarp.Amuru` | `DotNet.*` builders, build telemetry tags |
| Tools `gh-commands/` | `TimeWarp.Amuru` | `Gh.*` builders, a span per call, typed JSON results |
| Tools `git-commands/` | `TimeWarp.Amuru` | `Git.*` helpers with result records |
| Tools `fzf-command/` | `TimeWarp.Amuru` | `Fzf` builder |
| Tools `nu-get/`, `repo/` | `TimeWarp.Amuru` | nuget.org version reads, version check, repo clean |
| Analyzer | `TimeWarp.Amuru.Analyzers` | AMURU0001 (error), AMURU0002 (warning), AMURU0003 (info); the tables that map a raw command line to a typed builder |
| `tools/dev-cli/` | `DevCli`, `DevCli.Commands`, `DevCli.Endpoints` | build, clean, test, verify-samples, and the CI and release pipeline (`workflow-command.cs`) |

Every `.cs` file under `source/` and `tools/` has a Purpose region. 24 have no Design region; those
are entry points, enums, small records, interfaces, and global usings. There is no Open Questions
region in `source/`, `tools/`, or `tests/`.

## Public API surface

- `TimeWarp.Amuru`: 38 public types, 488 lines in `PublicAPI.Shipped.txt`. Entry points: `Shell`,
  `ShellBuilder`, `CommandResult`, `CommandOutput`, `CommandOptions`, `ICommandBuilder<T>`,
  `CliConfiguration`, `ScriptContext`, `PathResolver`, `JsonRpcClient`, `CommandMock`, and the
  `Native` static classes.
- `TimeWarp.Amuru.Tools`: 1944 lines in `PublicAPI.Shipped.txt`. Entry points: `DotNet`, `Gh`, `Git`,
  `Fzf`, `NuGetPackageService`, `RepoCheckVersionService`, `RepoCleanService`.
- Both `PublicAPI.Unshipped.txt` files hold the header only. RS0016 and RS0017 guard the surface.
- Analyzer diagnostics are also a consumer surface: AMURU0001 is an error in every consumer build.
- CLI routes (repo-internal): `build`, `test`, `verify-samples`, `clean`, `workflow`, plus the
  `TimeWarp.Nuru.DevCli` content routes.
- No HTTP endpoint and no instantiable template.

## Templates and generated output

- No template folder.
- Source generators consumed: the Ramani generator (session machine, and the test-only
  completion machine through a hand-added analyzer path, `tests/timewarp-amuru/Directory.Build.props:40-52`),
  `System.Text.Json` source generation (`gh.json.cs`), and Nuru (dev CLI). The emitted code is not
  tracked and was not read here.
- `TimeWarp.Nuru.DevCli` compiles as source content into the dev CLI from the NuGet cache.

## Analyzers and checks in force

- All .NET analyzers at `latest-all`, warnings as errors, code style in build
  (`Directory.Build.props:30-41`); Roslynator, `TimeWarp.SourceGenerators`, banned APIs
  (`System.Console`, `ProcessStartInfo`), and PublicApiAnalyzers on the two packages.
- Tools relax this: Roslynator is removed under `tools/` (`tools/Directory.Build.props:18-23`).
- Suppressions and file length are ratcheted by baselines in `.tools/timewarp/ganda/audit/`.
- AMURU0001 is lowered to suggestion for four DevCli content files
  (`tools/dev-cli/Directory.Build.targets:24-45`).

## Tests

Counts are files and `public static async Task` methods under `single-file-tests/`. The method count
is a text match, not a test run.

| Folder | Files | Methods | Covers |
|--------|------:|--------:|--------|
| `core` | 28 (plus the `argv-echo` child) | 219 | `core/`, `testing/` |
| `configuration` | 4 | 8 | `cli-configuration.cs` |
| `script-support` | 4 | 12 | `script-context.cs`, `app-context-extensions.cs` |
| `json-rpc` | 4 (plus an MCP server child) | 64 | `json-rpc/` |
| `native`, `native/file-system` | 24 | 97 | path resolver, file commands, bash aliases |
| `native/text` | 11 | 167 | text commands |
| `dot-net-commands` | 27 | 315 | `DotNet.*` |
| `gh-commands` | 3 | 37 | `Gh.*` |
| `git-commands` | 19 | 58 | `Git.*` |
| `fzf-command` | 15 | 37 | `Fzf` |
| `repo-services` | 4 | 37 | `nu-get/`, `repo/` |
| `analyzers` | 2 | 31 | the analyzer, and table parity with the public builders |

No test file covers `tools/dev-cli/`, including the release path in `workflow-command.cs`. CI runs on
Linux only (`.github/workflows/workflow.yml:42`), while the library has Windows branches.

Status: complete
