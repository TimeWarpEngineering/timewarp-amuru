#region Purpose
// Fluent builder that turns fzf options and an input source into a runnable command.
#endregion

#region Design
// Option flags live in Arguments. SelectWithFzf forwards that list and the builder's
// CommandOptions (validation, working directory, environment) to the fzf stage.
// FromInput writes each item as its own stdin line. Echo is not used, so a value such as
// "-n" stays data, and Windows does not need an echo executable.
// FromFiles walks the working directory in-process for a file-name glob and feeds relative
// paths on stdin. Unix find is not used: Windows find searches file contents, not names.
// FromCommand splits on unquoted whitespace. Single and double quotes group one argument,
// and backslashes stay literal so Windows paths are not treated as escapes.
// The file list and stdin text are captured when Build runs.
// WithNoValidation and WithZeroExitCodeValidation replace CommandOptions the same way ShellBuilder does.
// FromCommand pipes into fzf with CommandResult.Pipe, which has no options overload, so Options
// (validation, working directory, environment) apply to the source command only, not the fzf stage.
// - Build: FromStdin and the default path both leave stdin to the caller.
#endregion

namespace TimeWarp.Amuru;

public static class Fzf
{
  public static FzfBuilder Builder()
  {
    return new FzfBuilder();
  }
}

public partial class FzfBuilder
{
  private CommandOptions CommandOptions = new();
  private List<string> Arguments = new();
  private List<string> InputItems = new();
  private string? InputCommand;
  private string? InputGlob;
  private bool UseStdin;

  internal CommandOptions StageOptionsCommandOptions => CommandOptions;

  public FzfBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public FzfBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public FzfBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public FzfBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    string[] fzfArguments = CopyArguments();

    if (InputItems.Count > 0)
    {
      return Shell.Run("fzf", fzfArguments, CommandOptions, BuildStdin(InputItems));
    }

    if (!string.IsNullOrEmpty(InputGlob))
    {
      return Shell.Run("fzf", fzfArguments, CommandOptions, BuildFileListInput(InputGlob));
    }

    if (!string.IsNullOrEmpty(InputCommand)
      && TrySplitCommand(InputCommand, out string executable, out string[] commandArguments))
    {
      return Shell.Run(executable, commandArguments, CommandOptions).Pipe("fzf", CommandOptions, fzfArguments);
    }

    if (UseStdin)
    {
      return Shell.Run("fzf", fzfArguments, CommandOptions);
    }

    return Shell.Run("fzf", fzfArguments, CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> RunAndCaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAndCaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }

  internal string[] CopyArguments() => [.. Arguments];

  private static string BuildStdin(List<string> items)
  {
    StringBuilder stringBuilder = new();
    foreach (string item in items)
    {
      stringBuilder.Append(item);
      stringBuilder.Append('\n');
    }

    return stringBuilder.ToString();
  }

  private string BuildFileListInput(string pattern)
  {
    if (pattern.Contains('/', StringComparison.Ordinal) || pattern.Contains('\\', StringComparison.Ordinal))
    {
      throw new ArgumentException
      (
        "FromFiles expects a file-name glob such as \"*.cs\", not a directory path.",
        nameof(pattern)
      );
    }

    string searchRoot = string.IsNullOrEmpty(CommandOptions.WorkingDirectory)
      ? Directory.GetCurrentDirectory()
      : CommandOptions.WorkingDirectory;

    EnumerationOptions enumerationOptions = new()
    {
      RecurseSubdirectories = true,
      IgnoreInaccessible = true,
      AttributesToSkip = FileAttributes.None,
      MatchType = MatchType.Simple,
      ReturnSpecialDirectories = false
    };

    StringBuilder stringBuilder = new();
    foreach (string filePath in Directory.EnumerateFiles(searchRoot, pattern, enumerationOptions))
    {
      string relative = Path.GetRelativePath(searchRoot, filePath);
      stringBuilder.Append("./");
      stringBuilder.Append(relative.Replace('\\', '/'));
      stringBuilder.Append('\n');
    }

    return stringBuilder.ToString();
  }

  private static bool TrySplitCommand(string command, out string executable, out string[] arguments)
  {
    List<string> tokens = [];
    StringBuilder currentStringBuilder = new();
    bool inSingle = false;
    bool inDouble = false;
    bool tokenStarted = false;

    foreach (char c in command)
    {
      if (inSingle)
      {
        if (c == '\'')
        {
          inSingle = false;
        }
        else
        {
          currentStringBuilder.Append(c);
        }

        continue;
      }

      if (inDouble)
      {
        if (c == '"')
        {
          inDouble = false;
        }
        else
        {
          currentStringBuilder.Append(c);
        }

        continue;
      }

      if (c == '\'')
      {
        inSingle = true;
        tokenStarted = true;
        continue;
      }

      if (c == '"')
      {
        inDouble = true;
        tokenStarted = true;
        continue;
      }

      if (char.IsWhiteSpace(c))
      {
        if (tokenStarted)
        {
          tokens.Add(currentStringBuilder.ToString());
          currentStringBuilder.Clear();
          tokenStarted = false;
        }

        continue;
      }

      currentStringBuilder.Append(c);
      tokenStarted = true;
    }

    if (tokenStarted)
    {
      tokens.Add(currentStringBuilder.ToString());
    }

    if (tokens.Count == 0 || string.IsNullOrWhiteSpace(tokens[0]))
    {
      executable = string.Empty;
      arguments = [];
      return false;
    }

    executable = tokens[0];
    arguments = tokens.Count == 1 ? [] : [.. tokens.Skip(1)];
    return true;
  }
}
