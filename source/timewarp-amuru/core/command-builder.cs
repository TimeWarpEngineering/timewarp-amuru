#region Purpose
// Execute any fluent command builder through its CommandResult.
#endregion

#region Design
// Instance methods keep compiled callers of ShellBuilder and DotNetBuilder working.
// Each invocation builds once. Streams build when enumeration starts and forward the enumerator cancellation token.
// The two execution hooks let gh trace one run including the lifetime of a stream.
#endregion

namespace TimeWarp.Amuru;

public abstract class CommandBuilder<TBuilder> : CommandBuilderOptions<TBuilder>, ICommandBuilder<TBuilder>
  where TBuilder : CommandBuilder<TBuilder>
{
  public abstract CommandResult Build();

  public Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return ExecuteAsync(static (commandResult, commandCancellationToken) => commandResult.RunAsync(commandCancellationToken), cancellationToken);
  }

  public Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return ExecuteAsync(static (commandResult, commandCancellationToken) => commandResult.CaptureAsync(commandCancellationToken), cancellationToken);
  }

  public Task<CommandOutput> RunAndCaptureAsync(CancellationToken cancellationToken = default)
  {
    return ExecuteAsync(static (commandResult, commandCancellationToken) => commandResult.RunAndCaptureAsync(commandCancellationToken), cancellationToken);
  }

  public Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return ExecuteAsync(static (commandResult, commandCancellationToken) => commandResult.PassthroughAsync(commandCancellationToken), cancellationToken);
  }

  public Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return ExecuteAsync(static (commandResult, commandCancellationToken) => commandResult.TtyPassthroughAsync(commandCancellationToken), cancellationToken);
  }

  public Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return ExecuteAsync(static (commandResult, commandCancellationToken) => commandResult.SelectAsync(commandCancellationToken), cancellationToken);
  }

  public IAsyncEnumerable<string> StreamStdoutAsync(CancellationToken cancellationToken = default)
  {
    return ExecuteStreamAsync(static (commandResult, commandCancellationToken) => commandResult.StreamStdoutAsync(commandCancellationToken), cancellationToken);
  }

  public IAsyncEnumerable<string> StreamStderrAsync(CancellationToken cancellationToken = default)
  {
    return ExecuteStreamAsync(static (commandResult, commandCancellationToken) => commandResult.StreamStderrAsync(commandCancellationToken), cancellationToken);
  }

  public IAsyncEnumerable<OutputLine> StreamCombinedAsync(CancellationToken cancellationToken = default)
  {
    return ExecuteStreamAsync(static (commandResult, commandCancellationToken) => commandResult.StreamCombinedAsync(commandCancellationToken), cancellationToken);
  }

  public Task StreamToFileAsync(string filePath, CancellationToken cancellationToken = default)
  {
    return ExecuteAsync(async (commandResult, commandCancellationToken) =>
    {
      await commandResult.StreamToFileAsync(filePath, commandCancellationToken).ConfigureAwait(false);
      return commandResult.LastOutput;
    }, cancellationToken);
  }

  protected virtual async Task<TResult> ExecuteAsync<TResult>(
    Func<CommandResult, CancellationToken, Task<TResult>> execute,
    CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(execute);
    return await execute(Build(), cancellationToken).ConfigureAwait(false);
  }

  protected virtual async IAsyncEnumerable<T> ExecuteStreamAsync<T>(
    Func<CommandResult, CancellationToken, IAsyncEnumerable<T>> stream,
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(stream);
    await foreach (T item in stream(Build(), cancellationToken).ConfigureAwait(false))
    {
      yield return item;
    }
  }
}