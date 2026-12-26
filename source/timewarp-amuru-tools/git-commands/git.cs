#region Purpose
// Shared helpers for Git command execution and error text.
#endregion

#region Design
// Every public member needs a caller in the org. Use Shell.Builder("git") for everything else.
// GitBuilder is the only place a repository path becomes a working directory.
// A null or blank path leaves the process working directory unchanged, so callers
// that omit a path keep operating on process CWD.
// ErrorText keeps git's own message on result records: stderr when present, otherwise stdout.
#endregion

namespace TimeWarp.Amuru;

public static partial class Git
{
  private static ShellBuilder GitBuilder(string? repositoryPath, params string[] arguments)
  {
    ShellBuilder shellBuilder = Shell.Builder("git")
      .WithArguments(arguments)
      .WithNoValidation();

    if (!string.IsNullOrWhiteSpace(repositoryPath))
    {
      shellBuilder = shellBuilder.WithWorkingDirectory(repositoryPath);
    }

    return shellBuilder;
  }

  private static string ErrorText(CommandOutput commandOutput)
  {
    string errorMessage = string.IsNullOrWhiteSpace(commandOutput.Stderr)
      ? commandOutput.Stdout
      : commandOutput.Stderr;

    return errorMessage.Trim();
  }

  private static string ErrorTextOr(CommandOutput commandOutput, string fallback)
  {
    string errorText = ErrorText(commandOutput);
    return string.IsNullOrWhiteSpace(errorText) ? fallback : errorText;
  }
}
