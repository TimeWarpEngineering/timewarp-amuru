#region Purpose
// Fluent builder that turns fzf options and an input source into a runnable command.
#endregion

#region Design
// Every public member needs a caller in the org. Use Fzf.Builder().WithArgument for everything else.
// Option flags live in Arguments. SelectWithFzf forwards that list and the builder's
// CommandOptions (validation, working directory, environment) to the fzf stage.
// WithStandardInput replaces previous text. FromInput appends newline-terminated items to it.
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

public class FzfBuilder : CommandBuilder<FzfBuilder>
{
  private readonly List<string> Arguments = new();

  internal CommandOptions StageOptionsCommandOptions => CommandOptions;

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
    ArgumentNullException.ThrowIfNull(items);
    AppendInput(items);
    return this;
  }

  public FzfBuilder FromInput(IEnumerable<string> items)
  {
    ArgumentNullException.ThrowIfNull(items);
    AppendInput(items);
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

  public override CommandResult Build()
  {
    return Shell.Run("fzf", CopyArguments(), CommandOptions, StandardInput);
  }

  public new async Task<FzfSelection> SelectAsync(CancellationToken cancellationToken = default)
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

  private void AppendInput(IEnumerable<string> items)
  {
    StringBuilder stringBuilder = new();
    foreach (string item in items)
    {
      stringBuilder.Append(item);
      stringBuilder.Append('\n');
    }

    if (stringBuilder.Length > 0)
    {
      if (!string.IsNullOrEmpty(StandardInput) && StandardInput[^1] != '\n')
      {
        stringBuilder.Insert(0, '\n');
      }

      StandardInput += stringBuilder.ToString();
    }
  }
}
