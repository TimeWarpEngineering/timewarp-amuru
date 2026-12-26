#region Purpose
// Public JSON-RPC 2.0 request/response client over the session machine and a child process.
#endregion

#region Design
// SendAsync allocates a string id, sends the machine's Send signal, and waits on that entry's
// Completion. The machine's MachineStep is the refusal. A completion source is not added to the signal.
// After the payload is read, the client sends Release. Request timeout and caller cancellation both
// send RequestTimeout so the id does not stay pending.
// Both serializer paths resolve JsonTypeInfo and call the JsonTypeInfo overloads.
// A source-generated context is the NativeAOT path. Options supply a resolver, which may be
// that same context. There is no trim suppression on this path.
// NotifyAsync writes a frame with no id and does not create an in-flight entry.
// The host waits on Context.Ready and Context.Settled. Those complete in the transition effect,
// which runs before the state assignment, so the waiter yields until the state is published.
// Dispose bounds its wait by the child's shutdown grace plus a margin.
// The client does not dispatch server methods or inbound notifications.
#endregion

namespace TimeWarp.Amuru;

public sealed class JsonRpcClient : IAsyncDisposable
{
  private static readonly TimeSpan SettleMargin = TimeSpan.FromSeconds(2);
  private readonly JsonRpcChildProcess JsonRpcChildProcess;
  private readonly JsonRpcSessionMachine JsonRpcSessionMachine;
  private readonly JsonRpcSessionContext JsonRpcSessionContext;
  private readonly TimeSpan? RequestTimeout;
  private readonly JsonSerializerOptions? JsonSerializerOptions;
  private readonly JsonSerializerContext? JsonSerializerContext;
  private long NextId;
  private int Disposed;

  private JsonRpcClient
  (
    JsonRpcChildProcess jsonRpcChildProcess,
    JsonRpcSessionMachine jsonRpcSessionMachine,
    JsonRpcSessionContext jsonRpcSessionContext,
    TimeSpan? requestTimeout,
    JsonSerializerOptions? jsonSerializerOptions,
    JsonSerializerContext? jsonSerializerContext
  )
  {
    JsonRpcChildProcess = jsonRpcChildProcess;
    JsonRpcSessionMachine = jsonRpcSessionMachine;
    JsonRpcSessionContext = jsonRpcSessionContext;
    RequestTimeout = requestTimeout;
    JsonSerializerOptions = jsonSerializerOptions;
    JsonSerializerContext = jsonSerializerContext;
  }

  [TypeStemIdentifier("Shipped public API name")]
  public ProcessExitStatus? ExitStatus => JsonRpcChildProcess.ProcessExitStatus;

  public Task<TResult?> SendAsync<TResult>(string method)
  {
    return SendAsync<TResult>(method, CancellationToken.None);
  }

  public Task<TResult?> SendAsync<TResult>(string method, CancellationToken cancellationToken)
  {
    return SendAsync<object?, TResult>(method, null, cancellationToken);
  }

  public async Task<TResult?> SendAsync<TParams, TResult>
  (
    string method,
    TParams? parameters,
    CancellationToken cancellationToken = default
  )
  {
    ArgumentException.ThrowIfNullOrEmpty(method);
    ObjectDisposedException.ThrowIf(Volatile.Read(ref Disposed) != 0, this);
    cancellationToken.ThrowIfCancellationRequested();
    string id = Interlocked.Increment(ref NextId).ToString(CultureInfo.InvariantCulture);
    string frame = WriteFrame(method, parameters, id);
    MachineStep sentMachineStep = await JsonRpcSessionMachine.SendAsync(new Send(id, frame))
      .ConfigureAwait(false);
    ThrowIfRefused(sentMachineStep, JsonRpcSessionContext);
    if (!JsonRpcSessionContext.InFlight.TryGetValue(id, out JsonRpcInFlight? entryJsonRpcInFlight))
    {
      throw new JsonRpcException("the request was not accepted");
    }

    JsonRpcInFlightStatus jsonRpcInFlightStatus = await WaitForEntryAsync(entryJsonRpcInFlight, id, method, cancellationToken).ConfigureAwait(false);
    try
    {
      return ReadOutcome<TResult>(jsonRpcInFlightStatus, entryJsonRpcInFlight, method);
    }
    finally
    {
      await ReleaseFinishedAsync(id).ConfigureAwait(false);
    }
  }

  public Task NotifyAsync(string method)
  {
    return NotifyAsync<object?>(method, null, CancellationToken.None);
  }

  public Task NotifyAsync(string method, CancellationToken cancellationToken)
  {
    return NotifyAsync<object?>(method, null, cancellationToken);
  }

  public async Task NotifyAsync<TParams>
  (
    string method,
    TParams? parameters,
    CancellationToken cancellationToken = default
  )
  {
    ArgumentException.ThrowIfNullOrEmpty(method);
    ObjectDisposedException.ThrowIf(Volatile.Read(ref Disposed) != 0, this);
    cancellationToken.ThrowIfCancellationRequested();
    string frame = WriteFrame(method, parameters);
    MachineStep sentMachineStep = await JsonRpcSessionMachine.SendAsync(new Notify(frame)).ConfigureAwait(false);
    ThrowIfRefused(sentMachineStep, JsonRpcSessionContext);
  }

  public async ValueTask DisposeAsync()
  {
    if (Interlocked.Exchange(ref Disposed, 1) != 0)
    {
      return;
    }

    MachineStep machineStep = await JsonRpcSessionMachine.SendAsync(new Dispose()).ConfigureAwait(false);
    if (machineStep.MachineStepOutcome == MachineStepOutcome.Refused)
    {
      await JsonRpcChildProcess.StopAsync(CancellationToken.None).ConfigureAwait(false);
      return;
    }

    try
    {
      await JsonRpcSessionContext.Settled.WaitAsync(JsonRpcChildProcess.Grace + SettleMargin).ConfigureAwait(false);
    }
    catch (TimeoutException)
    {
      await JsonRpcChildProcess.StopAsync(CancellationToken.None).ConfigureAwait(false);
    }
  }

  internal static async Task<JsonRpcClient> StartAsync
  (
    JsonRpcChildProcess jsonRpcChildProcess,
    TimeSpan? requestTimeout,
    JsonSerializerOptions? jsonSerializerOptions,
    JsonSerializerContext? jsonSerializerContext,
    CancellationToken cancellationToken
  )
  {
    JsonRpcSessionMachine jsonRpcSessionMachine = new();
    JsonRpcSessionContext jsonRpcSessionContext = new(jsonRpcChildProcess, jsonRpcSessionMachine);
    jsonRpcSessionMachine.Start(jsonRpcSessionContext);
    JsonRpcClient jsonRpcClient = new(jsonRpcChildProcess, jsonRpcSessionMachine, jsonRpcSessionContext, requestTimeout, jsonSerializerOptions, jsonSerializerContext);
    try
    {
      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Start()).ConfigureAwait(false);
      ThrowIfRefused(machineStep, jsonRpcSessionContext);
      await WaitForReadyOrSettledAsync(jsonRpcSessionContext, cancellationToken).ConfigureAwait(false);
      await WaitUntilStatePublishedAsync(jsonRpcSessionMachine).ConfigureAwait(false);
      if (jsonRpcSessionMachine.State != JsonRpcSessionState.Ready)
      {
        throw jsonRpcSessionContext.Failure("the child did not become ready");
      }

      return jsonRpcClient;
    }
    catch
    {
      if (jsonRpcSessionMachine.State == JsonRpcSessionState.Starting)
      {
        try
        {
          await Task.WhenAny(jsonRpcSessionContext.Ready, jsonRpcSessionContext.Settled)
            .WaitAsync(jsonRpcChildProcess.Grace + SettleMargin, CancellationToken.None)
            .ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
        }

        await WaitUntilStatePublishedAsync(jsonRpcSessionMachine).ConfigureAwait(false);
      }

      await jsonRpcClient.DisposeAsync().ConfigureAwait(false);
      throw;
    }
  }

  private async Task<JsonRpcInFlightStatus> WaitForEntryAsync
  (
    JsonRpcInFlight entryJsonRpcInFlight,
    string id,
    string method,
    CancellationToken cancellationToken
  )
  {
    using CancellationTokenSource timeoutCancellationTokenSource = new();
    if (RequestTimeout is TimeSpan limit)
    {
      timeoutCancellationTokenSource.CancelAfter(limit);
    }

    using var linkedCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource
    (
      cancellationToken,
      timeoutCancellationTokenSource.Token
    );
    try
    {
      return await entryJsonRpcInFlight.Completion.WaitAsync(linkedCancellationTokenSource.Token).ConfigureAwait(false);
    }
    catch (OperationCanceledException operationCanceledException)
    {
      if (!entryJsonRpcInFlight.Completion.IsCompleted)
      {
        await JsonRpcSessionMachine.SendAsync(new RequestTimeout(id)).ConfigureAwait(false);
      }

      if (entryJsonRpcInFlight.Completion.IsCompletedSuccessfully)
      {
        JsonRpcInFlightStatus jsonRpcInFlightStatus = await entryJsonRpcInFlight.Completion.ConfigureAwait(false);
        if (jsonRpcInFlightStatus is JsonRpcInFlightStatus.Completed or JsonRpcInFlightStatus.Failed)
        {
          return jsonRpcInFlightStatus;
        }
      }

      await ReleaseFinishedAsync(id).ConfigureAwait(false);
      if (cancellationToken.IsCancellationRequested)
      {
        throw;
      }

      throw new TimeoutException($"the JSON-RPC request '{method}' timed out.", operationCanceledException);
    }
  }

  private TResult? ReadOutcome<TResult>(JsonRpcInFlightStatus jsonRpcInFlightStatus, JsonRpcInFlight entryJsonRpcInFlight, string method)
  {
    switch (jsonRpcInFlightStatus)
    {
      case JsonRpcInFlightStatus.Completed:
        return ReadCompleted<TResult>(entryJsonRpcInFlight.JsonRpcResponse);
      case JsonRpcInFlightStatus.TimedOut:
        throw new TimeoutException($"the JSON-RPC request '{method}' timed out.");
      case JsonRpcInFlightStatus.Failed:
        throw JsonRpcSessionContext.Failure("the JSON-RPC request failed");
      default:
        throw new InvalidOperationException("the JSON-RPC request is still pending");
    }
  }

  private TResult? ReadCompleted<TResult>(JsonRpcInbound.JsonRpcResponse? jsonRpcResponse)
  {
    try
    {
      return jsonRpcResponse switch
      {
        JsonRpcInbound.JsonRpcResponse.Result result => DeserializeResult<TResult>(result.ResultJson),
        JsonRpcInbound.JsonRpcResponse.Error error => throw new JsonRpcException(error.JsonRpcError),
        _ => throw new JsonRpcException("the JSON-RPC response is missing")
      };
    }
    catch (Exception exception) when (exception is JsonException or InvalidOperationException or NotSupportedException)
    {
      throw new JsonRpcException("the JSON-RPC result could not be read", exception);
    }
  }

  private async Task ReleaseFinishedAsync(string id)
  {
    if (!JsonRpcSessionContext.ContainsFinished(id))
    {
      return;
    }

    await JsonRpcSessionMachine.SendAsync(new Release(id)).ConfigureAwait(false);
  }

  private string WriteFrame<T>(string method, T? value, string? id = null)
  {
    try
    {
      return JsonRpcFrames.Write(method, value, value is null ? null : TypeInfo(typeof(T)), id);
    }
    catch (Exception exception) when (exception is JsonException or InvalidOperationException or NotSupportedException)
    {
      throw new JsonRpcException("the JSON-RPC parameters could not be written", exception);
    }
  }

  private TResult? DeserializeResult<TResult>(string json)
  {
    return (TResult?)JsonSerializer.Deserialize(json, TypeInfo(typeof(TResult)));
  }

  private JsonTypeInfo TypeInfo(Type type)
  {
    if (JsonSerializerContext is not null)
    {
      JsonTypeInfo? resolvedJsonTypeInfo = JsonSerializerContext.GetTypeInfo(type);
      if (resolvedJsonTypeInfo is null)
      {
        throw new NotSupportedException($"the serializer context has no metadata for {type.FullName}");
      }

      return resolvedJsonTypeInfo;
    }

    if (JsonSerializerOptions is null)
    {
      throw new InvalidOperationException("no JSON serializer was configured");
    }

    return JsonSerializerOptions.GetTypeInfo(type);
  }

  private static void ThrowIfRefused(MachineStep machineStep, JsonRpcSessionContext jsonRpcSessionContext)
  {
    if (machineStep.MachineStepOutcome == MachineStepOutcome.Refused)
    {
      if (jsonRpcSessionContext.FaultException is not null)
      {
        throw jsonRpcSessionContext.Failure("the JSON-RPC session faulted");
      }

      throw new JsonRpcException(machineStep.Reason ?? "the JSON-RPC session refused the signal");
    }
  }

  private static async Task WaitForReadyOrSettledAsync
  (
    JsonRpcSessionContext jsonRpcSessionContext,
    CancellationToken cancellationToken
  )
  {
    Task completed = await Task.WhenAny(jsonRpcSessionContext.Ready, jsonRpcSessionContext.Settled)
      .WaitAsync(cancellationToken)
      .ConfigureAwait(false);
    await completed.ConfigureAwait(false);
  }

  private static async Task WaitUntilStatePublishedAsync(JsonRpcSessionMachine jsonRpcSessionMachine)
  {
    DateTime deadline = DateTime.UtcNow.AddSeconds(2);
    while (jsonRpcSessionMachine.State is JsonRpcSessionState.Starting or JsonRpcSessionState.Stopping)
    {
      if (DateTime.UtcNow > deadline)
      {
        return;
      }

      await Task.Yield();
    }
  }
}
