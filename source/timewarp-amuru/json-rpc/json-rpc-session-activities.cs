#region Purpose
// Do-activities for the JSON-RPC session machine.
#endregion

#region Design
// Only a do-activity may await. These methods capture nothing; the seam and the channel arrive on the context.
// StartChildAsync's bool result is applied on the pump, and that result behavior posts Started.
// StopChildAsync's bool result posts ChildExited the same way. The host does not send either signal.
// RunReadyAsync drains the outbound channel and reads frames in one activity, because a state has one Do.
// It posts Response for a response frame, and ChildExited for a null read, with Send. It does not write the context.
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
    Task<string?> pendingRead = jsonRpcSessionContext.JsonRpcProcessSeam.ReadFrameAsync(cancellationToken);
    Task<bool>? outboundReady = null;
    while (!cancellationToken.IsCancellationRequested)
    {
      await DrainOutboundAsync(jsonRpcSessionContext, cancellationToken).ConfigureAwait(false);
      if (pendingRead.IsCompleted)
      {
        string? frame = await pendingRead.ConfigureAwait(false);
        if (frame is null)
        {
          #pragma warning disable CA1849
          jsonRpcSessionContext.JsonRpcSessionMachine.Send(new ChildExited());
          #pragma warning restore CA1849
          await Never.WaitAsync(cancellationToken).ConfigureAwait(false);
          return;
        }

        JsonRpcInbound jsonRpcInbound = JsonRpcFrames.ReadInbound(frame);
        if (jsonRpcInbound.JsonRpcInboundKind == JsonRpcInboundKind.Malformed)
        {
          string excerpt = frame.Length > 160 ? frame[..160] + "..." : frame;
          throw new JsonException($"a JSON-RPC frame is not a response: {excerpt}");
        }

        if (jsonRpcInbound.JsonRpcInboundKind == JsonRpcInboundKind.ServerRequest)
        {
          string reply = JsonRpcFrames.MethodNotFound(jsonRpcInbound.Id);
          await jsonRpcSessionContext.JsonRpcProcessSeam.WriteFrameAsync(reply, cancellationToken).ConfigureAwait(false);
        }

        if (jsonRpcInbound.JsonRpcInboundKind is JsonRpcInboundKind.Result or JsonRpcInboundKind.Error)
        {
          #pragma warning disable CA1849
          jsonRpcSessionContext.JsonRpcSessionMachine.Send(new Response(jsonRpcInbound));
          #pragma warning restore CA1849
        }

        pendingRead = jsonRpcSessionContext.JsonRpcProcessSeam.ReadFrameAsync(cancellationToken);
        continue;
      }

      outboundReady ??= jsonRpcSessionContext.OutboundChannel.Reader.WaitToReadAsync(cancellationToken).AsTask();
      Task<bool> ready = outboundReady;
      Task completed = await Task.WhenAny(pendingRead, ready).ConfigureAwait(false);
      if (ReferenceEquals(completed, ready))
      {
        bool canRead = await ready.ConfigureAwait(false);
        outboundReady = null;
        if (!canRead)
        {
          throw new InvalidOperationException("the outbound frame channel completed");
        }
      }
    }
  }

  private static async Task DrainOutboundAsync(JsonRpcSessionContext jsonRpcSessionContext, CancellationToken cancellationToken)
  {
    while (jsonRpcSessionContext.OutboundChannel.Reader.TryRead(out string? frame))
    {
      await jsonRpcSessionContext.JsonRpcProcessSeam.WriteFrameAsync(frame, cancellationToken).ConfigureAwait(false);
    }
  }
}
