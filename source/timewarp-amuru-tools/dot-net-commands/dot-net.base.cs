#region Purpose
// Escape-hatch builder for a raw `dotnet` invocation and the SDK info flags.
#endregion

#region Design
// WithListSdks, WithListRuntimes, WithVersion, and WithInfo return a DotNetBuilder
// that already holds that flag. WithArguments appends further tokens; it does not replace them.
// WithStandardInput is passed to Shell.Run. It is not a command-line token.
// Null is rejected. An empty string is immediate EOF.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetBuilder Builder()
  {
    return new DotNetBuilder();
  }

  public static DotNetBuilder WithListSdks()
  {
    return new DotNetBuilder().WithArguments("--list-sdks");
  }

  public static DotNetBuilder WithListRuntimes()
  {
    return new DotNetBuilder().WithArguments("--list-runtimes");
  }

  public static DotNetBuilder WithVersion()
  {
    return new DotNetBuilder().WithArguments("--version");
  }

  public static DotNetBuilder WithInfo()
  {
    return new DotNetBuilder().WithArguments("--info");
  }
}

public class DotNetBuilder : ICommandBuilder<DotNetBuilder>
{
  private readonly List<string> Arguments = new();
  private CommandOptions CommandOptions = new();
  private string? StandardInput;

  public DotNetBuilder WithArguments(params string[] arguments)
  {
    if (arguments != null)
    {
      Arguments.AddRange(arguments);
    }

    return this;
  }

  public DotNetBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetBuilder WithTimeout(TimeSpan timeout)
  {
    CommandOptions = CommandOptions.WithTimeout(timeout);
    return this;
  }

  public DotNetBuilder WithTimeoutGracePeriod(TimeSpan gracePeriod)
  {
    CommandOptions = CommandOptions.WithTimeoutGracePeriod(gracePeriod);
    return this;
  }

  public DotNetBuilder WithStandardInput(string input)
  {
    ArgumentNullException.ThrowIfNull(input);
    StandardInput = input;
    return this;
  }

  public CommandResult Build()
  {
    return Shell.Run("dotnet", Arguments.ToArray(), CommandOptions, StandardInput);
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
}