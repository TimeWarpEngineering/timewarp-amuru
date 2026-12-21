#!/usr/bin/env -S dotnet --
#:include json-rpc-session-machine.fake-seam.cs

#region Purpose
// Steps the JSON-RPC session machine through every accepted signal and every refusal.
#endregion

#region Design
// The fake seam stands in for the child process. SendAsync's MachineStep is the assertion.
// Started is not sent by the test. The Starting activity's completion posts it.
// ChildExited is not sent by the host after Dispose. The Stopping activity's completion posts it.
// A test that sends ChildExited while Stopping holds the fake stop, so that completion cannot win the race.
// InternalsVisibleTo on TimeWarp.Amuru names this file's assembly and the multi-file runner.
// #:include pulls in the fake seam, so this file runs alone. The namespace is block-scoped
// because the standalone entry point is a top-level statement.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace JsonRpcSessionMachine_
{
  using System.Text.Json;
  using TimeWarp.Amuru.JsonRpc;
  using TimeWarp.Ramani;

  [TestTag("JsonRpc")]
  public class SendAsync_Given_
  {
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(5);

    [ModuleInitializer]
    internal static void Register() => RegisterTests<SendAsync_Given_>();

    public static async Task Definition_Should_Build()
    {
      StateMachineDefinition stateMachineDefinition = JsonRpcSessionMachine.Definition();

      stateMachineDefinition.Name.ShouldBe("json-rpc-session");
      await Task.CompletedTask;
    }

    public static async Task Frame_Should_BeNewlineDelimitedJson()
    {
      string frame = JsonRpcFrames.WriteRequest("9", "initialize", """{"x":1}""");

      frame.ShouldEndWith("\n");
      using var jsonDocument = JsonDocument.Parse(frame.TrimEnd('\n'));
      jsonDocument.RootElement.GetProperty("jsonrpc").GetString().ShouldBe("2.0");
      jsonDocument.RootElement.GetProperty("method").GetString().ShouldBe("initialize");
      jsonDocument.RootElement.GetProperty("params").GetProperty("x").GetInt32().ShouldBe(1);
      JsonRpcFrames.TryReadId(frame, out string id).ShouldBeTrue();
      id.ShouldBe("9");
      JsonRpcFrames.TryReadId("""{"id":3}""", out string numeric).ShouldBeTrue();
      numeric.ShouldBe("3");
      JsonRpcFrames.TryReadId("{}", out _).ShouldBeFalse();
      await Task.CompletedTask;
    }

    public static async Task Idle_Start_Should_EnterStarting()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = Create(holdStart: true);

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Start());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      machineStep.MachineConfiguration.ActiveStates.ShouldBe(["Starting"]);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Starting);
      fakeJsonRpcProcessSeam.StartCount.ShouldBe(0);
    }

    public static async Task Idle_IllegalSignals_Should_BeRefused()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = Create();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Idle, new Started(), "the child has not started");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Idle, new Send("1", "m", null), "the child is not ready");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Idle, new Response("1", "{}"), "the child is not ready");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Idle, new RequestTimeout("1"), "the child is not ready");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Idle, new Release("1"), "the child is not running");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Idle, new ChildExited(), "the child is not running");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Idle, new ReadFault(), "the child is not running");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Idle, new Dispose(), "the child is not running");
    }

    public static async Task Starting_Completion_Should_EnterReadyWithoutHostStarted()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = Create();
      StepLog stepLog = new();
      jsonRpcSessionMachine.MachineStepObserver = stepLog;

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Start());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Ready);
      fakeJsonRpcProcessSeam.StartCount.ShouldBe(1);
      stepLog.Snapshot().ShouldContain(machineStep => machineStep.Signal is Started && machineStep.MachineStepOutcome == MachineStepOutcome.Taken);
    }

    public static async Task Starting_Send_Should_RefuseBecauseTheChildIsNotReady()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await StartingAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Starting, new Send("1", "m", null), "the child is not ready");
    }

    public static async Task Starting_SecondStart_Should_Refuse()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await StartingAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Starting, new Start(), "the child is starting");
    }

    public static async Task Starting_ChildExited_Should_EnterExited()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await StartingAsync();

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new ChildExited());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      machineStep.MachineConfiguration.ActiveStates.ShouldBe(["Exited"]);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Exited);
    }

    public static async Task Starting_ReadFault_Should_EnterFaulted()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await StartingAsync();

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new ReadFault());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Faulted);
    }

    public static async Task Starting_OtherSignals_Should_BeRefused()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await StartingAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Starting, new Response("1", "{}"), "the child is not ready");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Starting, new RequestTimeout("1"), "the child is not ready");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Starting, new Release("1"), "the child is not ready");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Starting, new Dispose(), "the child is not ready");
    }

    public static async Task Ready_Send_Should_RecordTheIdAndWriteTheFrame()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", """{"cursor":"0"}"""));

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Pending);
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);
      string frame = fakeJsonRpcProcessSeam.Frames()[0];
      frame.ShouldEndWith("\n");
      using var jsonDocument = JsonDocument.Parse(frame.TrimEnd('\n'));
      jsonDocument.RootElement.GetProperty("id").GetString().ShouldBe("7");
      jsonDocument.RootElement.GetProperty("method").GetString().ShouldBe("tools/list");
      jsonDocument.RootElement.GetProperty("params").GetProperty("cursor").GetString().ShouldBe("0");
    }

    public static async Task Ready_OverlappingSends_Should_StayReady()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();

      MachineStep firstMachineStep = await jsonRpcSessionMachine.SendAsync(new Send("a", "one", null));
      MachineStep secondMachineStep = await jsonRpcSessionMachine.SendAsync(new Send("b", "two", null));

      firstMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      secondMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight.Count.ShouldBe(2);
    }

    public static async Task Ready_Response_Should_CompleteTheId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Response("7", """{"id":"7","result":1}"""));

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Completed);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe("""{"id":"7","result":1}""");
    }

    public static async Task Ready_UnknownResponse_Should_Refuse()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await ReadyAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new Response("missing", "{}"), "unknown request id");
    }

    public static async Task Ready_RequestTimeout_Should_CompleteTheIdAndStayReady()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      await jsonRpcSessionMachine.SendAsync(new Send("8", "tools/call", null));

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new RequestTimeout("7"));

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.TimedOut);
      jsonRpcSessionContext.InFlight["8"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Pending);
      MachineStep againMachineStep = await jsonRpcSessionMachine.SendAsync(new Send("9", "ping", null));
      againMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
    }

    public static async Task Ready_UnknownRequestTimeout_Should_Refuse()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await ReadyAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new RequestTimeout("missing"), "unknown request id");
    }

    public static async Task Ready_ChildExited_Should_FailEveryInFlightId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("a", "one", null));
      await jsonRpcSessionMachine.SendAsync(new Send("b", "two", null));

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new ChildExited());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      machineStep.MachineConfiguration.ActiveStates.ShouldBe(["Exited"]);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Exited);
      jsonRpcSessionContext.InFlight["a"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.InFlight["b"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.InFlight["a"].Payload.ShouldBe("the child exited");
    }

    public static async Task Ready_Dispose_Should_EnterStoppingAndStopTheSeam()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      fakeJsonRpcProcessSeam.HoldStop();

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Dispose());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Stopping);
      fakeJsonRpcProcessSeam.ReleaseStop();
      await UntilAsync(() => fakeJsonRpcProcessSeam.StopCount == 1);
      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Exited);
    }

    public static async Task Ready_ReadFault_Should_EnterFaulted()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, _) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new ReadFault());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Faulted);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
    }

    public static async Task Ready_ReadException_Should_FaultTheSession()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();

      fakeJsonRpcProcessSeam.EnqueueFault(new InvalidOperationException("broken pipe"));

      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Faulted);
    }

    public static async Task Ready_InboundFrame_Should_CompleteTheId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 1);

      fakeJsonRpcProcessSeam.Enqueue("""{"jsonrpc":"2.0","id":"7","result":true}""");

      await UntilAsync(() => jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus == JsonRpcInFlightStatus.Completed);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Ready);
      jsonRpcSessionContext.InFlight["7"].Payload.ShouldBe("""{"jsonrpc":"2.0","id":"7","result":true}""");
    }

    public static async Task Ready_EndOfStream_Should_FailInFlightIds()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("a", "one", null));
      await jsonRpcSessionMachine.SendAsync(new Send("b", "two", null));
      await UntilAsync(() => fakeJsonRpcProcessSeam.Frames().Length == 2);

      fakeJsonRpcProcessSeam.EnqueueEof();

      await UntilAsync(() => jsonRpcSessionMachine.State == JsonRpcSessionState.Exited);
      jsonRpcSessionContext.InFlight["a"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
      jsonRpcSessionContext.InFlight["b"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
    }

    public static async Task Ready_Start_Should_RefuseBecauseAlreadyRunning()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await ReadyAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new Start(), "already running");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Ready, new Started(), "already running");
    }

    public static async Task Stopping_ChildExitedFromReadyRequest_Should_FailTheId()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      await jsonRpcSessionMachine.SendAsync(new Send("7", "tools/list", null));
      fakeJsonRpcProcessSeam.HoldStop();
      MachineStep disposeMachineStep = await jsonRpcSessionMachine.SendAsync(new Dispose());
      disposeMachineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Stopping);

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new ChildExited());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Exited);
      jsonRpcSessionContext.InFlight["7"].JsonRpcInFlightStatus.ShouldBe(JsonRpcInFlightStatus.Failed);
    }

    public static async Task Stopping_ReadFault_Should_EnterFaulted()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await StoppingAsync();

      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new ReadFault());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Faulted);
    }

    public static async Task Stopping_Send_Should_Refuse()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await StoppingAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Stopping, new Send("1", "m", null), "the child is stopping");
    }

    public static async Task Stopping_OtherSignals_Should_BeRefused()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await StoppingAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Stopping, new Start(), "the child is stopping");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Stopping, new Started(), "the child is stopping");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Stopping, new Response("1", "{}"), "the child is stopping");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Stopping, new RequestTimeout("1"), "the child is stopping");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Stopping, new Release("1"), "the request is not finished");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Stopping, new Dispose(), "the child is stopping");
    }

    public static async Task Exited_SendAndStart_Should_BeRefused()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await ExitedAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Exited, new Send("1", "m", null), "the child has exited");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Exited, new Start(), "the child has exited");
    }

    public static async Task Exited_OtherSignals_Should_BeRefused()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await ExitedAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Exited, new Started(), "the child has exited");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Exited, new Response("1", "{}"), "the child has exited");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Exited, new RequestTimeout("1"), "the child has exited");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Exited, new Release("1"), "the request is not finished");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Exited, new ChildExited(), "the child has exited");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Exited, new ReadFault(), "the child has exited");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Exited, new Dispose(), "the child has exited");
    }

    public static async Task Faulted_SendAndStart_Should_BeRefused()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await FaultedAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Faulted, new Send("1", "m", null), "the session is faulted");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Faulted, new Start(), "the session is faulted");
    }

    public static async Task Faulted_OtherSignals_Should_BeRefused()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, _, _) = await FaultedAsync();

      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Faulted, new Started(), "the session is faulted");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Faulted, new Response("1", "{}"), "the session is faulted");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Faulted, new RequestTimeout("1"), "the session is faulted");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Faulted, new Release("1"), "the request is not finished");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Faulted, new ChildExited(), "the session is faulted");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Faulted, new ReadFault(), "the session is faulted");
      await AssertRefusedAsync(jsonRpcSessionMachine, JsonRpcSessionState.Faulted, new Dispose(), "the session is faulted");
    }

    private static (JsonRpcSessionMachine Machine, JsonRpcSessionContext Context, FakeJsonRpcProcessSeam Seam) Create(bool holdStart = false)
    {
      FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam = new() { HoldStart = holdStart };
      JsonRpcSessionMachine jsonRpcSessionMachine = new();
      JsonRpcSessionContext jsonRpcSessionContext = new(fakeJsonRpcProcessSeam, jsonRpcSessionMachine);
      jsonRpcSessionMachine.Start(jsonRpcSessionContext);
      return (jsonRpcSessionMachine, jsonRpcSessionContext, fakeJsonRpcProcessSeam);
    }

    private static async Task<(JsonRpcSessionMachine Machine, JsonRpcSessionContext Context, FakeJsonRpcProcessSeam Seam)> StartingAsync()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = Create(holdStart: true);
      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Start());
      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Starting);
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

    private static async Task<(JsonRpcSessionMachine Machine, JsonRpcSessionContext Context, FakeJsonRpcProcessSeam Seam)> StoppingAsync()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      fakeJsonRpcProcessSeam.HoldStop();
      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new Dispose());
      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      jsonRpcSessionMachine.State.ShouldBe(JsonRpcSessionState.Stopping);
      return (jsonRpcSessionMachine, jsonRpcSessionContext, fakeJsonRpcProcessSeam);
    }

    private static async Task<(JsonRpcSessionMachine Machine, JsonRpcSessionContext Context, FakeJsonRpcProcessSeam Seam)> ExitedAsync()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new ChildExited());
      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      return (jsonRpcSessionMachine, jsonRpcSessionContext, fakeJsonRpcProcessSeam);
    }

    private static async Task<(JsonRpcSessionMachine Machine, JsonRpcSessionContext Context, FakeJsonRpcProcessSeam Seam)> FaultedAsync()
    {
      (JsonRpcSessionMachine jsonRpcSessionMachine, JsonRpcSessionContext jsonRpcSessionContext, FakeJsonRpcProcessSeam fakeJsonRpcProcessSeam) = await ReadyAsync();
      MachineStep machineStep = await jsonRpcSessionMachine.SendAsync(new ReadFault());
      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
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
