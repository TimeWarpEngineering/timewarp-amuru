#region Purpose
// Constructs CommandResult instances from an executable, arguments, and command options.
// Centralizes command path resolution, script argument normalization, and optional stdin wiring.
#endregion

#region Design
// - This is the command construction surface; CommandResult is the execution surface.
// - Returns NullCommandResult for invalid input so higher layers never throw; the sentinel
//   reports failure (CommandResult.NeverRanExitCode) when executed, so it is not mistaken for success.
// - Applies CliConfiguration path overrides before building the CliWrap command.
// - Mock matching uses the caller's logical executable name, captured before GetCommandPath and before .cs host rewrite.
// - Inserts "--" for .cs targets so dotnet file-based apps receive arguments correctly.
// - Applies CommandOptions in one place to keep ShellBuilder and other builders thin.
// - Timeout is not a CliWrap setting. It is copied onto CommandResult with the options snapshot.
// - Optional standardInput is attached whenever the caller passes a string, including empty.
//   Null means "do not replace stdin". Empty means immediate EOF, so a command that was given
//   no items does not fall through to the terminal.
// - standardInputFile, when set, replaces the string form and is attached as PipeSource.FromFile.
//   The stdout tee file is not a CliWrap setting; it is carried on CommandResult and applied per execution mode.
// - File: This file is responsible for: - validating executable/options input before command construction -
//   normalizing arguments for .NET file-based app execution - creating the underlying CliWrap command -
//   attaching execution options and standard input. It is not responsible for: - running commands -
//   capturing output - interactive passthrough or TTY behavior - streaming output
// - Run: Preserve the caller's logical command identity for mock matching before path override and before
//   the ".cs on Windows" rewrite of executable/arguments.
// - ResolveCommand: Run and JsonRpcClientBuilder.StartAsync share path overrides and script handling.
// - ResolveCommand: Insert -- at the beginning of arguments to prevent dotnet from intercepting them
// - ResolveCommand: Direct execution of a .cs file relies on the Unix shebang and execute bit.
//   Windows has neither, so route through the dotnet host there (dotnet <script.cs> -- <args>).
#endregion

#region Responsibilities
#endregion

namespace TimeWarp.Amuru;

internal static class CommandExtensions
{
  private const string CSharpScriptExtension = ".cs";

  internal static (string Executable, string[] Arguments) ResolveCommand(string executable, string[] arguments)
  {
    executable = CliConfiguration.GetCommandPath(executable);
    if (executable.EndsWith(CSharpScriptExtension, StringComparison.OrdinalIgnoreCase))
    {
      arguments = ["--", .. arguments];
      if (OperatingSystem.IsWindows())
      {
        return ("dotnet", [executable, .. arguments]);
      }
    }

    return (executable, arguments);
  }

  internal static CommandResult Run
  (
    string executable,
    params string[]? arguments
  )
  {
    return Run(executable, arguments, new CommandOptions());
  }

  internal static CommandResult Run
  (
    string executable,
    string[]? arguments,
    CommandOptions commandOptions,
    string? standardInput = null,
    string? standardInputFile = null,
    string? standardOutputTeeFile = null
  )
  {
    if (string.IsNullOrWhiteSpace(executable))
    {
      return CommandResult.NullCommandResult;
    }

    if (commandOptions == null)
    {
      return CommandResult.NullCommandResult;
    }

    string mockExecutable = executable;
    string[] mockArguments = arguments ?? [];

    (executable, arguments) = ResolveCommand(executable, mockArguments);

    Command cliCommand = CliWrap.Cli.Wrap(executable)
      .WithArguments(arguments);

    cliCommand = commandOptions.ApplyTo(cliCommand);

    if (standardInputFile is not null)
    {
      standardInput = null;
      cliCommand = cliCommand.WithStandardInputPipe(PipeSource.FromFile(standardInputFile));
    }
    else if (standardInput is not null)
    {
      cliCommand = cliCommand.WithStandardInputPipe(PipeSource.FromString(standardInput));
    }

    return new CommandResult(
      cliCommand,
      mockExecutable,
      mockArguments,
      standardInput,
      commandOptions,
      standardInputFile,
      standardOutputTeeFile);
  }
}
