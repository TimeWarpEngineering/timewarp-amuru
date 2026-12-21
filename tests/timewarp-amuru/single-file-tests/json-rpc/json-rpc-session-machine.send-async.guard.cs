#!/usr/bin/env -S dotnet --
#:include json-rpc-session-machine.fake-seam.cs

#region Purpose
// Proves the review fixes for duplicate ids, inbound frames, stop completion, and map retention.
#endregion

#region Design
// This file runs alone. #:include brings in the fake seam, and the namespace is block-scoped
// because the standalone entry point is a top-level statement.
// The aggregate runner compiles it with JARIBU_MULTI, which drops that entry point.
// A finished payload stays until the host sends Release. The next Send does not drop it.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace JsonRpcSessionMachine_
{
  using TimeWarp.Amuru.JsonRpc;
  using TimeWarp.Ramani;

  [TestTag("JsonRpc")]
  public class SendAsync_Given_Guard_
  {
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(5);

    [ModuleInitializer]
    internal static void Register() => RegisterTests<SendAsync_Given_Guard_>();

    public static async Task Ready_Notify_Should_WriteAFrameWithoutAnId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Notify("notifications/initialized", null));

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight.Count.ShouldBe(0);
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);
      string frame = fakeJsonRpcProcessSeam.Frames()[0];
      frame.ShouldEndWith("\n");
      frame.ShouldContain("\"method\":\"notifications/initialized\"");
      frame.ShouldNotContain("\"id\"");
    }

    public static async Task Notify_Should_BeRefusedWhenTheChildIsNotReadyOrHasExited()
    {
      (JsonRpcSessionMachine idleJsonRpcSessionMachine, _, _) = Create();
      await AssertRefusedAsync(
        idleJsonRpcSessionMachine,
        JsonRpcSessionState.Idle,
        new Notify("notifications/initialized", null),
        "the child is not ready"
      );

      (JsonRpcSessionMachine exitedJsonRpcSessionMachine, _, _) = await ReadyAsync();
      MachineStep childExitedMachineStep = await exitedJsonRpcSessionMachine.SendAsync(new ChildExited());
      childExitedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      await AssertRefusedAsync(
        exitedJsonRpcSessionMachine,
        JsonRpcSessionState.Exited,
        new Notify("notifications/initialized", null),
        "the child has exited"
      );
    }

    public static async Task InboundFrame_Should_ClassifyResponseNotificationAndRequest()
    {
      JsonRpcInbound responseJsonRpcInbound = JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","id":"7","result":true}""");
      responseJsonRpcInbound.JsonRpcInboundKind.ShouldBe(JsonRpcInboundKind.Response);
      responseJsonRpcInbound.Id.ShouldBe("7");
      JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","id":3,"error":{"code":1}}""").JsonRpcInboundKind
        .ShouldBe(JsonRpcInboundKind.Response);
      JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","method":"notifications/message"}""").JsonRpcInboundKind
        .ShouldBe(JsonRpcInboundKind.Ignored);
      JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","id":null,"error":{"code":-32700,"message":"Parse error"}}""").JsonRpcInboundKind
        .ShouldBe(JsonRpcInboundKind.Ignored);
      JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","id":"7","method":"sampling/createMessage"}""").JsonRpcInboundKind
        .ShouldBe(JsonRpcInboundKind.Ignored);
      JsonRpcFrames.ReadInbound("{}").JsonRpcInboundKind.ShouldBe(JsonRpcInboundKind.Malformed);
      JsonRpcFrames.ReadInbound("not-json").JsonRpcInboundKind.ShouldBe(JsonRpcInboundKind.Malformed);
      await Task.CompletedTask;
    }

    public static async Task DuplicatePendingId_Should_Refuse()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new Send("7", "tools/list", null), "duplicate request id");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new Release("7"), "the request is not finished");

      jsonRpcSessionContext.InFlight.Count.ShouldBe(1);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Pending);
      fakeJsonRpcProcessSeam.Frames().Length.ShouldBe(1);
    }

    public static async Task FinishedId_Should_RefuseUntilReleased()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      MachineStep responseMachineStep = await jsonRpcSessionMachine.SendAsync(new Response("7", """{"id":"7","result":1}"""));
      responseMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Completed);

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new Send("7", "again", null), "duplicate request id");
      MachineStep releasedMachineStep = await jsonRpcSessionMachine.SendAsync(new Release("7"));
      releasedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionContext.InFlight.ContainsKey("7").ShouldBeFalse();

      MachineStep againMachineStep = await jsonRpcSessionMachine.SendAsync(new Send("7", "again", null));
      againMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Pending);
    }

    public static async Task NextSend_Should_KeepAnUnreadResult()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      await jsonRpcSessionMachine.SendAsync(new Send("8", "tools/call", null));
      string payload = """{"id":"7","result":1}""";
      await jsonRpcSessionMachine.SendAsync(new Response("7", payload));

      MachineStep nextMachineStep = await jsonRpcSessionMachine.SendAsync(new Send("9", "ping", null));

      nextMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Completed);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe(payload);
      jsonRpcSessionContext.InFlight["8"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Pending);
      jsonRpcSessionContext.InFlight["9"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Pending);
      jsonRpcSessionContext.InFlight.Count.ShouldBe(3);

      MachineStep releasedMachineStep = await jsonRpcSessionMachine.SendAsync(new Release("7"));
      releasedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight.ContainsKey("7").ShouldBeFalse();
      jsonRpcSessionContext.InFlight.Count.ShouldBe(2);
    }

    public static async Task Stopping_Release_Should_DropAFinishedId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      await jsonRpcSessionMachine.SendAsync(new Response("7", """{"id":"7","result":1}"""));
      fakeJsonRpcProcessSeam.HoldStop();
      MachineStep disposeMachineStep = await jsonRpcSessionMachine.SendAsync(new Dispose());
      disposeMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);

      MachineStep releasedMachineStep = await jsonRpcSessionMachine.SendAsync(new Release("7"));

      releasedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Stopping);
      jsonRpcSessionContext.InFlight.ContainsKey("7").ShouldBeFalse();
    }

    public static async Task Faulted_Release_Should_DropTheFailedId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      fakeJsonRpcProcessSeam.EnqueueFault(new InvalidOperationException("broken pipe"));
      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Faulted);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe("broken pipe");

      MachineStep releasedMachineStep = await jsonRpcSessionMachine.SendAsync(new Release("7"));

      releasedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Faulted);
      jsonRpcSessionContext.InFlight.ContainsKey("7").ShouldBeFalse();
    }

    public static async Task Exited_Release_Should_DropTheFailedId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      MachineStep exitedMachineStep = await jsonRpcSessionMachine.SendAsync(new ChildExited());
      exitedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe("the child exited");

      MachineStep releasedMachineStep = await jsonRpcSessionMachine.SendAsync(new Release("7"));

      releasedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Exited);
      jsonRpcSessionContext.InFlight.ContainsKey("7").ShouldBeFalse();
    }

    public static async Task Notification_Should_LeaveThePendingId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);
      string result = """{"jsonrpc":"2.0","id":"7","result":true}""";

      fakeJsonRpcProcessSeam.Enqueue("""{"jsonrpc":"2.0","method":"notifications/message","params":{"x":1}}""");
      fakeJsonRpcProcessSeam.Enqueue(result);

      await UntilAsync(() => jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus == JsonRpcInFlightStatus.Completed);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe(result);
    }

    public static async Task NullIdError_Should_LeaveThePendingId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);
      string result = """{"jsonrpc":"2.0","id":"7","result":true}""";

      fakeJsonRpcProcessSeam.Enqueue("""{"jsonrpc":"2.0","id":null,"error":{"code":-32700,"message":"Parse error"}}""");
      fakeJsonRpcProcessSeam.Enqueue(result);

      await UntilAsync(() => jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus == JsonRpcInFlightStatus.Completed);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe(result);
    }

    public static async Task ServerRequest_Should_NotCompleteTheClientId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);
      string result = """{"jsonrpc":"2.0","id":"7","result":true}""";

      fakeJsonRpcProcessSeam.Enqueue("""{"jsonrpc":"2.0","id":"7","method":"sampling/createMessage"}""");
      fakeJsonRpcProcessSeam.Enqueue(result);

      await UntilAsync(() => jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus == JsonRpcInFlightStatus.Completed);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe(result);
    }

    public static async Task MalformedFrame_Should_FaultTheSession()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);

      fakeJsonRpcProcessSeam.Enqueue("not-json");

      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Faulted);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe("a JSON-RPC frame is not a response");
    }

    public static async Task StoppingCompletion_Should_FailThePendingId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      StepLog stepLog = new();
      jsonRpcSessionMachine.MachineStepObserver = stepLog;

      MachineStep disposeMachineStep = await jsonRpcSessionMachine.SendAsync(new Dispose());

      disposeMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Exited);
      fakeJsonRpcProcessSeam.StopCount.ShouldBe(1);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe("the child exited");
      stepLog.Snapshot().ShouldContain(machineStep => machineStep.Signal is ChildExited && machineStep.MachineStepOutcome == MachineStepOutcome.Taken);
    }

    private static (JsonRpcSessionMachine Machine, JsonRpcSessionContext Context, FakeJsonRpcProcessSeam Seam) Create()
    {
      FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam = new();
      JsonRpcSessionMachine jsonRpcSessionMachine = new();
      JsonRpcSessionContext jsonRpcSessionContext = new(fakeJsonRpcProcessSeam, jsonRpcSessionMachine);
      jsonRpcSessionMachine.Start(jsonRpcSessionContext);
      return (jsonRpcSessionMachine, jsonRpcSessionContext, fakeJsonRpcProcessSeam);
    }

    private static async Task<(JsonRpcSessionMachine Machine, JsonRpcSessionContext Context, FakeJsonRpcProcessSeam Seam)> ReadyAsync()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = Create();
      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Start());
      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Ready);
      return (jsonRpcSessionMachine, jsonRpcSessionContext, fakeJsonRpcProcessSeam);
    }

    private static async Task AssertRefusedAsync
    (
      JsonRpcSessionMachine jsonRpcSessionMachine,
      JsonRpcSessionState jsonRpcSessionState,
      ISignal signal,
      string reason
    )
    {
      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(signal);
      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Refused);
      machineStep.Reason.ShouldBe(reason);
      jsonRpcSessionMachine.State.ShouldBe(jsonRpcSessionState);
    }

    private static async Task UntilAsync(Func<bool> condition)
    {
      DateTime deadline = DateTime.UtcNow + Wait;
      while (!condition())
      {
        if (DateTime.UtcNow > deadline)
        {
          throw new TimeoutException("the session did not reach the expected state");
        }

        await Task.Delay(5);
      }
    }

    private sealed class StepLog : IMachineStepObserver
    {
      private readonly List<MachineStep> Steps = [];

      public void OnStep(MachineStep step)
      {
        lock (Steps)
        {
          Steps.Add(step);
        }
      }

      public MachineStep[] Snapshot()
      {
        lock (Steps)
        {
          return [.. Steps];
        }
      }
    }
  }
}
