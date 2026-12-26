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

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Notify(JsonRpcFrames.Write("notifications/initialized")));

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
        new Notify(JsonRpcFrames.Write("notifications/initialized")),
        "the child is not ready"
      );

      (JsonRpcSessionMachine exitedJsonRpcSessionMachine, _, _) = await ReadyAsync();
      MachineStep childExitedMachineStep = await exitedJsonRpcSessionMachine.SendAsync(new ChildExited());
      childExitedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      await AssertRefusedAsync(
        exitedJsonRpcSessionMachine,
        JsonRpcSessionState.Exited,
        new Notify(JsonRpcFrames.Write("notifications/initialized")),
        "the child has exited"
      );
    }

    public static async Task InboundFrame_Should_ClassifyResponseNotificationAndRequest()
    {
      JsonRpcInbound responseJsonRpcInbound = JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","id":"7","result":true}""");
      responseJsonRpcInbound.ShouldBeOfType<JsonRpcInbound.JsonRpcResponse.Result>().Id.ShouldBe("7");
      JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","id":3,"error":{"code":1}}""").ShouldBeOfType<JsonRpcInbound.JsonRpcResponse.Error>();
      JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","method":"notifications/message"}""").ShouldBeOfType<JsonRpcInbound.Notification>();
      JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","id":null,"error":{"code":-32700,"message":"Parse error"}}""").ShouldBeOfType<JsonRpcInbound.Ignored>();
      JsonRpcFrames.ReadInbound("""{"jsonrpc":"2.0","id":"7","method":"sampling/createMessage"}""").ShouldBeOfType<JsonRpcInbound.ServerRequest>();
      JsonRpcFrames.ReadInbound("""{"id":"1","error":null}""").ShouldBeOfType<JsonRpcInbound.Malformed>();
      JsonRpcError jsonRpcError = JsonRpcFrames.ReadInbound("""{"id":1,"error":{"code":-32000,"message":""}}""").ShouldBeOfType<JsonRpcInbound.JsonRpcResponse.Error>().JsonRpcError;
      jsonRpcError.Message.ShouldBe("");
      jsonRpcError.Code.ShouldBe(-32000);
      JsonRpcFrames.ReadInbound("{}").ShouldBeOfType<JsonRpcInbound.Malformed>();
      JsonRpcFrames.ReadInbound("not-json").ShouldBeOfType<JsonRpcInbound.Malformed>();
      await Task.CompletedTask;
    }

    public static async Task DuplicatePendingId_Should_Refuse()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new Send("7", JsonRpcFrames.Write("tools/list", id: "7")), "duplicate request id");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new Release("7"), "the request is not finished");

      jsonRpcSessionContext.InFlight.Count.ShouldBe(1);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Pending);
      fakeJsonRpcProcessSeam.Frames().Length.ShouldBe(1);
    }

    public static async Task FinishedId_Should_RefuseUntilReleased()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      MachineStep responseMachineStep = await jsonRpcSessionMachine.SendAsync(new Response(new JsonRpcInbound.JsonRpcResponse.Result("7", "1")));
      responseMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Completed);

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new Send("7", JsonRpcFrames.Write("again", id: "7")), "duplicate request id");
      MachineStep releasedMachineStep = await jsonRpcSessionMachine.SendAsync(new Release("7"));
      releasedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionContext.InFlight.ContainsKey("7").ShouldBeFalse();

      MachineStep againMachineStep = await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("again", id: "7")));
      againMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Pending);
    }

    public static async Task NextSend_Should_KeepAnUnreadResult()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      await jsonRpcSessionMachine.SendAsync(new Send("8", JsonRpcFrames.Write("tools/call", id: "8")));
      string payload = """{"id":"7","result":1}""";
      await jsonRpcSessionMachine.SendAsync(new Response(JsonRpcFrames.ReadInbound(payload).ShouldBeOfType<JsonRpcInbound.JsonRpcResponse.Result>()));

      MachineStep nextMachineStep = await jsonRpcSessionMachine.SendAsync(new Send("9", JsonRpcFrames.Write("ping", id: "9")));

      nextMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Completed);
      jsonRpcSessionContext.InFlight["7"].JsonRpcResponse.ShouldBeOfType<JsonRpcInbound.JsonRpcResponse.Result>().ResultJson.ShouldBe("1");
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
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      await jsonRpcSessionMachine.SendAsync(new Response(new JsonRpcInbound.JsonRpcResponse.Result("7", "1")));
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
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      fakeJsonRpcProcessSeam.EnqueueFault(new InvalidOperationException("broken pipe"));
      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Faulted);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.FaultReason.ShouldBe("broken pipe");

      MachineStep releasedMachineStep = await jsonRpcSessionMachine.SendAsync(new Release("7"));

      releasedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Faulted);
      jsonRpcSessionContext.InFlight.ContainsKey("7").ShouldBeFalse();
    }

    public static async Task Exited_Release_Should_DropTheFailedId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      MachineStep exitedMachineStep = await jsonRpcSessionMachine.SendAsync(new ChildExited());
      exitedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.FaultReason.ShouldBe("the child exited");

      MachineStep releasedMachineStep = await jsonRpcSessionMachine.SendAsync(new Release("7"));

      releasedMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Exited);
      jsonRpcSessionContext.InFlight.ContainsKey("7").ShouldBeFalse();
    }

    public static async Task Notification_Should_LeaveThePendingId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);
      string result = """{"jsonrpc":"2.0","id":"7","result":true}""";

      fakeJsonRpcProcessSeam.Enqueue("""{"jsonrpc":"2.0","method":"notifications/message","params":{"x":1}}""");
      fakeJsonRpcProcessSeam.Enqueue(result);

      await UntilAsync(() => jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus == JsonRpcInFlightStatus.Completed);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].JsonRpcResponse.ShouldBeOfType<JsonRpcInbound.JsonRpcResponse.Result>().ResultJson.ShouldBe("true");
    }

    public static async Task NullIdError_Should_LeaveThePendingId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);
      string result = """{"jsonrpc":"2.0","id":"7","result":true}""";

      fakeJsonRpcProcessSeam.Enqueue("""{"jsonrpc":"2.0","id":null,"error":{"code":-32700,"message":"Parse error"}}""");
      fakeJsonRpcProcessSeam.Enqueue(result);

      await UntilAsync(() => jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus == JsonRpcInFlightStatus.Completed);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].JsonRpcResponse.ShouldBeOfType<JsonRpcInbound.JsonRpcResponse.Result>().ResultJson.ShouldBe("true");
    }

    public static async Task ServerRequest_Should_NotCompleteTheClientId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);
      string result = """{"jsonrpc":"2.0","id":"7","result":true}""";

      fakeJsonRpcProcessSeam.Enqueue("""{"jsonrpc":"2.0","id":"7","method":"sampling/createMessage"}""");
      fakeJsonRpcProcessSeam.Enqueue("""{"jsonrpc":"2.0","id":7,"method":"ping"}""");
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 3);
      fakeJsonRpcProcessSeam.Frames()[1].ShouldBe("""{"jsonrpc":"2.0","id":"7","error":{"code":-32601,"message":"Method not found"}}""" + "\n");
      fakeJsonRpcProcessSeam.Frames()[2].ShouldBe("""{"jsonrpc":"2.0","id":7,"error":{"code":-32601,"message":"Method not found"}}""" + "\n");
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Pending);
      fakeJsonRpcProcessSeam.Enqueue(result);

      await UntilAsync(() => jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus == JsonRpcInFlightStatus.Completed);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].JsonRpcResponse.ShouldBeOfType<JsonRpcInbound.JsonRpcResponse.Result>().ResultJson.ShouldBe("true");
    }

    public static async Task MalformedFrame_Should_FaultTheSession()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);

      fakeJsonRpcProcessSeam.Enqueue("not-json");

      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Faulted);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.FaultReason.ShouldBe("a JSON-RPC frame is not a response: not-json");
    }

    public static async Task StoppingCompletion_Should_FailThePendingId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", JsonRpcFrames.Write("tools/list", id: "7")));
      StepLog stepLog = new();
      jsonRpcSessionMachine.MachineStepObserver = stepLog;

      MachineStep disposeMachineStep = await jsonRpcSessionMachine.SendAsync(new Dispose());

      disposeMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Exited);
      fakeJsonRpcProcessSeam.StopCount.ShouldBe(1);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.FaultReason.ShouldBe("the child exited");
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
