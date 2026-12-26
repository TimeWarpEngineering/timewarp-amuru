<p align="center"><img src="https://raw.githubusercontent.com/TimeWarpEngineering/timewarp-amuru/master/assets/mascot/amuru-hero.png" alt="Amuru, the TimeWarp Amuru mascot" width="240" /></p>

[![Stars](https://img.shields.io/github/stars/TimeWarpEngineering/timewarp-amuru?logo=github)](https://github.com/TimeWarpEngineering/timewarp-amuru)
[![workflow](https://github.com/TimeWarpEngineering/timewarp-amuru/actions/workflows/workflow.yml/badge.svg)](https://github.com/TimeWarpEngineering/timewarp-amuru/actions)
[![Forks](https://img.shields.io/github/forks/TimeWarpEngineering/timewarp-amuru)](https://github.com/TimeWarpEngineering/timewarp-amuru)
[![License](https://img.shields.io/github/license/TimeWarpEngineering/timewarp-amuru.svg?style=flat-square&logo=github)](https://github.com/TimeWarpEngineering/timewarp-amuru/issues)
[![Issues Open](https://img.shields.io/github/issues/TimeWarpEngineering/timewarp-amuru.svg?logo=github)](https://github.com/TimeWarpEngineering/timewarp-amuru/issues)
[![OpenSSF Scorecard](https://api.scorecard.dev/projects/github.com/TimeWarpEngineering/timewarp-amuru/badge)](https://scorecard.dev/viewer/?uri=github.com/TimeWarpEngineering/timewarp-amuru)

[![nuget](https://img.shields.io/nuget/v/TimeWarp.Amuru?logo=nuget)](https://www.nuget.org/packages/TimeWarp.Amuru/)
[![nuget](https://img.shields.io/nuget/dt/TimeWarp.Amuru?logo=nuget)](https://www.nuget.org/packages/TimeWarp.Amuru/)

[![Twitter](https://img.shields.io/twitter/url?style=social&url=https%3A%2F%2Fgithub.com%2FTimeWarpEngineering%2Ftimewarp-amuru)](https://twitter.com/intent/tweet?url=https://github.com/TimeWarpEngineering/timewarp-amuru)
[![Dotnet](https://img.shields.io/badge/dotnet-11.0-blue)](https://dotnet.microsoft.com)

[![Discord](https://img.shields.io/discord/715274085940199487?logo=discord)](https://discord.gg/7F4bS2T)
[![Twitter](https://img.shields.io/twitter/follow/StevenTCramer.svg)](https://twitter.com/intent/follow?screen_name=StevenTCramer)
[![Twitter](https://img.shields.io/twitter/follow/TheFreezeTeam1.svg)](https://twitter.com/intent/follow?screen_name=TheFreezeTeam1)

<img src="https://raw.githubusercontent.com/TimeWarpEngineering/timewarpengineering.github.io/refs/heads/master/images/LogoNoMarginNoShadow.svg" alt="logo" height="120" style="float: right" />

# TimeWarp.Amuru

*Amuru means "command" in Swahili*

**TimeWarp.Amuru** is a fluent API library for elegant command-line execution in C#. It transforms shell scripting into a type-safe, IntelliSense-friendly experience with a simple static `Builder()` method, async operations, and shell-like error handling.

Designed for modern C# developers, TimeWarp.Amuru brings the power of shell scripting directly into your C# code. Whether you're building automation tools, DevOps scripts, or integrating command-line tools into your applications, TimeWarp.Amuru provides the elegant, type-safe API you need.

## Why TimeWarp.Amuru?

- **Zero Learning Curve**: If you know C#, you already know how to use TimeWarp.Amuru
- **IntelliSense Everything**: Full IDE support with autocomplete, parameter hints, and documentation
- **Type Safety**: Catch errors at compile-time, not runtime
- **No String Escaping Hell**: Use C# arrays and parameters naturally
- **Native AOT Ready**: Both packages declare and validate AOT/trimming compatibility
- **JSON-RPC 2.0**: Request and response over a child process, with `System.Text.Json` and no Newtonsoft.Json dependency
- **Built for .NET 11**: Modern C# features and first-class file-based app (runfile) support
- **Script or Library**: Use it in quick scripts or production applications

## Give a Star! :star:

If you find this project useful, please give it a star. Thanks!

## Installation

```bash
# Core library: process execution, mocking, native file and text operations
dotnet add package TimeWarp.Amuru --prerelease

# Optional: fluent builders for dotnet/gh/git/fzf plus repo services
dotnet add package TimeWarp.Amuru.Tools --prerelease
```

See [GitHub Releases](https://github.com/TimeWarpEngineering/timewarp-amuru/releases) for available versions and release notes.

Or reference in your C# runfile:
```csharp
#:package TimeWarp.Amuru@*-*
```

Both packages share the `TimeWarp.Amuru` namespace — adding the Tools reference lights up `DotNet.*`, `Git.*`, and `Fzf.*` with no code changes.

### Optional: CLI Tools

```bash
# Global CLI tool with additional utilities (private package)
dotnet tool install --global TimeWarp.Ganda --source https://nuget.pkg.github.com/TimeWarpEngineering/index.json
```

See the [Ganda repository](https://github.com/TimeWarpEngineering/timewarp-ganda) for details.

## Quick Start

```csharp
#!/usr/bin/dotnet --
#:package TimeWarp.Amuru@*-*

using TimeWarp.Amuru;
using static System.Console;

// Default behavior - stream to console (like bash/PowerShell)
await Shell.Builder("npm").WithArguments("install").RunAsync();

// Capture output when needed
CommandOutput result = await Shell.Builder("git").WithArguments("status").CaptureAsync();
if (result.Success)
{
    WriteLine($"Git says: {result.Stdout}");
}

// Stream large files without memory issues
await foreach (string line in Shell.Builder("tail").WithArguments("-f", "/var/log/app.log").StreamStdoutAsync())
{
    WriteLine($"Log: {line}");
}

// Chain commands with pipelines
CommandOutput found = await Shell.Builder("find")
    .WithArguments(".", "-name", "*.cs")
    .Pipe("grep", "async")
    .CaptureAsync();
WriteLine($"Found {found.GetLines().Length} async lines");

// Work with CommandOutput
CommandOutput output = await Shell.Builder("docker").WithArguments("ps").CaptureAsync();
WriteLine($"Exit code: {output.ExitCode}");
WriteLine($"Success: {output.Success}");
WriteLine($"Stdout: {output.Stdout}");
WriteLine($"Stderr: {output.Stderr}");
WriteLine($"Combined: {output.Combined}");

CancellationToken cancellationToken = CancellationToken.None;
// Use the fluent builder API for complex commands
CommandOutput log = await Shell.Builder("git")
    .WithArguments("log", "--oneline", "-n", "10")
    .WithWorkingDirectory("/my/repo")
    .CaptureAsync(cancellationToken);

// Provide standard input to commands
CommandOutput grepResult = await Shell.Builder("grep")
    .WithArguments("pattern")
    .WithStandardInput("line1\nline2 with pattern\nline3")
    .CaptureAsync();

// Full interactive mode for stream-based tools (fzf, REPLs)
await Shell.Builder("fzf").PassthroughAsync();

// TUI applications (vim, nano, edit) need true TTY passthrough
await Shell.Builder("vim")
    .WithArguments("myfile.txt")
    .TtyPassthroughAsync();
```

### Tool Builders (TimeWarp.Amuru.Tools)

```csharp
// Global dotnet options
CommandOutput sdks = await DotNet.WithListSdks().CaptureAsync();
CommandOutput version = await DotNet.WithVersion().CaptureAsync();

// Base builder for custom arguments
CommandOutput custom = await DotNet.Builder()
    .WithArguments("--list-runtimes")
    .CaptureAsync();

// Build and test with streaming output
await DotNet.Build()
    .WithConfiguration("Release")
    .RunAsync();

await DotNet.Test()
    .WithFilter("Category=Unit")
    .RunAsync();

// Git operations with typed results
string? repoRoot = Git.FindRoot();
GitWorktreeListResult listed = await Git.WorktreeListPorcelainAsync("/my/repo");
if (!listed.Success) throw new InvalidOperationException(listed.ErrorMessage);
IReadOnlyList<WorktreeEntry> worktrees = listed.Entries;

// GitHub CLI with a span per call (see "GitHub CLI Spans")
GhRunListResult runs = await Gh.Run().List()
    .WithRepo("TimeWarpEngineering/timewarp-amuru")
    .WithWorkflow("workflow.yml")
    .WithLimit(5)
    .ListRunsAsync();

// Check selection.FzfSelectionStatus before reading selection.Items or selection.Error.
FzfSelection selection = await Fzf.Builder()
    .FromInput("file1.txt", "file2.txt", "file3.txt")
    .WithPreview("cat {}")
    .SelectAsync();
```

## Key Features

- **Shell-Like Default**: `RunAsync()` streams to console just like bash/PowerShell
- **Explicit Capture**: `CaptureAsync()` for when you need to process output
- **Memory-Efficient Streaming**: `IAsyncEnumerable` for large data without buffering
- **One Result Type**: `CommandOutput` with Stdout, Stderr, Combined, ExitCode, Success, and RunTime — from every execution mode
- **Shell-Like Error Handling**: non-zero exit codes are values, not exceptions; strict validation is one opt-in call away
- **Built-In Command Mocking**: `CommandMock` with strict-by-default matching — tests can never silently run real commands
- **Pipeline Support**: Chain commands with Unix-like pipe semantics
- **Standard Input Support**: Provide stdin to commands with `.WithStandardInput()` (text) or `.WithStandardInputFile()` (a file, streamed)
- **Stdout Tee**: `.WithStandardOutputTee(path)` copies stdout to a file byte for byte as it arrives, while the normal capture still works
- **NO CACHING Philosophy**: Like shells, commands run fresh every time
- **Cancellation Support**: Full CancellationToken support throughout
- **Per-command timeout**: a child that exits during the grace period keeps its own exit code; if the grace period elapses, `WithTimeout` reports `TimedOut` and exit 124. A descendant that holds a pipe is cut off at the armed deadline with the child's code. A caller cancellation token still cancels
- **Cross-Platform**: Works on Windows, Linux, and macOS (including `.cs` script execution on Windows via the dotnet host)
- **Interactive Commands**: `PassthroughAsync()` for stream-based tools, `TtyPassthroughAsync()` for TUI apps (vim, nano), `SelectAsync()` for selection tools
- **.NET 11 Script Support**: AppContext extensions and ScriptContext for file-based apps
- **Native text**: `Direct.SelectString` and `Direct.ReplaceInFiles` for a single file, and `Tail` under `TimeWarp.Amuru.Native.Text`. See [Native text commands](https://github.com/TimeWarpEngineering/timewarp-amuru/blob/master/documentation/developer/reference/native-text-commands.md)

## Output Handling

### Core API Methods

```csharp
// RunAsync() - Default shell behavior, streams to console
await Shell.Builder("npm").WithArguments("install").RunAsync();
// Returns: exit code (int)

// CaptureAsync() - Silent execution with full output capture
CommandOutput result = await Shell.Builder("git").WithArguments("status").CaptureAsync();
// Returns: CommandOutput; no console output

// RunAndCaptureAsync() - Stream to console AND capture
CommandOutput logged = await Shell.Builder("npm").WithArguments("run", "build").RunAndCaptureAsync();

// PassthroughAsync() - Stream-based interactive tools (fzf, REPLs)
CommandOutput fzfResult = await Shell.Builder("fzf").PassthroughAsync();

// TtyPassthroughAsync() - True TTY for TUI applications (vim, nano, edit)
CommandOutput vimResult = await Shell.Builder("vim").WithArguments("file.txt").TtyPassthroughAsync();

// SelectAsync() - Selection tools (shows UI on stderr, captures stdout selection)
string selected = await Shell.Builder("fzf").SelectAsync();
```

### The CommandOutput Type

```csharp
CommandOutput output = await Shell.Builder("docker").WithArguments("ps").CaptureAsync();

// Access individual streams
Console.WriteLine($"Stdout: {output.Stdout}");
Console.WriteLine($"Stderr: {output.Stderr}");
Console.WriteLine($"Combined: {output.Combined}"); // Captured in arrival order

// Check status
Console.WriteLine($"Exit code: {output.ExitCode}");
Console.WriteLine($"Success: {output.Success}"); // ExitCode == 0
Console.WriteLine($"Runtime: {output.RunTime}");

// Line processing (interior blank lines preserved; no trailing empty entry)
foreach (string line in output.GetLines())
{
    Console.WriteLine(line);
}

// Or line-level access with source-stream metadata
foreach (OutputLine line in output.OutputLines)
{
    Console.WriteLine($"{(line.IsError ? "ERR" : "OUT")}: {line.Text}");
}
```

### Streaming Large Data

```csharp
CancellationToken cancellationToken = CancellationToken.None;
// Stream lines as they arrive (no buffering)
await foreach (string line in Shell.Builder("tail")
    .WithArguments("-f", "/var/log/app.log")
    .StreamStdoutAsync(cancellationToken))
{
    Console.WriteLine($"Log: {line}");
}
```

### Method Comparison

| Method | Console Output | Captures | Returns | Primary Use Case |
|--------|---------------|----------|---------|------------------|
| `RunAsync()` | ✅ Real-time | ❌ | Exit code | Default scripting |
| `CaptureAsync()` | ❌ Silent | ✅ All streams | CommandOutput | Process output |
| `RunAndCaptureAsync()` | ✅ Real-time | ✅ All streams | CommandOutput | Logging + capture |
| `PassthroughAsync()` | ✅ Piped | ❌ | CommandOutput | Stream-based interactive |
| `TtyPassthroughAsync()` | ✅ TTY | ❌ | CommandOutput | TUI apps (vim, nano) |
| `SelectAsync()` | ✅ UI only | ✅ Selection | string | Selection tools |
| `StreamStdoutAsync()` | ❌ | ✅ As stream | IAsyncEnumerable | Large data |

### Design Philosophy: NO CACHING

TimeWarp.Amuru intentionally does NOT cache command results:

```csharp
// Shells don't cache - neither do we
await Shell.Builder("date").RunAsync();  // Shows current time
await Shell.Builder("date").RunAsync();  // Shows NEW current time

// If you need caching, it's trivial in C#:
CommandOutput? cachedResult = null;
async Task<CommandOutput> GetResultAsync() =>
    cachedResult ??= await Shell.Builder("expensive-command").CaptureAsync();
CommandOutput result = await GetResultAsync();
```

## Error Handling

TimeWarp.Amuru handles failure the way shells do: **a non-zero exit code is a value you inspect, not an exception**.

### Default Behavior (Never Throws on Exit Codes)
```csharp
CommandOutput result = await Shell.Builder("ls").WithArguments("/nonexistent").CaptureAsync();

if (!result.Success)
{
    Console.WriteLine($"Command failed with exit code: {result.ExitCode}");
    Console.WriteLine($"Error: {result.Stderr}");
}
```

### Strict Validation (Opt-in Throwing)
```csharp
// Throws on any non-zero exit code
await Shell.Builder("git")
    .WithArguments("push")
    .WithZeroExitCodeValidation()
    .RunAsync();
```

### Commands That Never Ran
An empty/invalid command or a failed pipeline composition never throws, but it is never mistaken for success either — it reports `CommandResult.NeverRanExitCode` (-1):

```csharp
CommandOutput result = await Shell.Builder("").CaptureAsync();
// result.Success == false, result.ExitCode == CommandResult.NeverRanExitCode
```

A **missing executable** returns `NotFound == true`, `Success == false`, and `NeverRanExitCode` under default validation. `Stderr` contains the launch error. For calls that return only an exit code, text, or a stream, inspect `LastOutput` on the built `CommandResult`. Strict validation preserves the launch exception. TTY passthrough always reports the result.

### Cancellation and Timeouts
```csharp
// With explicit cancellation token
using CancellationTokenSource cts = new(TimeSpan.FromSeconds(30));
await Shell.Builder("long-running-command").RunAsync(cts.Token);

// Per-command limit. Default validation reports the timeout instead of throwing.
CommandOutput output = await Shell.Builder("long-running-command")
    .WithTimeout(TimeSpan.FromSeconds(30))
    .CaptureAsync();
// output.TimedOut is true and output.ExitCode is 124 when the grace period elapses.
// A child that exits during the grace period keeps its own exit code and TimedOut stays false.
```

### Trace Context Propagation
When `Activity.Current` is set at the moment a command starts, Amuru sets `TRACEPARENT` (and `TRACESTATE` when the activity has one) on the child process, so the child's spans join your trace. Every launch path does this, including pipelines, `TtyPassthroughAsync`, and `AsJsonRpcClient`. There is nothing to call. With no current activity, the child keeps whatever `TRACEPARENT` your process inherited.

A value you set wins. To opt a child out, remove the variables:

```csharp
await Shell.Builder("tool")
    .WithEnvironmentVariable("TRACEPARENT", null)
    .WithEnvironmentVariable("TRACESTATE", null)
    .RunAsync();
```

### GitHub CLI Spans
`gh` emits no OpenTelemetry of its own. The `Gh` builders in `TimeWarp.Amuru.Tools` open one span per execution (all `CommandBuilder<TBuilder>` execution modes, including `TtyPassthroughAsync`, `SelectAsync` and streaming, plus the typed methods) on the `ActivitySource` named `Gh.ActivitySourceName` (`TimeWarp.Amuru.Gh`). Subscribe to it, for example in Nuru's `UseTelemetry` activity sources, and each `gh` call shows up as a child of your span, with `TRACEPARENT` naming it.

| Builder | Command |
|---------|---------|
| `Gh.Run().List()` / `.Download(runId)` | `gh run list` / `gh run download` |
| `Gh.Api(endpoint)` | `gh api` |
| `Gh.Auth().Token()` / `.Status()` | `gh auth token` / `gh auth status` |
| `Gh.Issue().List()` / `.Create()` | `gh issue list` / `gh issue create` |
| `Gh.Pr().View()` / `.Create()` / `.Merge()` | `gh pr view` / `create` / `merge` |
| `Gh.Release().Create(tag)` | `gh release create` |

Use `WithRepo` and `WithLimit` where the command supports them. On list and view builders, pass the jq filter with the JSON fields, as in `Gh.Run().List().WithJson(["name"], ".[].name")`. Only `Gh.Api(...)` has `WithJq`. For commands without a typed builder, pass only fixed command words, as in `Gh.Command("run", "view")`. Use `WithArgument` for each flag and value so they stay out of the span.

The span is named `gh <verb> <sub-verb>` (`gh run list`, `gh api`) and carries `gh.command`, `gh.repo` (only the final `owner/repo` from `WithRepo`, omitted when the pair cannot be identified), `gh.api.endpoint` (the path only, no query string or host), `gh.exit_code`, and `gh.elapsed_ms`. A non-zero exit sets Error status. Arguments, field values, bodies, stdout (the `auth token` output), and exception text never reach the span. `Build()` returns the `CommandResult` without a span.

```csharp
CommandOutput auth = await Gh.Auth().Status().CaptureAsync();
CommandOutput pr = await Gh.Pr().View(42).WithJson("state").CaptureAsync();
CommandOutput artifacts = await Gh.Api("repos/{owner}/{repo}/actions/runs/123/artifacts").CaptureAsync();
```

`Gh.Run().List().ListRunsAsync()` returns a typed `GhRunListResult`. Use `CaptureAsync()` for raw output.

## Analyzers

`TimeWarp.Amuru` ships a Roslyn analyzer (`analyzers/dotnet/cs`), so every consumer gets these
diagnostics at compile time. They fire on `Shell.Builder(...)` and `Shell.Run(...)` when the
executable is a string literal or a constant. A computed executable is not reported.

| Id | Default | Reports |
|----|---------|---------|
| `AMURU0001` | error | `dotnet` with a verb that has a typed builder, for example `Use DotNet.Run() (TimeWarp.Amuru.Tools) instead of Shell.Builder("dotnet") with "run"`. For an unsupported subcommand such as `dotnet package update`, use `DotNet.Builder()` until a typed builder exists. When the verb cannot be read, the message names the `DotNet.*` builders. Also `gh` with a command a `Gh` builder covers (`gh run list` → `Gh.Run().List()`); the sub-verb must be the second argument, and other `gh` commands are not reported. |
| `AMURU0002` | warning | `dotnet` with a verb that has no typed builder yet. Use `DotNet.Builder()` until a typed builder exists and file a task in timewarp-amuru for one. The analyzer treats `dotnet app.dll` as `dotnet exec`. For a local tool (`dotnet fixie`), the message also points at `DotNet.Tool().Run(...)`. |
| `AMURU0003` | info | `git` with the exact command line an existing `Git.*` helper runs, for example `git worktree add <path> <branch>` → `Git.WorktreeAddAsync()`. Another flag, ref, remote, or extra argument is a different operation and is not reported, and neither is a call whose arguments the analyzer cannot see in full (a spread, an array variable, a builder stored for later). |

The typed builders live in `TimeWarp.Amuru.Tools`. A project that references only
`TimeWarp.Amuru` adds that package to fix the diagnostic. The verb-to-builder table is
`TypedBuilderTable` in `source/timewarp-amuru-analyzers`; a test fails when it drifts from the
public `DotNet` or `Gh` surface.

Change a severity per repository in `.editorconfig`:

```ini
[*.cs]
# Make the git hint a warning in this repo.
dotnet_diagnostic.AMURU0003.severity = warning
```

Where a raw shell is the point, suppress the one call and say why:

```csharp
// The nested dotnet run is the tool's own command line; DotNet.Tool() does not cover it yet.
#pragma warning disable AMURU0001
await Shell.Builder("dotnet").WithArguments("tool", "run", "x", "--", "dotnet", "run").RunAsync();
#pragma warning restore AMURU0001
```

## Testing and Mocking

### CommandMock (Recommended)

`CommandMock` intercepts command execution in-process — no mock executables needed. It is **strict by default**: a command with no matching setup throws instead of silently running the real thing.

```csharp
using TimeWarp.Amuru.Testing;

using (CommandMock.Enable())
{
    CommandMock.Setup("git", "status")
        .Returns("On branch main\nnothing to commit");

    CommandOutput output = await Shell.Builder("git").WithArguments("status").CaptureAsync();
    // output.Stdout == "On branch main\nnothing to commit" — no real git ran

    CommandMock.VerifyCalled("git", "status");
}

// Simulate failures and exceptions
using (CommandMock.Enable())
{
    CommandMock.Setup("git", "push").ReturnsError("remote: Permission denied", 128);
    CommandMock.Setup("flaky-tool").Throws(new TimeoutException("simulated"));
    CommandMock.Setup("slow-tool").Delays(TimeSpan.FromSeconds(2));
    // ...
}

// Mixed mocked + real commands (opt out of strict mode)
using (CommandMock.Enable(MockBehavior.Loose))
{
    CommandMock.Setup("deploy-tool").Returns("deployed");
    // unmocked commands fall through to real execution
}
```

Mocking is scoped per async context (parallel tests stay isolated) and covers every execution mode — run, capture, streaming, select, and passthrough. `Pipe` compositions are the documented exception (use loose mode).

### CliConfiguration (Path Overrides)

For cases where you want a real replacement executable, redirect a command process-wide:

```csharp
CliConfiguration.SetCommandPath("fzf", "/tmp/mock-bin/fzf");
// ... code using fzf now runs the replacement ...
CliConfiguration.Reset();
```

`SetCommandPath` resolves relative paths when you register them. Use `ClearCommandPath` to remove one override or `Reset` to remove all of them. Overrides apply to the whole process. Use `CommandMock` for per-test isolation.

## .NET 11 File-Based App Support

TimeWarp.Amuru provides specialized support for .NET 11 file-based apps (single-file C# scripts):

- **AppContext Extensions** — `AppContext.EntryPointFilePath()` / `EntryPointFileDirectoryPath()` without magic strings
- **ScriptContext** — scoped working-directory management with cleanup on dispose or process exit (contexts nest safely)
- **`.cs` as a command** — `Shell.Builder("script.cs")` runs another runfile (shebang on Unix, dotnet host on Windows)

📖 **[See the documentation](https://github.com/TimeWarpEngineering/timewarp-amuru/tree/master/documentation/developer/how-to-guides)** for detailed usage guides and examples.

## Architecture

- **Static Entry Point**: Minimal ceremony with `Shell.Builder()` / `Shell.Run()`
- **Two Packages, One Namespace**: `TimeWarp.Amuru` (core) and `TimeWarp.Amuru.Tools` (tool builders); both ship together at one version
- **Shell Semantics**: exit codes are values; composition never throws; nothing is cached
- **Predictable Error Handling**: never-ran, non-zero-exit, and environment failures are all distinguishable
- **Opt-in Complexity**: Advanced features available when needed

See our [Architectural Decision Records](https://github.com/TimeWarpEngineering/timewarp-amuru/blob/master/documentation/conceptual/architectural-decision-records/overview.md) for detailed design rationale.

## Documentation

- **[Documentation overview](https://github.com/TimeWarpEngineering/timewarp-amuru/blob/master/documentation/overview.md)** - Developer guides, references, and samples
- **[Native text commands](https://github.com/TimeWarpEngineering/timewarp-amuru/blob/master/documentation/developer/reference/native-text-commands.md)** - `SelectString`, `ReplaceInFiles`, and `Tail`
- **[2.0.0 release notes](https://github.com/TimeWarpEngineering/timewarp-amuru/blob/master/documentation/release-notes/2.0.0.md)** - Breaking changes and upgrade guide
- **[command-extensions.cs](https://github.com/TimeWarpEngineering/timewarp-amuru/blob/master/source/timewarp-amuru/core/command-extensions.cs)** - Collocated command construction design documentation
- **[command-result.cs](https://github.com/TimeWarpEngineering/timewarp-amuru/blob/master/source/timewarp-amuru/core/command-result.cs)** - Collocated command execution design documentation
- **[Samples](https://github.com/TimeWarpEngineering/timewarp-amuru/tree/master/samples)** - Compiling example scripts referenced against the live source

## Unlicense

[![License](https://img.shields.io/github/license/TimeWarpEngineering/timewarp-amuru.svg?style=flat-square&logo=github)](https://unlicense.org)  
This project is licensed under the [Unlicense](https://unlicense.org).

## Related Packages

- **[TimeWarp.Amuru.Tools](https://www.nuget.org/packages/TimeWarp.Amuru.Tools/)** - Fluent dotnet/git/fzf builders and repo services on top of this library
- **[TimeWarp.Multiavatar](https://www.nuget.org/packages/TimeWarp.Multiavatar/)** - Avatar generation library ([repository](https://github.com/TimeWarpEngineering/timewarp-multiavatar))
- **[TimeWarp.Ganda](https://github.com/TimeWarpEngineering/timewarp-ganda)** - Shell toolkit CLI (private, separate repository)

## Contributing

Your contributions are welcome! Before starting any work, please open a [discussion](https://github.com/TimeWarpEngineering/timewarp-amuru/discussions).

See our [Kanban board](https://github.com/TimeWarpEngineering/timewarp-amuru/blob/master/kanban/overview.md) for current development tasks and priorities.

## Contact

If you have an issue and don't receive a timely response, feel free to reach out on our [Discord server](https://discord.gg/A55JARGKKP).

[![Discord](https://img.shields.io/discord/715274085940199487?logo=discord)](https://discord.gg/7F4bS2T)
