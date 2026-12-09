#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for ShellBuilder.TtyPassthroughAsync() - validates TTY passthrough execution
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// TtyPassthroughAsync inherits the console. Configured standard input is refused.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ShellBuilder_
{
  [TestTag("Core")]
  public class TtyPassthroughAsync_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TtyPassthroughAsync_Given_>();

    public static async Task EchoCommand_Should_ReturnZeroExitCode()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("Hello TTY")
        .TtyPassthroughAsync();

      commandOutput.ExitCode.ShouldBe(0);
      commandOutput.Success.ShouldBeTrue();
      commandOutput.Stdout.ShouldBeNullOrEmpty();
    }

    public static async Task EmptyCommand_Should_ReportNeverRanFailure()
    {
      CommandResult nullCommandResult = Shell.Builder("").Build();

      CommandOutput commandOutput = await nullCommandResult.TtyPassthroughAsync();

      commandOutput.ExitCode.ShouldBe(CommandResult.NeverRanExitCode);
      commandOutput.Success.ShouldBeFalse();
    }

    public static async Task ConfiguredStandardInput_Should_Throw()
    {
      InvalidOperationException invalidOperationException = await Should.ThrowAsync<InvalidOperationException>
      (
        async () =>
          await Shell.Builder("echo")
            .WithArguments("hello")
            .WithStandardInput("data")
            .TtyPassthroughAsync()
      );

      invalidOperationException.Message.ShouldBe(
        "TtyPassthroughAsync requires console stdin; configured standard input cannot be used with a TTY");
    }

    public static async Task EmptyStandardInput_Should_Throw()
    {
      InvalidOperationException invalidOperationException = await Should.ThrowAsync<InvalidOperationException>
      (
        async () =>
          await Shell.Builder("echo")
            .WithArguments("hello")
            .WithStandardInput("")
            .TtyPassthroughAsync()
      );

      invalidOperationException.Message.ShouldBe(
        "TtyPassthroughAsync requires console stdin; configured standard input cannot be used with a TTY");
    }

    public static async Task Pipeline_Should_Throw()
    {
      InvalidOperationException invalidOperationException = await Should.ThrowAsync<InvalidOperationException>
      (
        async () =>
          await Shell.Builder("echo")
            .WithArguments("hello")
            .Pipe("cat")
            .TtyPassthroughAsync()
      );

      invalidOperationException.Message.ShouldBe(
        "TtyPassthroughAsync cannot run a pipeline; the upstream stage would be dropped");
    }

    public static async Task WorkingDirectory_Should_Work()
    {
      string tempDir = Path.GetTempPath();

      CommandOutput commandOutput = await Shell.Builder("pwd")
        .WithWorkingDirectory(tempDir)
        .TtyPassthroughAsync();

      commandOutput.ExitCode.ShouldBe(0);
    }

    public static async Task EnvironmentVariable_Should_SetExitCode()
    {
      CommandOutput commandOutput = await Shell.Builder("sh")
        .WithArguments("-c", "exit ${MY_EXIT_CODE:-1}")
        .WithEnvironmentVariable("MY_EXIT_CODE", "42")
        .TtyPassthroughAsync();

      commandOutput.ExitCode.ShouldBe(42);
    }

    public static async Task Cancellation_Should_CancelLongRunning()
    {
      using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

      try
      {
        await Shell.Builder("sleep")
          .WithArguments("10")
          .TtyPassthroughAsync(cancellationTokenSource.Token);

        throw new InvalidOperationException("Expected cancellation");
      }
      catch (OperationCanceledException)
      {
      }
    }

    public static async Task FailingCommand_Should_ReturnNonZeroExitCode()
    {
      CommandOutput commandOutput = await Shell.Builder("sh")
        .WithArguments("-c", "exit 5")
        .TtyPassthroughAsync();

      commandOutput.ExitCode.ShouldBe(5);
      commandOutput.Success.ShouldBeFalse();
    }

    public static async Task SleepCommand_Should_CaptureRunTime()
    {
      CommandOutput commandOutput = await Shell.Builder("sleep")
        .WithArguments("0.1")
        .TtyPassthroughAsync();

      commandOutput.ExitCode.ShouldBe(0);
      commandOutput.RunTime.TotalMilliseconds.ShouldBeGreaterThan(50);
    }

    public static async Task DotNetBuild_Should_BeCallable()
    {
      CommandOutput commandOutput = await DotNet.Build()
        .WithNoValidation()
        .TtyPassthroughAsync();

      _ = commandOutput.ExitCode;
    }
  }
}
