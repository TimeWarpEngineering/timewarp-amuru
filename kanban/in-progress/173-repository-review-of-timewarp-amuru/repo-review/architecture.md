# Architecture: observed and intended

Snapshot `5fd887f`. The proposed diagram is a recommendations output, not part of this file.

## Observed edges

One edge set feeds the diagram and the leak check. Paths are shortened: `core.csproj` is
`source/timewarp-amuru/timewarp-amuru.csproj`, `tools.csproj` is
`source/timewarp-amuru-tools/timewarp-amuru-tools.csproj`.

```mermaid
graph TD
  subgraph shipped["Shipped packages"]
    Tools["TimeWarp.Amuru.Tools"]
    Core["TimeWarp.Amuru"]
  end
  Analyzers["timewarp-amuru-analyzers<br/>(packed inside TimeWarp.Amuru)"]
  Tests["tests (run-tests, single files)"]
  DevCli["tools/dev-cli"]
  Samples["samples"]
  Ramani["TimeWarp.Ramani"]
  Terminal["TimeWarp.Terminal"]
  Nuru["TimeWarp.Nuru"]
  NuruDevCli["TimeWarp.Nuru.DevCli"]
  Jaribu["TimeWarp.Jaribu"]

  Tools -->|E1| Core
  Core -.->|"E2 analyzer, packed"| Analyzers
  Core -->|E3| Ramani
  Core -->|E4| Terminal
  Tools -.->|"E5 undeclared, public signature"| Terminal
  Tests -->|E6| Core
  Tests -->|E7| Tools
  Tests -->|E8| Analyzers
  Tests -->|E9| Jaribu
  Tests -->|E10| Terminal
  Core -.->|"E11 InternalsVisibleTo"| Tests
  DevCli -->|E12| Core
  DevCli -->|E13| Tools
  DevCli -.->|"E14 analyzer"| Analyzers
  DevCli -->|E15| Nuru
  DevCli -->|E16| NuruDevCli
  Samples -->|E17| Core
```

| Edge | Reference | Source |
|------|-----------|--------|
| E1 | `ProjectReference` | `tools.csproj:14` |
| E2 | `ProjectReference`, `OutputItemType="Analyzer"`, no output assembly; packed | `core.csproj:48-51`, `:54-66` |
| E3 | `PackageReference` | `core.csproj:15` |
| E4 | `PackageReference` | `core.csproj:16` |
| E5 | none in `tools.csproj`. `RepoCleanService(ITerminal)` is public | `source/timewarp-amuru-tools/public-api/PublicAPI.Shipped.txt:1554`, `source/timewarp-amuru-tools/repo/repo-clean-service.cs:30` |
| E6, E7 | `ProjectReference` | `tests/timewarp-amuru/Directory.Build.props:14`, `:15` |
| E8 | `ProjectReference` as analyzer; two test files reference it as a library | `tests/timewarp-amuru/Directory.Build.props:18-21`; `analyzers/shell-builder-analyzer.cs:3`, `analyzers/typed-builder-table.cs:3` |
| E9, E10 | `PackageReference` | `tests/timewarp-amuru/Directory.Build.props:22`, `:23` |
| E11 | three `InternalsVisibleTo` friends, all test assemblies | `core.csproj:24-26` |
| E12, E13 | `ProjectReference` | `tools/dev-cli/Directory.Build.props:57`, `:58` |
| E14 | `ProjectReference` as analyzer | `tools/dev-cli/Directory.Build.props:61-64` |
| E15, E16 | `PackageReference` | `tools/dev-cli/Directory.Build.props:69`, `:70` |
| E17 | `#:project` | `samples/app-context-extensions-example.cs:2`, `samples/script-context-example.cs:2`, `samples/json-rpc/aot-json-rpc-example.cs:2` |

Third-party packages left off the diagram: `CliWrap` (`core.csproj:14`) and `NuGet.Versioning`
(`tools.csproj:18`). Neither appears in a public signature (`PublicAPI.Shipped.txt` of both packages),
so neither is a leak. The `TimeWarp.SourceGenerators` and `TimeWarp.Build.Tasks` references
(`Directory.Build.props:61-62`) are private build assets.

### Edges inside one assembly

Folders in `TimeWarp.Amuru` are not packages, so these are not package cycles.

| Edge | Source |
|------|--------|
| `core` -> `json-rpc` | `core/shell-builder.cs:197`, `:213` |
| `json-rpc` -> `core` | `json-rpc/json-rpc-client-builder.cs:18`, `json-rpc/json-rpc-child-process.cs:434` |
| `core` -> `testing` | `core/command-result.cs:190` |
| `core` -> `cli-configuration` | `core/command-extensions.cs:72` |
| `native` -> `core` | `native/file-system/commands/commands.shared.cs:19` (`CommandOutput` only) |
| `native/text` -> `native/file-system` | `native/text/text-files.cs:208`, `:226`, `:239` |

`core` and `json-rpc` reference each other. No source states a rule about folders.

### Edges across repositories

- `TimeWarp.Jaribu` 1.0.0-beta.25 depends on `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools`
  3.0.0-beta.17, and `TimeWarp.Nuru` 4.0.0-beta.28 depends on `TimeWarp.Amuru` 3.0.0-beta.17
  (their nuspec files in the NuGet cache). The tests and the dev CLI use both, so this repository
  is built and tested with packages that are built on its previous release.
- `TimeWarp.Ramani` and `TimeWarp.Terminal` do not depend on Amuru. The shipped packages form no
  cycle.

## Cycles and leaks

- **Cycles:** none among projects and none among the shipped packages.
- **Transitive leak (candidate for `gitrepo`):** E5. The published `TimeWarp.Amuru.Tools`
  3.0.0-beta.17 nuspec declares `TimeWarp.Amuru` and `NuGet.Versioning` only, while
  `RepoCleanService` takes a `TimeWarp.Terminal.ITerminal`. The type resolves today because
  `TimeWarp.Amuru` brings `TimeWarp.Terminal` along. The fact is structural and needs no stated
  rule; the boundary reviewer owns the finding.

## Intended constraints

| # | Rule | Intent source | Holds in the snapshot | Machine check |
|---|------|---------------|-----------------------|---------------|
| I1 | `TimeWarp.Amuru.Tools` references `TimeWarp.Amuru`; core never references Tools | task 094-003 kitchen (Results); `typed-builder-table.cs` Design ("a dependency cycle") | yes | partial: a project cycle fails restore. No direction check. Proposed: `PackageConformance.Check` test |
| I2 | Tools gets no `InternalsVisibleTo` from core and builds commands through `Shell.Run` | comment at `core.csproj:22`; task 094-003 and 139 kitchens | yes | none. Proposed: the same conformance test, or an audit check on friend names |
| I3 | Tools does not reference `TimeWarp.Ramani` | task 139 kitchen (Description, Notes) | yes: no direct reference and no use in source. Ramani still reaches Tools through core | none. Proposed: conformance test |
| I4 | The analyzer references neither package; its rows name builders as text | `typed-builder-table.cs` Design | yes | existing: `analyzers/typed-builder-table.cs` test reflects over the public builders |
| I5 | No `System.Console` or `ProcessStartInfo` outside the two stated boundaries (TTY passthrough, JSON-RPC child) | `BannedSymbols.txt`; Design in `command-result.cs` and `json-rpc-child-process.cs` | yes: two `RS0030` suppressions in `source/` | existing: BannedApiAnalyzers plus the suppression baseline |
| I6 | One version for every package | Design in `workflow-command.cs` | yes: no `<Version>` in a csproj | existing: release gate in `workflow-command.cs`, release mode only |
| I7 | Public surface changes are recorded | PublicApiAnalyzers on both packages | yes | existing: RS0016, RS0017 as errors |
| I8 | Never-ran, timeout, and mock behaviour contracts | Design in `command-extensions.cs`, `command-result.cs`, `mock-state.cs` | for `core` to verify | tests only |
| I9 | Core holds `core/`, `testing/`, `interfaces/`, `native/`, `ScriptContext`, `CliConfiguration`, `AppContextExtensions`; the builders, `nu-get/`, and `repo/` live in Tools | task 094-003 kitchen (Description); task 094 kitchen (purpose statement) | yes. `json-rpc/` came to core later (task 139) | none |

No rule above is broken by an observed edge.

### Evidence gaps

- **G1. What may depend on `TimeWarp.Terminal` in Tools?** Task 094-003 settles Terminal as a core
  dependency and says nothing about Tools' public API. Checked: `tools.csproj`, the Design region of
  `repo-clean-service.cs`, the kitchen. The rule would live in a Design region or a conformance test.
- **G2. Direction between `core/`, `json-rpc/`, `testing/`, and `native/` folders.** No Design region
  or check states one. The rule would live in the Design region of `shell-builder.cs`.
- **G3. Status of `cliwrap-exit-code-tests/`.** No build, test, or CI path compiles it, and no region
  or manifest states why it stays.

## Leads for the boundary reviewers

Unverified pointers seen while tracing edges. They are not findings and have no ids.

- `core`, `jsonrpc`: `cli-configuration.cs` Design says overrides "apply everywhere", but the only
  caller of `GetCommandPath` is `core/command-extensions.cs:72`. `json-rpc/` uses neither
  `CliConfiguration` nor `CommandMock`. Check what `AsJsonRpcClient` does with a path override, a
  mock scope, and a `.cs` target on Windows.
- `nativefs`: `PathResolver` is public and has no caller in `source/` or `tools/`.
- `gitrepo`, `dotnet`: `type-stem-identifier-attribute.cs` is byte-identical in both packages.
- `gitrepo`: `repo/` runs git through raw `Shell.Builder("git")` in three places beside the `Git`
  helpers (`repo-check-version-service.cs:263`, `:277`; `repo-clean-service.cs:206`).
- `build`: `AnalyzerReleases.Shipped.md` is empty and all three rules sit in Unshipped, although the
  analyzer has shipped since task 150. `Directory.Packages.props:35` describes self pins for hook
  runfiles; the pins are gone and the hooks are shell scripts. `build-command.cs` has a `verbose`
  constant that is always false. `DevCli` code uses three namespaces.
- `docs`: `CLAUDE.md` imports `@Agents.md` while the file is `AGENTS.md`, which a case-sensitive
  file system does not resolve. `AGENTS.md:42` names `.ai/04-csharp-coding-standards.md`, and no
  `.ai/` folder exists. `documentation/user/installation.md:65` and `:74` install 1.0.0-beta.10.

Status: complete
