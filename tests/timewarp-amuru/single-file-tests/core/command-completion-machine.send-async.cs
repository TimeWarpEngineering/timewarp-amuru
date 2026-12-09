#!/usr/bin/env -S dotnet --

#region Purpose
// Steps the command-completion oracle through every accepted signal and every refusal.
#endregion

#region Design
// SendAsync's MachineStep is the assertion. No step observer and no completion source on a signal.
// The host token cancels the Running do-activity when the harness is disposed.
// A thrown entry still leaves the machine in the state it entered, so the result is readable after the exception.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace CommandCompletionMachine_
{
  using TimeWarp.Amuru.Testing.CommandCompletion;
  using TimeWarp.Ramani;

  [TestTag("Core")]
  public class SendAsync_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<SendAsync_Given_>();

    public static async Task Definition_Should_Build()
    {
      StateMachineDefinition stateMachineDefinition = CommandCompletionMachine.Definition();

      stateMachineDefinition.Name.ShouldBe("command-completion");
      await Task.CompletedTask;
    }

    public static async Task Running_ChildExited_Should_ExitWithThatCode()
    {
      using var run = new Run(new CommandCompletionContext());

      MachineStep machineStep = await run.CommandCompletionMachine.SendAsync(new ChildExited(3));

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      run.CommandCompletionMachine.State.ShouldBe(CommandCompletionState.Exited);
      run.CommandCompletionContext.LastOutputCommandOutput.ShouldNotBeNull();
      run.CommandCompletionContext.LastOutputCommandOutput.ExitCode.ShouldBe(3);
      run.CommandCompletionContext.LastOutputCommandOutput.TimedOut.ShouldBeFalse();
      run.CommandCompletionContext.Order.ShouldBe([
        CommandCompletionContext.TtyStandardInputCheck,
        CommandCompletionContext.TtyPipelineCheck,
        CommandCompletionContext.MockMatch
      ]);
    }

    public static async Task Running_TimeoutElapsed_Should_InterruptWithoutAResult()
    {
      using var run = new Run(new CommandCompletionContext());

      MachineStep machineStep = await run.CommandCompletionMachine.SendAsync(new TimeoutElapsed());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      run.CommandCompletionMachine.State.ShouldBe(CommandCompletionState.Interrupting);
      run.CommandCompletionContext.LastOutputCommandOutput.ShouldBeNull();
    }

    public static async Task Interrupting_ChildExited_Should_ExitWithTheChildCode()
    {
      using var run = new Run(new CommandCompletionContext());
      await run.CommandCompletionMachine.SendAsync(new TimeoutElapsed());

      MachineStep machineStep = await run.CommandCompletionMachine.SendAsync(new ChildExited(130));

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      run.CommandCompletionMachine.State.ShouldBe(CommandCompletionState.Exited);
      run.CommandCompletionContext.LastOutputCommandOutput.ShouldNotBeNull();
      run.CommandCompletionContext.LastOutputCommandOutput.ExitCode.ShouldBe(130);
      run.CommandCompletionContext.LastOutputCommandOutput.TimedOut.ShouldBeFalse();
    }

    public static async Task Interrupting_GraceElapsed_Should_TimeOutWith124()
    {
      using var run = new Run(new CommandCompletionContext());
      await run.CommandCompletionMachine.SendAsync(new TimeoutElapsed());

      MachineStep machineStep = await run.CommandCompletionMachine.SendAsync(new GraceElapsed());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      run.CommandCompletionMachine.State.ShouldBe(CommandCompletionState.TimedOut);
      run.CommandCompletionContext.LastOutputCommandOutput.ShouldNotBeNull();
      run.CommandCompletionContext.LastOutputCommandOutput.ExitCode.ShouldBe(CommandResult.TimeoutExitCode);
      run.CommandCompletionContext.LastOutputCommandOutput.TimedOut.ShouldBeTrue();
    }

    public static async Task Running_CallerCanceled_Should_CancelWithoutLastOutput()
    {
      using var run = new Run(new CommandCompletionContext());

      await Should.ThrowAsync<OperationCanceledException>(() => run.CommandCompletionMachine.SendAsync(new CallerCanceled()));

      run.CommandCompletionMachine.State.ShouldBe(CommandCompletionState.Canceled);
      run.CommandCompletionContext.LastOutputCommandOutput.ShouldBeNull();
    }

    public static async Task Interrupting_CallerCanceled_Should_CancelWithoutLastOutput()
    {
      using var run = new Run(new CommandCompletionContext());
      await run.CommandCompletionMachine.SendAsync(new TimeoutElapsed());

      await Should.ThrowAsync<OperationCanceledException>(() => run.CommandCompletionMachine.SendAsync(new CallerCanceled()));

      run.CommandCompletionMachine.State.ShouldBe(CommandCompletionState.Canceled);
      run.CommandCompletionContext.LastOutputCommandOutput.ShouldBeNull();
    }

    public static async Task GraceElapsed_WhenCallerTokenFired_Should_CancelInsteadOfTimingOut()
    {
      using var run = new Run(new CommandCompletionContext());
      await run.CommandCompletionMachine.SendAsync(new TimeoutElapsed());
      run.CommandCompletionContext.CallerTokenFired = true;

      await Should.ThrowAsync<OperationCanceledException>(() => run.CommandCompletionMachine.SendAsync(new GraceElapsed()));

      run.CommandCompletionMachine.State.ShouldBe(CommandCompletionState.Canceled);
      run.CommandCompletionContext.LastOutputCommandOutput.ShouldBeNull();
    }

    public static async Task TimedOut_ZeroExitValidation_Should_RecordThenThrow()
    {
      using var run = new Run(new CommandCompletionContext { ZeroExitValidation = true });
      await run.CommandCompletionMachine.SendAsync(new TimeoutElapsed());

      TimeoutException timeoutException = await Should.ThrowAsync<TimeoutException>(
        () => run.CommandCompletionMachine.SendAsync(new GraceElapsed()));

      timeoutException.Message.ShouldContain("timed out");
      timeoutException.Message.ShouldContain("terminated");
      run.CommandCompletionMachine.State.ShouldBe(CommandCompletionState.TimedOut);
      run.CommandCompletionContext.LastOutputCommandOutput.ShouldNotBeNull();
      run.CommandCompletionContext.LastOutputCommandOutput.ExitCode.ShouldBe(CommandResult.TimeoutExitCode);
      run.CommandCompletionContext.LastOutputCommandOutput.TimedOut.ShouldBeTrue();
    }

    public static async Task TimedOut_TtyZeroExit_Should_RecordWithoutThrowing()
    {
      using var run = new Run(new CommandCompletionContext
      {
        ZeroExitValidation = true,
        IsTty = true
      });
      await run.CommandCompletionMachine.SendAsync(new TimeoutElapsed());

      MachineStep machineStep = await run.CommandCompletionMachine.SendAsync(new GraceElapsed());

      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Taken);
      run.CommandCompletionMachine.State.ShouldBe(CommandCompletionState.TimedOut);
      run.CommandCompletionContext.LastOutputCommandOutput.ShouldNotBeNull();
      run.CommandCompletionContext.LastOutputCommandOutput.ExitCode.ShouldBe(CommandResult.TimeoutExitCode);
      run.CommandCompletionContext.LastOutputCommandOutput.TimedOut.ShouldBeTrue();
    }

    public static async Task TtyConfiguredStandardInput_Should_RefuseBeforeMockMatch()
    {
      var commandCompletionContext = new CommandCompletionContext
      {
        IsTty = true,
        ConfiguredStandardInput = "data"
      };

      InvalidOperationException invalidOperationException = Should.Throw<InvalidOperationException>(() => new Run(commandCompletionContext));

      invalidOperationException.Message.ShouldBe(CommandCompletionContext.TtyConfiguredStandardInputMessage);
      commandCompletionContext.Order.ShouldBe([
        CommandCompletionContext.TtyStandardInputCheck,
        CommandCompletionContext.Refusal
      ]);
      commandCompletionContext.Order.ShouldNotContain(CommandCompletionContext.MockMatch);
      await Task.CompletedTask;
    }

    public static async Task TtyEmptyStandardInput_Should_RefuseBeforeMockMatch()
    {
      var commandCompletionContext = new CommandCompletionContext
      {
        IsTty = true,
        ConfiguredStandardInput = string.Empty
      };

      InvalidOperationException invalidOperationException = Should.Throw<InvalidOperationException>(() => new Run(commandCompletionContext));

      invalidOperationException.Message.ShouldBe(CommandCompletionContext.TtyConfiguredStandardInputMessage);
      commandCompletionContext.Order.ShouldNotContain(CommandCompletionContext.MockMatch);
      await Task.CompletedTask;
    }

    public static async Task TtyPipeline_Should_RefuseBeforeMockMatch()
    {
      var commandCompletionContext = new CommandCompletionContext
      {
        IsTty = true,
        IsPipeline = true
      };

      InvalidOperationException invalidOperationException = Should.Throw<InvalidOperationException>(() => new Run(commandCompletionContext));

      invalidOperationException.Message.ShouldBe(CommandCompletionContext.TtyPipelineMessage);
      commandCompletionContext.Order.ShouldBe([
        CommandCompletionContext.TtyStandardInputCheck,
        CommandCompletionContext.TtyPipelineCheck,
        CommandCompletionContext.Refusal
      ]);
      commandCompletionContext.Order.ShouldNotContain(CommandCompletionContext.MockMatch);
      await Task.CompletedTask;
    }

    public static async Task TtyPipelineWithStandardInput_Should_RefuseStandardInputFirst()
    {
      var commandCompletionContext = new CommandCompletionContext
      {
        IsTty = true,
        IsPipeline = true,
        ConfiguredStandardInput = "data"
      };

      InvalidOperationException invalidOperationException = Should.Throw<InvalidOperationException>(() => new Run(commandCompletionContext));

      invalidOperationException.Message.ShouldBe(CommandCompletionContext.TtyConfiguredStandardInputMessage);
      commandCompletionContext.Order.ShouldBe([
        CommandCompletionContext.TtyStandardInputCheck,
        CommandCompletionContext.Refusal
      ]);
      await Task.CompletedTask;
    }

    public static async Task Running_GraceElapsed_Should_BeRefused()
    {
      using var run = new Run(new CommandCompletionContext());

      await AssertRefusedAsync(
        run.CommandCompletionMachine,
        CommandCompletionState.Running,
        new GraceElapsed(),
        "the grace period has not started");
    }

    public static async Task Interrupting_TimeoutElapsed_Should_BeRefused()
    {
      using var run = new Run(new CommandCompletionContext());
      await run.CommandCompletionMachine.SendAsync(new TimeoutElapsed());

      await AssertRefusedAsync(
        run.CommandCompletionMachine,
        CommandCompletionState.Interrupting,
        new TimeoutElapsed(),
        "the run is already interrupting");
    }

    public static async Task Exited_Signals_Should_BeRefused()
    {
      using var run = new Run(new CommandCompletionContext());
      await run.CommandCompletionMachine.SendAsync(new ChildExited(0));

      await AssertTerminalAsync(run.CommandCompletionMachine, CommandCompletionState.Exited, "the run has exited");
    }

    public static async Task TimedOut_Signals_Should_BeRefused()
    {
      using var run = new Run(new CommandCompletionContext());
      await run.CommandCompletionMachine.SendAsync(new TimeoutElapsed());
      await run.CommandCompletionMachine.SendAsync(new GraceElapsed());

      await AssertTerminalAsync(run.CommandCompletionMachine, CommandCompletionState.TimedOut, "the run has timed out");
    }

    public static async Task Canceled_Signals_Should_BeRefused()
    {
      using var run = new Run(new CommandCompletionContext());
      await Should.ThrowAsync<OperationCanceledException>(() => run.CommandCompletionMachine.SendAsync(new CallerCanceled()));

      await AssertTerminalAsync(run.CommandCompletionMachine, CommandCompletionState.Canceled, "the run was canceled");
    }

    private static async Task AssertTerminalAsync(
      CommandCompletionMachine commandCompletionMachine,
      CommandCompletionState commandCompletionState,
      string reason)
    {
      await AssertRefusedAsync(commandCompletionMachine, commandCompletionState, new ChildExited(9), reason);
      await AssertRefusedAsync(commandCompletionMachine, commandCompletionState, new TimeoutElapsed(), reason);
      await AssertRefusedAsync(commandCompletionMachine, commandCompletionState, new GraceElapsed(), reason);
      await AssertRefusedAsync(commandCompletionMachine, commandCompletionState, new CallerCanceled(), reason);
    }

    private static async Task AssertRefusedAsync(
      CommandCompletionMachine commandCompletionMachine,
      CommandCompletionState commandCompletionState,
      ISignal signal,
      string reason)
    {
      MachineStep machineStep = await commandCompletionMachine.SendAsync(signal);
      machineStep.MachineStepOutcome.ShouldBe(MachineStepOutcome.Refused);
      machineStep.Reason.ShouldBe(reason);
      commandCompletionMachine.State.ShouldBe(commandCompletionState);
    }

    private sealed class Run : IDisposable
    {
      private readonly CancellationTokenSource CancellationTokenSource;

      public Run(CommandCompletionContext commandCompletionContext)
      {
        CommandCompletionContext = commandCompletionContext;
        CancellationTokenSource = new CancellationTokenSource();
        CommandCompletionMachine = new CommandCompletionMachine();
        CommandCompletionMachine.HostCancellation = CancellationTokenSource.Token;
        try
        {
          CommandCompletionMachine.Start(commandCompletionContext);
        }
        catch
        {
          CancellationTokenSource.Cancel();
          CancellationTokenSource.Dispose();
          throw;
        }
      }

      public CommandCompletionMachine CommandCompletionMachine { get; }

      public CommandCompletionContext CommandCompletionContext { get; }

      public void Dispose()
      {
        CancellationTokenSource.Cancel();
        CancellationTokenSource.Dispose();
      }
    }
  }
}
