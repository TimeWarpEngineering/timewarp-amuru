#region Purpose
// Fluent configuration for one executable before it becomes a CommandResult.
#endregion

#region Design
// The builder stores the executable, argument list, CommandOptions, and optional stdin.
// Build delegates to CommandExtensions.Run, and the execution methods forward to that result.
// PassthroughAsync keeps configured stdin. TtyPassthroughAsync refuses it because the child inherits the terminal.
// WithTimeout stores the limit on CommandOptions. There is no static default timeout.
// AsJsonRpcClient owns stdin and stdout for a long-lived JSON-RPC child. Configured stdin is refused.
// The per-request limit is CommandOptions.Timeout. The channel does not use CliWrap.
// Standard input is either text or a file; the later call wins. File paths (stdin file and stdout tee)
// are made absolute against the current directory when configured, not against WithWorkingDirectory.
// AsJsonRpcClient also refuses a stdin file and a stdout tee: it owns both streams.
// - WithStandardInputFile: A relative path is resolved against the current directory when this method is
//   called, not against WithWorkingDirectory. The file is opened when the command runs; a missing file
//   throws FileNotFoundException then. Under Testing.CommandMock, a matched call records the file's text,
//   readable through Testing.CommandMock.GetConfiguredStandardInput.
// - WithStandardOutputTee: The file is created (or truncated) when the run starts. Each chunk the child
//   writes is flushed to it at once, with no line splitting, so an unterminated last line is in the file
//   while the child is still running. The file is shared for read, write, and delete, so another reader can
//   open or tail it during the run. A cancelled or timed-out run leaves the bytes written so far. Standard
//   error is not written to the file. A relative path is resolved against the current directory when this
//   method is called, not against WithWorkingDirectory. The directory must exist. For a Pipe(string,
//   string[]) composition the tee records the last stage's stdout. TtyPassthroughAsync refuses a tee,
//   because the child inherits the terminal. Under Testing.CommandMock, a matched call writes the setup's
//   stdout text to the file.
#endregion

namespace TimeWarp.Amuru;

public class ShellBuilder : ICommandBuilder<ShellBuilder>
{
  private readonly string Executable;
  private readonly List<string> Arguments = new();
  private CommandOptions CommandOptions = new();
  private string? StandardInput;
  private string? StandardInputFile;
  private string? StandardOutputTeeFile;

  public ShellBuilder(string executable)
  {
    Executable = executable ?? throw new ArgumentNullException(nameof(executable));
  }

  public ShellBuilder WithArguments(params string[] arguments)
  {
    if (arguments != null)
    {
      Arguments.AddRange(arguments);
    }

    return this;
  }

  public ShellBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public ShellBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public ShellBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public ShellBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public ShellBuilder WithTimeout(TimeSpan timeout)
  {
    CommandOptions = CommandOptions.WithTimeout(timeout);
    return this;
  }

  public ShellBuilder WithTimeoutGracePeriod(TimeSpan gracePeriod)
  {
    CommandOptions = CommandOptions.WithTimeoutGracePeriod(gracePeriod);
    return this;
  }

  public ShellBuilder WithStandardInput(string input)
  {
    StandardInput = input ?? throw new ArgumentNullException(nameof(input));
    StandardInputFile = null;
    return this;
  }

  public ShellBuilder WithStandardInputFile(string filePath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
    StandardInputFile = Path.GetFullPath(filePath);
    StandardInput = null;
    return this;
  }

  public ShellBuilder WithStandardOutputTee(string filePath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
    StandardOutputTeeFile = Path.GetFullPath(filePath);
    return this;
  }

  public CommandResult Build()
  {
    return CommandExtensions.Run(
      Executable,
      Arguments.ToArray(),
      CommandOptions,
      StandardInput,
      StandardInputFile,
      StandardOutputTeeFile);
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

  public CommandResult Pipe(string executable, params string[] arguments)
  {
    return Build().Pipe(executable, arguments);
  }

  public CommandResult Pipe(string executable, [TypeStemIdentifier("Shipped public API name")] CommandOptions options, params string[] arguments)
  {
    return Build().Pipe(executable, options, arguments);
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

  public async IAsyncEnumerable<string> StreamStdoutAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    CommandResult commandResult = Build();
    await foreach (string line in commandResult.StreamStdoutAsync(cancellationToken).ConfigureAwait(false))
    {
      yield return line;
    }
  }

  public async IAsyncEnumerable<string> StreamStderrAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    CommandResult commandResult = Build();
    await foreach (string line in commandResult.StreamStderrAsync(cancellationToken).ConfigureAwait(false))
    {
      yield return line;
    }
  }

  public async IAsyncEnumerable<OutputLine> StreamCombinedAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    CommandResult commandResult = Build();
    await foreach (OutputLine outputLine in commandResult.StreamCombinedAsync(cancellationToken).ConfigureAwait(false))
    {
      yield return outputLine;
    }
  }

  public async Task StreamToFileAsync(string filePath, CancellationToken cancellationToken = default)
  {
    await Build().StreamToFileAsync(filePath, cancellationToken).ConfigureAwait(false);
  }

  public JsonRpcClientBuilder AsJsonRpcClient()
  {
    if (StandardInput is not null || StandardInputFile is not null)
    {
      throw new InvalidOperationException(
        "AsJsonRpcClient owns standard input; WithStandardInput and WithStandardInputFile cannot be combined with it."
      );
    }

    if (StandardOutputTeeFile is not null)
    {
      throw new InvalidOperationException(
        "AsJsonRpcClient owns standard output; WithStandardOutputTee cannot be combined with it."
      );
    }

    return new JsonRpcClientBuilder(Executable, Arguments.ToArray(), CommandOptions);
  }
}