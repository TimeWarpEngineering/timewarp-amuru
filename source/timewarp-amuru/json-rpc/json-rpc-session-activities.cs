#region Purpose
// Do-activities for the JSON-RPC session machine.
#endregion

#region Design
// Only a do-activity may await. These methods capture nothing; the seam and the channel arrive on the context.
// StartChildAsync's bool result is applied on the pump, and that result behavior posts Started.
// StopChildAsync's bool result posts ChildExited the same way. The host does not send either signal.
// RunReadyAsync drains the outbound channel and reads frames in one activity, because a state has one Do.
// It posts Response for a response frame, and ChildExited for a null read, with Send. Replies share the outbound queue so only one loop writes to stdin.
// Notifications and null-id errors are ignored. Server methods receive a fixed refusal. A malformed frame is thrown so OnFault runs.
// After ChildExited from the read loop the activity waits on the token the exit cancels, so its own completion
// does not overtake that signal. Activity ends are drained before host signals.
// - RunReadyAsync: Send posts and returns. SendAsync is the host's step. CA1849 treats the pair as
//   blocking.
#endregion

namespace TimeWarp.Amuru.JsonRpc;

internal static class JsonRpcSessionActivities
{
  private static readonly Task Never =
    new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously).Task;

  public static async Task<bool> StartChildAsync(JsonRpcSessionContext jsonRpcSessionContext, CancellationToken cancellationToken)
  {
    await jsonRpcSessionContext.JsonRpcProcessSeam.StartAsync(cancellationToken).ConfigureAwait(false);
    return true;
  }

  public static async Task<bool> StopChildAsync(JsonRpcSessionContext jsonRpcSessionContext, CancellationToken cancellationToken)
  {
    await jsonRpcSessionContext.JsonRpcProcessSeam.StopAsync(cancellationToken).ConfigureAwait(false);
    return true;
  }

  public static async Task RunReadyAsync(JsonRpcSessionContext jsonRpcSessionContext, CancellationToken cancellationToken)
  {
    using var loopsCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    await Task.WhenAll
    (
      RunLoopAsync(ReadFramesAsync),
      RunLoopAsync(WriteFramesAsync)
    ).ConfigureAwait(false);

    async Task RunLoopAsync(Func<JsonRpcSessionContext, CancellationToken, Task> loop)
    {
      try
      {
        await loop(jsonRpcSessionContext, loopsCancellationTokenSource.Token).ConfigureAwait(false);
      }
      finally
      {
        await loopsCancellationTokenSource.CancelAsync().ConfigureAwait(false);
      }
    }
  }

  private static async Task ReadFramesAsync(JsonRpcSessionContext jsonRpcSessionContext, CancellationToken cancellationToken)
  {
    while (!cancellationToken.IsCancellationRequested)
    {
      string? frame = await jsonRpcSessionContext.JsonRpcProcessSeam.ReadFrameAsync(cancellationToken)
        .WaitAsync(cancellationToken).ConfigureAwait(false);
      if (frame is null)
      {
        #pragma warning disable CA1849
        jsonRpcSessionContext.JsonRpcSessionMachine.Send(new ChildExited());
        #pragma warning restore CA1849
        await Never.WaitAsync(cancellationToken).ConfigureAwait(false);
        return;
      }

      switch (JsonRpcFrames.ReadInbound(frame))
      {
        case JsonRpcInbound.Malformed:
          string excerpt = frame.Length > 160 ? frame[..160] + "..." : frame;
          throw new JsonException($"a JSON-RPC frame is not a response: {excerpt}");
        case JsonRpcInbound.ServerRequest serverRequest:
          string reply = JsonRpcFrames.MethodNotFound(serverRequest.RawId);
          jsonRpcSessionContext.WriteNotification(new Notify(reply));
          break;
        case JsonRpcInbound.JsonRpcResponse jsonRpcResponse:
          #pragma warning disable CA1849
          jsonRpcSessionContext.JsonRpcSessionMachine.Send(new Response(jsonRpcResponse));
          #pragma warning restore CA1849
          break;
        case JsonRpcInbound.Notification or JsonRpcInbound.Ignored:
          break;
      }
    }
  }

  private static async Task WriteFramesAsync(JsonRpcSessionContext jsonRpcSessionContext, CancellationToken cancellationToken)
  {
    while (!cancellationToken.IsCancellationRequested)
    {
      string frame = await jsonRpcSessionContext.OutboundChannel.Reader.ReadAsync(cancellationToken).ConfigureAwait(false);
      await jsonRpcSessionContext.JsonRpcProcessSeam.WriteFrameAsync(frame, cancellationToken)
        .WaitAsync(cancellationToken).ConfigureAwait(false);
    }
  }
}
