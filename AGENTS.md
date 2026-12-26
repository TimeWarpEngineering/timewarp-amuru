# AGENTS.md

This file provides guidance to agents when working with code in this repository.

## Build/Test Commands
- **Build**: `./bin/dev build` builds both packages (`TimeWarp.Amuru` and `TimeWarp.Amuru.Tools`)
- **Full test suite**: `./bin/dev test` runs the aggregate multi-mode suite
- **Release**: `dev release --dry-run` then `dev release` from a clean, synced master (tag + GitHub Release); the release event promotes the CI-built `Packages-*` artifact, never rebuilds — see `documentation/developer/guides/releasing.md`
- **One version, lockstep**: All packages ship together at the single `<Version>` in `source/Directory.Build.props`. Never add a `<Version>` to a csproj. A project that must not ship sets `IsPackable=false` with a stated reason
- **Single test file**: any file under `tests/timewarp-amuru/single-file-tests/` is a runnable .NET 11 file-based app — `dotnet run <file>.cs`
- **SDK pin**: See `global.json` for the SDK version and roll-forward policy. A different SDK band can fail style analysis (IDE0055)
- **Local development**: Use `#:package TimeWarp.Amuru@*-*` and `#:property RestoreNoCache true` in scripts for fresh package downloads

## Package Layout
- `source/timewarp-amuru/` — **TimeWarp.Amuru** (core): Shell/ShellBuilder/CommandResult/CommandOutput, CommandMock testing, `PathResolver`, `Tail`, single-file `Direct.SelectString` and `Direct.ReplaceInFiles`, ScriptContext. CA2007 (ConfigureAwait) and AOT analyzers enforced. CS1591 is silenced in the root `Directory.Build.props`: shipped projects carry no `///` XML docs, because TWA0053 reports a comment outside a Purpose, Design, or Open Questions region. Put a member's why in the file's `#region Design` as a `- Member: text` bullet, not an XML doc comment
- `source/timewarp-amuru-analyzers/` — Roslyn analyzer (netstandard2.0, not its own package) packed into **TimeWarp.Amuru** under `analyzers/dotnet/cs`: AMURU0001 (error, dotnet verb or gh command with a typed builder), AMURU0002 (warning, dotnet verb with no builder), AMURU0003 (info, git call with a `Git.*` helper). `TypedBuilderTable` is the one verb-to-builder table; `tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` fails when it drifts from the public `DotNet`/`Gh`/`Git` surface. Tests and `tools/dev-cli` run the analyzer through an `Analyzer` ProjectReference. A new `DotNet` or `Gh` builder needs a table row
- `source/timewarp-amuru-tools/` — **TimeWarp.Amuru.Tools**: DotNet/Gh/Git/Fzf fluent builders + repo/nu-get services. `Gh` builders open a span per execution on `Gh.ActivitySourceName`; tags are fixed safe values only (no argv, stdout, or tokens). Ships at the same `<Version>` as core (inherited from `source/Directory.Build.props`); no per-csproj version

## Public API surface

`Microsoft.CodeAnalysis.PublicApiAnalyzers` (CPM, currently 5.6.0) is referenced only by the packable projects `source/timewarp-amuru/timewarp-amuru.csproj` and `source/timewarp-amuru-tools/timewarp-amuru-tools.csproj`, with `PrivateAssets=all`. Tests, samples, and `tools/dev-cli` do not reference it. RS0016 (public API missing from the files) and RS0017 (file entry missing from source) are warnings; root `TreatWarningsAsErrors` turns them into build errors, including in CI.

Each packable project has `public-api/PublicAPI.Shipped.txt` (surface already in a release) and `public-api/PublicAPI.Unshipped.txt` (changes not yet released). Roslyn requires those basenames. The `public-api` folder is in `kebab-path-names.prune` so the audit allows them, and each csproj lists them as `AdditionalFiles`. Both files start with `#nullable enable`. Unshipped is only that header when nothing is pending.

- **Add a public member:** add its line to that project's `PublicAPI.Unshipped.txt`. In the IDE, the RS0016 code fix "Add all items to public API" (or the single-symbol fix) writes the line. From the CLI: `dotnet format analyzers <project>.csproj --diagnostics RS0016 --severity warn`.
- **Remove a public member:** delete it from source and add the same line to `PublicAPI.Unshipped.txt` with a `*REMOVED*` prefix. Leave the original line in `PublicAPI.Shipped.txt`. A `*REMOVED*` line whose symbol is still in source is RS0050. `PublicAPI.Shipped.txt` cannot contain `*REMOVED*` (RS0024).
- **Release:** in the version-bump PR, move added Unshipped lines into that project's Shipped file. For each `*REMOVED*` line, delete the matching Shipped line and drop the `*REMOVED*` line. Leave Unshipped as only `#nullable enable`.

## Non-Obvious Patterns
- **Build scripts and dev-cli should use TimeWarp.Amuru**: Prefer `Shell.Builder` over raw `System.Diagnostics.Process`; only use raw process APIs in rare implementation boundaries like true TTY passthrough (`System.Console` and `ProcessStartInfo` are banned via BannedSymbols.txt)
<!-- why: task 207 review M4, missing executable result -->
- **Error-handling contract**: default validation is `None` — non-zero exits are reported via `CommandOutput.ExitCode`/`Success`, never thrown; `WithZeroExitCodeValidation()` opts into throwing. Commands that never ran report `CommandResult.NeverRanExitCode` (-1). For a missing executable, default validation returns `NotFound` true, exit -1 and the launch error in `Stderr`. Strict validation throws `Win32Exception`. `TtyPassthroughAsync` always returns the result. `WithTimeout` sends the graceful signal and waits for the grace period. A child that exits during that wait keeps its own exit code and `TimedOut` stays false (Unix exit 130 for an unhandled SIGINT is that case). A descendant that keeps a pipe open does not hold the run past the armed deadline; that cut-off keeps the child's code. The grace-period kill reports `CommandOutput.TimedOut` and exit `CommandResult.TimeoutExitCode` (124) under default validation, and throws `TimeoutException` under strict validation. Cancelling the caller's token still throws `OperationCanceledException`
- **Mocking is strict by default**: inside `CommandMock.Enable()`, an unmocked command throws; use `CommandMock.Enable(MockBehavior.Loose)` for tests that intentionally mix mocked and real commands
- **Tool-wrapper construction**: builders create commands via the public `Shell.Run(executable, args, options, stdin)` — never via core internals (no InternalsVisibleTo)
- **C# script execution**: `.cs` files get `--` prefix inserted before arguments to prevent dotnet interception; on Windows they route through the `dotnet` host
- **Tests that change CurrentDirectory must restore it** (try/finally) — later tests in the aggregate run depend on running inside the repo
- **Runfile caches can serve STALE ProjectReference builds**: after editing library source, `dotnet run <test>.cs` may run against an old copy of the referenced project. If test behavior contradicts the source you just changed, run `ganda runfile cache --clear`
- **Analyzer overrides**: Different analyzer settings in `tests/`, `samples/` directories; `source/.editorconfig` adds CA2007 for the library projects

## Code Style Rules
See the `tw-csharp` skill and `.editorconfig` for project-specific formatting requirements.

why: task 200 removed unused Native commands (2026-12-26). Task 176, repository review findings RR-docs-01 and RR-docs-12 (2026-12-26)
