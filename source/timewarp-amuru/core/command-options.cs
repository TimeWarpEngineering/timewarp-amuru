#region Purpose
// Configuration options for shell command execution
// Controls working directory, environment variables, result validation, and per-command timeout
#endregion

#region Design
// - Immutable-style fluent API: With* methods return new instances
// - Properties use init-only or setters for flexible configuration
// - ApplyTo method translates options into CliWrap Command configuration
// - Validation defaults to None: non-zero exit codes are reported via ExitCode/Success, never thrown.
//   ApplyTo always applies the resolved validation so CliWrap's own default (ZeroExitCode) can't leak in.
// - Environment variables are merged with parent process environment
// - ApplyTo does not add TRACEPARENT/TRACESTATE. CommandResult adds them from Activity.Current when the command
//   starts (command-result.trace-context.cs), so a builder made before a span opens still joins that span.
//   Keeping them out of the CliWrap command is how an explicit caller value or null removal is recognized.
// - With* methods copy EnvironmentVariables, Timeout, and TimeoutGracePeriod rather than aliasing them
// - Timeout is null when unset. There is no process-wide default. TimeoutGracePeriod defaults to 5 seconds
//   and is the wait between the graceful signal and the force kill. CliWrap applies neither; CommandResult does.
// - EnvironmentVariables: When Activity.Current is set at the moment the command starts, Amuru also sets
//   TRACEPARENT (and TRACESTATE when the activity has one) on the child so its spans join the caller's
//   trace. A key set here wins. Set TRACEPARENT to null to opt a child out. With no current activity the
//   inherited environment is left as is.
// - ApplyTo: Always apply validation so CliWrap's own default (ZeroExitCode) can't leak in; Amuru's
//   contract is None unless the caller opts in to strict validation.
#endregion

namespace TimeWarp.Amuru;

public class CommandOptions
{
  public static readonly TimeSpan DefaultTimeoutGracePeriod = TimeSpan.FromSeconds(5);

  public string? WorkingDirectory { get; set; }

  public Dictionary<string, string?>? EnvironmentVariables { get; init; }

  internal CommandResultValidation? CommandResultValidation { get; set; }

  public TimeSpan? Timeout { get; private set; }

  public TimeSpan TimeoutGracePeriod { get; private set; } = DefaultTimeoutGracePeriod;

  internal CommandTimeout? CommandTimeout =>
    Timeout is TimeSpan limit ? new CommandTimeout(limit, TimeoutGracePeriod) : null;

  public CommandOptions()
  {
  }

  public CommandOptions WithWorkingDirectory(string directory)
  {
    CommandOptions copyCommandOptions = Copy();
    copyCommandOptions.WorkingDirectory = directory;
    return copyCommandOptions;
  }

  public CommandOptions WithEnvironmentVariable(string key, string? value)
  {
    Dictionary<string, string?> variables = EnvironmentVariables != null
      ? new Dictionary<string, string?>(EnvironmentVariables)
      : [];
    variables[key] = value;
    return Copy(variables);
  }

  public CommandOptions WithEnvironmentVariables(Dictionary<string, string?> variables)
  {
    return Copy(new Dictionary<string, string?>(variables));
  }

  public CommandOptions WithNoValidation()
  {
    CommandOptions copyCommandOptions = Copy();
    copyCommandOptions.CommandResultValidation = CliWrap.CommandResultValidation.None;
    return copyCommandOptions;
  }

  public CommandOptions WithZeroExitCodeValidation()
  {
    CommandOptions copyCommandOptions = Copy();
    copyCommandOptions.CommandResultValidation = CliWrap.CommandResultValidation.ZeroExitCode;
    return copyCommandOptions;
  }

  public CommandOptions WithTimeout(TimeSpan timeout)
  {
    ThrowIfInvalidDuration(timeout, nameof(timeout), requirePositive: true);
    CommandOptions copyCommandOptions = Copy();
    copyCommandOptions.Timeout = timeout;
    return copyCommandOptions;
  }

  public CommandOptions WithTimeoutGracePeriod(TimeSpan gracePeriod)
  {
    ThrowIfInvalidDuration(gracePeriod, nameof(gracePeriod), requirePositive: false);
    CommandOptions copyCommandOptions = Copy();
    copyCommandOptions.TimeoutGracePeriod = gracePeriod;
    return copyCommandOptions;
  }

  internal Command ApplyTo(Command command)
  {
    Command configuredCommand = command;

    if (!string.IsNullOrWhiteSpace(WorkingDirectory))
    {
      configuredCommand = configuredCommand.WithWorkingDirectory(WorkingDirectory);
    }

    if (EnvironmentVariables?.Count > 0)
    {
      configuredCommand = configuredCommand.WithEnvironmentVariables(EnvironmentVariables);
    }

    configuredCommand = configuredCommand.WithValidation(CommandResultValidation ?? CliWrap.CommandResultValidation.None);

    return configuredCommand;
  }

  private CommandOptions Copy() => Copy(CopyEnvironmentVariables());

  private CommandOptions Copy(Dictionary<string, string?>? environmentVariables)
  {
    return new CommandOptions
    {
      WorkingDirectory = WorkingDirectory,
      EnvironmentVariables = environmentVariables,
      CommandResultValidation = CommandResultValidation,
      Timeout = Timeout,
      TimeoutGracePeriod = TimeoutGracePeriod
    };
  }

  private Dictionary<string, string?>? CopyEnvironmentVariables()
  {
    return EnvironmentVariables is null
      ? null
      : new Dictionary<string, string?>(EnvironmentVariables);
  }

  private static void ThrowIfInvalidDuration(TimeSpan duration, string paramName, bool requirePositive)
  {
    bool tooSmall = requirePositive ? duration <= TimeSpan.Zero : duration < TimeSpan.Zero;
    if (tooSmall || duration.TotalMilliseconds > int.MaxValue)
    {
      string message = requirePositive
        ? "Timeout must be positive and no greater than Int32.MaxValue milliseconds."
        : "Timeout grace period must be zero or positive and no greater than Int32.MaxValue milliseconds.";
      throw new ArgumentOutOfRangeException(paramName, duration, message);
    }
  }
}
