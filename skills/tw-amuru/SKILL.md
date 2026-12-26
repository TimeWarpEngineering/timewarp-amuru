---
name: tw-amuru
description: Use TimeWarp.Amuru for process execution instead of System.Diagnostics.Process
---

# Amuru Process Execution

> Agent guide for the TimeWarp.Amuru command contract (`CommandOutput`, default validation `None`). `AGENTS.md` and the library source win if this file drifts. The 2.0 release notes, including breaking changes, are in `documentation/release-notes/2.0.0.md`.

**ALWAYS use `TimeWarp.Amuru` for process execution in .NET.** Do NOT use `System.Diagnostics.Process.Start` directly.

## Package

<!-- why: Task 182 (2026-12-26) targets the beta API and avoids AMURU0001 in execution examples. -->

In a runfile:

```csharp
#:package TimeWarp.Amuru@*-*
#:package TimeWarp.Amuru.Tools@*-*
```

`Shell`, `CommandOutput`, `CommandMock`, `ScriptContext`, and `CliConfiguration` are `TimeWarp.Amuru`. `DotNet`, `Gh`, `Git`, and `Fzf` are `TimeWarp.Amuru.Tools`. Both use the `TimeWarp.Amuru` namespace.

Or via Central Package Management in `Directory.Packages.props`:

```xml
<PackageVersion Include="TimeWarp.Amuru" Version="..." />
```

Find available versions:

```bash
dotnet package search TimeWarp.Amuru --exact-match --prerelease --take 5
```

## Core API: Shell.Builder

All process execution starts with `Shell.Builder(executable)` and uses a fluent builder pattern.

### Execution Modes

```csharp
// RunAsync - streams output to console, returns exit code
int exitCode = await Shell.Builder("npm").WithArguments("run", "build").RunAsync();

// CaptureAsync - captures output silently, returns CommandOutput
CommandOutput output = await Shell.Builder("git").WithArguments("status").CaptureAsync();

// RunAndCaptureAsync - streams to console AND captures output
CommandOutput logged = await Shell.Builder("npm").WithArguments("test").RunAndCaptureAsync();

// PassthroughAsync - interactive stream piping (not a real TTY). Returns CommandOutput.
// Stdout/Stderr are empty because the streams go to the terminal.
CommandOutput passthrough = await Shell.Builder("fzf").PassthroughAsync();

// TtyPassthroughAsync - real TTY inheritance for TUI apps (vim, nano). Returns CommandOutput.
// Never throws on a non-zero exit, even with WithZeroExitCodeValidation.
CommandOutput tty = await Shell.Builder("vim").WithArguments("file.txt").TtyPassthroughAsync();
```

### CommandOutput Properties

```csharp
CommandOutput output = await Shell.Builder("git").WithArguments("log").CaptureAsync();

_ = output.ExitCode;          // int - process exit code (CommandResult.NeverRanExitCode / -1 if it never ran)
_ = output.Success;           // bool - true if ExitCode == 0
_ = output.NotFound;          // bool - true when the executable was missing
_ = output.TimedOut;          // bool - true when the grace period elapsed and the child was killed (exit 124)
_ = output.RunTime;           // TimeSpan - zero for mocks and commands that never ran
_ = output.Stdout;            // string - captured stdout (lazy, thread-safe)
_ = output.Stderr;            // string - captured stderr (lazy, thread-safe)
_ = output.Combined;          // string - interleaved stdout+stderr (lazy, thread-safe)
_ = output.OutputLines;       // IReadOnlyList<OutputLine> - timestamped lines

_ = output.GetLines();        // string[] - combined output lines
_ = output.GetStdoutLines();  // string[] - stdout lines only
_ = output.GetStderrLines();  // string[] - stderr lines only
_ = output.ToString();        // status, exit code and runtime
```

<!-- why: Task 195 removed the unused CommandOutput formatting helpers. -->

### Builder Configuration

```csharp
CancellationToken cancellationToken = CancellationToken.None;
await Shell.Builder("myapp")
  .WithArguments("arg1", "arg2")            // Add arguments
  .WithWorkingDirectory("/path/to/dir")     // Set working directory
  .WithEnvironmentVariable("KEY", "value")  // Set env var
  .WithStandardInput("input text")          // Pipe string to stdin
  .WithStandardInputFile("prompt.txt")      // Or stream a file to stdin (replaces the text form)
  .WithStandardOutputTee("out.log")         // Copy stdout bytes to a file as they arrive
  .WithNoValidation()                       // Explicit default: non-zero exit is not thrown
  .WithTimeout(TimeSpan.FromSeconds(30))    // Per-command limit. Null means no timeout
  .RunAsync(cancellationToken);             // All methods accept CancellationToken
```

### Streaming Output

```csharp
// Stream stdout lines as they arrive
await foreach (string line in Shell.Builder("tail").WithArguments("-f", "log.txt").StreamStdoutAsync())
{
  Console.WriteLine(line);
}

ShellBuilder builder = Shell.Builder("npm").WithArguments("test");

// Stream stderr lines
await foreach (string line in builder.StreamStderrAsync()) { }

// Stream combined (OutputLine has .Text, .IsError, .Timestamp)
await foreach (OutputLine line in builder.StreamCombinedAsync()) { }

// Stream to file
await Shell.Builder("curl").WithArguments("-s", "https://example.org").StreamToFileAsync("output.json");
```

### Pipelines

```csharp
// Chain commands with .Pipe()
CommandOutput output = await Shell.Builder("find").WithArguments(".", "-name", "*.cs")
  .Pipe("grep", "async")
  .Pipe("sort")
  .CaptureAsync();

// Pipe through fzf for selection
string selected = await Shell.Builder("git").WithArguments("branch", "--list")
  .Build()
  .SelectWithFzf(fzf => fzf.WithHeader("Select branch"))
  .SelectAsync();
```

## DotNet Commands

Typed builders for `dotnet` CLI subcommands with IntelliSense-friendly options.

```csharp
// Build
await DotNet.Build("MyProject.csproj")
  .WithConfiguration("Release")
  .WithNoRestore()
  .WithProperty("WarningLevel", "0")
  .RunAsync();

// Publish
await DotNet.Publish("MyProject.csproj")
  .WithConfiguration("Release")
  .WithSelfContained()
  .WithSingleFile()
  .WithTrimmed()
  .WithRuntime("linux-x64")
  .RunAsync();

// Other subcommands: DotNet.Clean(), DotNet.Restore(), DotNet.Run(),
// DotNet.Test(), DotNet.Pack(), DotNet.New(),
// DotNet.Format(), DotNet.MsBuild()
// why: task 154, those two builders are on the public surface
// Use DotNet.Builder().WithArguments("watch") for unwrapped commands.
// why: task 185 removed unused DotNet builders (2026-12-26)

// Query dotnet info
CommandOutput sdks = await DotNet.WithListSdks().CaptureAsync();
CommandOutput version = await DotNet.WithVersion().CaptureAsync();
```

## Gh commands

Use the GitHub CLI builders in `TimeWarp.Amuru.Tools`. Check `Success` before using captured output.

```csharp
CommandOutput runs = await Gh.Run().List().WithLimit(5).CaptureAsync();
if (runs.Success)
  Console.WriteLine(runs.Stdout);
```

## Shell analyzer

The core package checks `Shell.Builder` and `Shell.Run` calls. See the readme for matching details.

- `AMURU0001` (error) — Use the matching `DotNet` or `Gh` builder for covered commands. For a missing or non-constant dotnet verb or an unsupported subcommand such as `dotnet nuget verify`, use `DotNet.Builder()`.
- `AMURU0002` (warning) — For a dotnet verb without a typed builder, use `DotNet.Builder().WithArguments(...)`. For a local tool such as `dotnet fixie`, use `DotNet.Tool().Run("fixie")`.
- `AMURU0003` (info) — When the git arguments match a `Git` helper exactly, use that helper.

<!-- why: task 203, RR-docs-02, show how to resolve the packaged analyzer diagnostics. Round 1 M1 corrected the local tool guidance. -->

## Git Commands

High-level Git operations with typed results.

```csharp
// Find repo root. Synchronous only.
string? root = Git.FindRoot();
string repositoryPath = root ?? Directory.GetCurrentDirectory();

// Branch operations
GitBranchUpdateResult result = await Git.UpdateBranchAsync("main", repositoryPath);
// result.Success, result.BranchPath, result.ErrorMessage

GitDefaultBranchResult defaultBranch = await Git.GetDefaultBranchAsync(repositoryPath);
// defaultBranch.Success, defaultBranch.BranchName, defaultBranch.ErrorMessage

GitCommitCountResult ahead = await Git.GetCommitsAheadOfDefaultBranchAsync(repositoryPath);
// ahead.Success, ahead.Count, ahead.ErrorMessage

GitFetchResult fetched = await Git.FetchAsync(repositoryPath);
// fetched.Success, fetched.ErrorMessage

string? repoName = await Git.GetRepositoryNameAsync(repositoryPath);

// Worktree operations
GitWorktreePathResult lookup = await Git.GetWorktreePathAsync("main", repositoryPath);
GitWorktreeListResult listed = await Git.WorktreeListPorcelainAsync(repositoryPath);
// listed.Success, listed.Entries, listed.ErrorMessage

// For other git commands, use Shell.Builder
CommandOutput log = await Shell.Builder("git").WithArguments("log", "--oneline", "-10").CaptureAsync();
```

why: task 188 changed worktree results (2026-12-26)

## Fzf (Fuzzy Finder)

Interactive selection with fzf. Exit 1 means `NoMatch` and 130 means `Cancelled`.
Use `WithArgument("--multi")` for multiple items or `WithArguments` for separate tokens.
For flags that change the output format, parse the output of `Build().CaptureAsync()` directly.

why: task 186, fzf selection result and reduced builder (2026-12-26)

```csharp
// Select from items
FzfSelection selection = await Fzf.Builder()
  .FromInput("option1", "option2", "option3")
  .WithHeader("Pick one")
  .SelectAsync();

if (selection.FzfSelectionStatus == FzfSelectionStatus.Selected)
  Console.WriteLine(selection.Items[0]);
else if (selection.FzfSelectionStatus == FzfSelectionStatus.Failed)
  Console.Error.WriteLine(selection.Error);

// Select from command output
string selected = await Shell.Builder("find").WithArguments(".", "-name", "*.cs")
  .Build()
  .SelectWithFzf(builder => builder.WithPreview("cat {}"))
  .SelectAsync();

// Pipe any command through fzf
string file = await Shell.Builder("git").WithArguments("ls-files")
  .Build()
  .SelectWithFzf()
  .SelectAsync();
```

## ScriptContext

For runfiles, get the runfile location and manage working directory.

```csharp
using ScriptContext context = ScriptContext.FromEntryPoint(changeToScriptDirectory: true);
// context.ScriptDirectory - directory containing the script
// context.ScriptFilePath  - full path to the script file
// Dispose restores the original working directory
```

## Testing / Mocking

Mock command execution in tests without dependency injection.

```csharp
using TimeWarp.Amuru.Testing;

using IDisposable scope = CommandMock.Enable();

// Setup mock responses
CommandMock.Setup("git", "status")
  .Returns(stdout: "On branch main", exitCode: 0);

CommandMock.Setup("dotnet", "build")
  .ReturnsError(stderr: "Build failed", exitCode: 1);

CommandMock.Setup("slow-command")
  .Delays(TimeSpan.FromSeconds(2))
  .Returns("done");

CommandMock.Setup("hung-command").TimesOut(); // TimedOut, exit 124, same shape as a real timeout

// Execute code under test - it will use mocked responses
CommandOutput result = await Shell.Builder("git").WithArguments("status").CaptureAsync();

// Verify calls were made
CommandMock.VerifyCalled("git", "status");
int count = CommandMock.CallCount("git", "status");
```

## CLI Configuration

Override command paths (useful for testing or custom installations).

```csharp
CliConfiguration.SetCommandPath("git", "/usr/local/bin/git");
CliConfiguration.ClearCommandPath("git");
CliConfiguration.Reset();
```

## Error Handling

Default validation is `None`. A non-zero exit is reported on `CommandOutput.ExitCode` and `Success`. It is not thrown. `WithNoValidation()` states that default explicitly. `WithZeroExitCodeValidation()` opts into throwing. A command that never ran reports `CommandResult.NeverRanExitCode` (`-1`), not success.

<!-- why: task 207 review M4, missing executable result -->
For a missing executable, default validation returns `NotFound` true, exit -1 and the launch error in `Stderr`. Strict validation throws `Win32Exception`. `TtyPassthroughAsync` always returns the result. Use `CommandMock.Setup("tool").ProgramNotFound()` to simulate it.

<!-- why: task 191 review M2, shared builder timeouts -->
`WithTimeout(TimeSpan)` limits a command on `CommandOptions` and every builder through `CommandBuilderOptions<TBuilder>`. On expiry the graceful signal is sent (SIGINT / Ctrl+C), then the process tree is killed after `WithTimeoutGracePeriod` (default 5 seconds). A child that exits during that wait keeps its own exit code and `TimedOut` stays false. A descendant that keeps a pipe open does not hold the run past the armed deadline; that cut-off keeps the child's code. On Unix an unhandled SIGINT is exit 130 and is that exit, not a timeout. Default validation sets `CommandOutput.TimedOut` and exit `CommandResult.TimeoutExitCode` (124) only when the grace period elapses, and does not throw. Strict validation throws `TimeoutException` for that kill, and `CommandExecutionException` for any other non-zero code. Cancelling the caller's token still throws `OperationCanceledException` and does not set `TimedOut`. Windows non-console children do not receive SIGINT, so the grace period ends in the kill. See `documentation/developer/reference/command-execution.md`.

`TtyPassthroughAsync` is the exception: it never throws on a non-zero exit or a timeout, even when zero-exit validation is set. Inspect `ExitCode` / `Success` / `TimedOut`.

```csharp
CommandOutput output = await Shell.Builder("might-fail").CaptureAsync();

if (!output.Success)
{
  // output.ExitCode and output.Stderr describe the failure. Nothing was thrown.
}

CommandOutput strict = await Shell.Builder("must-succeed")
  .WithZeroExitCodeValidation()
  .CaptureAsync();
```

## Documentation

Command contract (`CommandOutput`, default validation `None`). This skill matches `AGENTS.md`. If they diverge, the library source wins:

- **Local**: Repository root (this is the source of truth for Amuru)
- **GitHub**: https://github.com/TimeWarpEngineering/timewarp-amuru
