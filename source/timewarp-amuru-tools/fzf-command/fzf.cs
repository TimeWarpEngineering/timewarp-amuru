#region Purpose
// Fluent builder that turns fzf options and an input source into a runnable command.
#endregion

#region Design
// Every public member needs a caller in the org. Use Fzf.Builder().WithArgument for everything else.
// Option flags live in Arguments. SelectWithFzf forwards that list and the builder's
// CommandOptions (validation, working directory, environment) to the fzf stage.
// FromInput writes each item as its own stdin line. Echo is not used, so a value such as
// "-n" stays data, and Windows does not need an echo executable.
// SelectAsync reads LastOutput because the core string alone loses exit status and diagnostics.
// It expects one item per stdout line. For custom output formats use Build().CaptureAsync().
#endregion

namespace TimeWarp.Amuru;

public static class Fzf
{
  public static FzfBuilder Builder()
  {
    return new FzfBuilder();
  }
}

public class FzfBuilder
{
  private CommandOptions CommandOptions = new();
  private readonly List<string> Arguments = new();
  private readonly List<string> InputItems = new();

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

  public FzfBuilder WithArgument(string argument)
  {
    Arguments.Add(argument);
    return this;
  }

  public FzfBuilder WithArguments(params string[] arguments)
  {
    Arguments.AddRange(arguments);
    return this;
  }

  public FzfBuilder FromInput(params string[] items)
  {
    InputItems.AddRange(items);
    return this;
  }

  public FzfBuilder FromInput(IEnumerable<string> items)
  {
    InputItems.AddRange(items);
    return this;
  }

  public FzfBuilder WithDelimiter(string delimiter) => WithArgument($"--delimiter={delimiter}");

  public FzfBuilder WithNth(string nth) => WithArgument($"--nth={nth}");

  public FzfBuilder WithWithNth(string withNth) => WithArgument($"--with-nth={withNth}");

  public FzfBuilder WithPrompt(string prompt) => WithArgument($"--prompt={prompt}");

  public FzfBuilder WithHeight(int height) => WithArgument($"--height={height}");

  public FzfBuilder WithLayout(string layout) => WithArgument($"--layout={layout}");

  public FzfBuilder WithBorder() => WithArgument("--border");

  public FzfBuilder WithHeader(string header) => WithArgument($"--header={header}");

  public FzfBuilder WithPreview(string command) => WithArgument($"--preview={command}");

  public CommandResult Build()
  {
    string? stdin = InputItems.Count == 0 ? null : BuildStdin(InputItems);
    return Shell.Run("fzf", CopyArguments(), CommandOptions, stdin);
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

  public async Task<FzfSelection> SelectAsync(CancellationToken cancellationToken = default)
  {
    CommandResult commandResult = Build();
    await commandResult.SelectAsync(cancellationToken).ConfigureAwait(false);
    CommandOutput commandOutput = commandResult.LastOutput!;
    return commandOutput.ExitCode switch
    {
      0 => new(FzfSelectionStatus.Selected, [.. commandOutput.OutputLines.Where(outputLine => !outputLine.IsError).Select(outputLine => outputLine.Text)]),
      1 => new(FzfSelectionStatus.NoMatch, []),
      130 => new(FzfSelectionStatus.Cancelled, []),
      _ => new(FzfSelectionStatus.Failed, [], string.IsNullOrWhiteSpace(commandOutput.Stderr)
        ? $"fzf exited with code {commandOutput.ExitCode}."
        : commandOutput.Stderr)
    };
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
}
