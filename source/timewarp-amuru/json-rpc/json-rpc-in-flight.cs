#region Purpose
// One JSON-RPC request waiting on the session, or the way that wait ended.
#endregion

#region Design
// The map lives on the context. Effects on the pump are its only writers, including Release.
// The parsed response is stored, then Status is published, then Completion is set. A waiter that observes
// the task can read the parsed response. The task is the public client's result path.
// TimedOut completes the id and is not a session fault. The entry stays until the host sends Release.
#endregion

namespace TimeWarp.Amuru.JsonRpc;

internal enum JsonRpcInFlightStatus
{
  Pending,
  Completed,
  TimedOut,
  Failed,
}

internal sealed class JsonRpcInFlight
{
  private readonly TaskCompletionSource<JsonRpcInFlightStatus> GateTaskCompletionSource =
    new(TaskCreationOptions.RunContinuationsAsynchronously);

  private int StatusValue;

  public JsonRpcInbound.JsonRpcResponse? JsonRpcResponse { get; private set; }

  public Task<JsonRpcInFlightStatus> Completion => GateTaskCompletionSource.Task;

  public JsonRpcInFlightStatus JsonRpcInFlightStatus => (JsonRpcInFlightStatus)Volatile.Read(ref StatusValue);

  public void Complete(JsonRpcInbound.JsonRpcResponse jsonRpcResponse)
  {
    JsonRpcResponse = jsonRpcResponse;
    Publish(JsonRpcInFlightStatus.Completed);
  }

  public void TimeOut()
  {
    Publish(JsonRpcInFlightStatus.TimedOut);
  }

  public void Fail()
  {
    Publish(JsonRpcInFlightStatus.Failed);
  }

  private void Publish(JsonRpcInFlightStatus jsonRpcInFlightStatus)
  {
    Volatile.Write(ref StatusValue, (int)jsonRpcInFlightStatus);
    GateTaskCompletionSource.TrySetResult(jsonRpcInFlightStatus);
  }
}
