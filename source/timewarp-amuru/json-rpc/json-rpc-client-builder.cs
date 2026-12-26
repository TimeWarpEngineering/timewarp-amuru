#region Purpose
// Configures serializers and standard-error observation, then starts a JsonRpcClient.
#endregion

#region Design
// The builder accepts JsonSerializerOptions or a source-generated JsonSerializerContext.
// When both are set, the context performs serialization. There is no formatter interface.
// CommandOptions.Timeout is the per-request limit. TimeoutGracePeriod is the child's shutdown grace.
// Configured standard input is rejected by ShellBuilder.AsJsonRpcClient before this builder exists.
#endregion

namespace TimeWarp.Amuru;

public sealed class JsonRpcClientBuilder
{
  private readonly string Executable;
  private readonly string[] Arguments;
  private readonly CommandOptions CommandOptions;
  private JsonSerializerOptions? JsonSerializerOptions;
  private JsonSerializerContext? JsonSerializerContext;
  private Action<string>? StandardErrorObserver;
  private int Started;

  internal JsonRpcClientBuilder(string executable, string[] arguments, CommandOptions commandOptions)
  {
    ArgumentException.ThrowIfNullOrEmpty(executable);
    ArgumentNullException.ThrowIfNull(arguments);
    ArgumentNullException.ThrowIfNull(commandOptions);
    Executable = executable;
    Arguments = arguments;
    CommandOptions = commandOptions;
  }

  public JsonRpcClientBuilder WithJsonSerializerOptions([TypeStemIdentifier("Shipped public API name")] JsonSerializerOptions options)
  {
    ArgumentNullException.ThrowIfNull(options);
    JsonSerializerOptions = options;
    return this;
  }

  public JsonRpcClientBuilder WithJsonSerializerContext([TypeStemIdentifier("Shipped public API name")] JsonSerializerContext context)
  {
    ArgumentNullException.ThrowIfNull(context);
    JsonSerializerContext = context;
    return this;
  }

  public JsonRpcClientBuilder WithStandardErrorObserver(Action<string> observer)
  {
    ArgumentNullException.ThrowIfNull(observer);
    StandardErrorObserver = observer;
    return this;
  }

  public async Task<JsonRpcClient> StartAsync(CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();
    if (Testing.CommandMock.MockState?.MockBehavior == Testing.MockBehavior.Strict)
    {
      throw new InvalidOperationException("CommandMock strict mode: AsJsonRpcClient requires a real process.");
    }

    if (Interlocked.Exchange(ref Started, 1) != 0)
    {
      throw new InvalidOperationException("the JSON-RPC client is already started");
    }

    if (JsonSerializerContext is null && JsonSerializerOptions is null)
    {
      throw new InvalidOperationException(
        "Call WithJsonSerializerContext or WithJsonSerializerOptions before StartAsync."
      );
    }

    Dictionary<string, string?>? environment = CommandOptions.EnvironmentVariables is null
      ? null
      : new Dictionary<string, string?>(CommandOptions.EnvironmentVariables);
    (string executable, string[] arguments) = CommandExtensions.ResolveCommand(Executable, Arguments);
    JsonRpcChildProcess jsonRpcChildProcess = new
    (
      executable,
      arguments,
      CommandOptions.WorkingDirectory,
      environment,
      CommandOptions.TimeoutGracePeriod,
      StandardErrorObserver
    );
    return await JsonRpcClient.StartAsync
    (
      jsonRpcChildProcess,
      CommandOptions.Timeout,
      JsonSerializerOptions,
      JsonSerializerContext,
      cancellationToken
    ).ConfigureAwait(false);
  }
}
