#region Purpose
// Configure a command or a group of verbs before choosing the command to run.
#endregion

#region Design
// Fluent methods return the concrete builder. Child verbs take a snapshot of the parent's options and input.
// ShellBuilder also accepts a file. Setting text clears that file so the last input wins.
#endregion

namespace TimeWarp.Amuru;

public abstract class CommandBuilderOptions<TBuilder> where TBuilder : CommandBuilderOptions<TBuilder>
{
  protected CommandOptions CommandOptions { get; set; } = new();

  protected string? StandardInput { get; set; }

  private protected string? StandardInputFile { get; set; }

  public TBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return (TBuilder)this;
  }

  public TBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return (TBuilder)this;
  }

  public TBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return (TBuilder)this;
  }

  public TBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return (TBuilder)this;
  }

  public TBuilder WithTimeout(TimeSpan timeout)
  {
    CommandOptions = CommandOptions.WithTimeout(timeout);
    return (TBuilder)this;
  }

  public TBuilder WithTimeoutGracePeriod(TimeSpan gracePeriod)
  {
    CommandOptions = CommandOptions.WithTimeoutGracePeriod(gracePeriod);
    return (TBuilder)this;
  }

  public TBuilder WithStandardInput(string input)
  {
    ArgumentNullException.ThrowIfNull(input);
    StandardInput = input;
    StandardInputFile = null;
    return (TBuilder)this;
  }

  protected TChild CopyStandardInput<TChild>(TChild child) where TChild : CommandBuilderOptions<TChild>
  {
    ArgumentNullException.ThrowIfNull(child);
    child.StandardInput = StandardInput;
    return child;
  }
}