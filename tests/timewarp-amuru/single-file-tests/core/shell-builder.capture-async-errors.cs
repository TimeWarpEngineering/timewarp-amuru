#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for ShellBuilder.CaptureAsync() error handling - validates behavior with invalid commands and failures
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// Tests error conditions: non-existent commands, non-zero exits, empty commands, special characters
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ShellBuilder_
{
  [TestTag("Core")]
  public class CaptureAsync_Given_ErrorConditions_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<CaptureAsync_Given_ErrorConditions_>();

    public static async Task MissingProgram_Should_ReportNotFound()
    {
      CommandResult commandResult = Shell.Builder("nonexistentcommand12345").Build();
      CommandOutput commandOutput = await commandResult.CaptureAsync();

      commandResult.LastOutput.ShouldBeSameAs(commandOutput);
      commandOutput.NotFound.ShouldBeTrue();
      commandOutput.Success.ShouldBeFalse();
      commandOutput.TimedOut.ShouldBeFalse();
      commandOutput.ExitCode.ShouldBe(CommandResult.NeverRanExitCode);
      commandOutput.Stdout.ShouldBeEmpty();
      commandOutput.Stderr.ShouldContain("nonexistentcommand12345");
    }

    public static async Task MissingProgram_Should_ReportNotFoundAcrossModes()
    {
      CommandResult commandResult = Shell.Builder("nonexistentcommand12345").WithNoValidation().Build();
      (await commandResult.RunAsync()).ShouldBe(CommandResult.NeverRanExitCode);
      commandResult.LastOutput.ShouldNotBeNull().NotFound.ShouldBeTrue();
      (await commandResult.RunAndCaptureAsync()).NotFound.ShouldBeTrue();
      (await commandResult.PassthroughAsync()).NotFound.ShouldBeTrue();
      (await commandResult.TtyPassthroughAsync()).NotFound.ShouldBeTrue();
    }

    public static async Task MissingProgram_Should_EndStreamsAndRecordNotFound()
    {
      CommandResult commandResult = Shell.Builder("nonexistentcommand12345").Build();
      (await commandResult.StreamStdoutAsync().ToListAsync()).ShouldBeEmpty();
      commandResult.LastOutput.ShouldNotBeNull().NotFound.ShouldBeTrue();

      CommandResult timedCommandResult = Shell.Builder("nonexistentcommand12345").WithTimeout(TimeSpan.FromSeconds(5)).Build();
      (await timedCommandResult.StreamCombinedAsync().ToListAsync()).ShouldBeEmpty();
      timedCommandResult.LastOutput.ShouldNotBeNull().NotFound.ShouldBeTrue();
    }

    public static async Task MissingProgramWithStrictValidation_Should_Throw()
    {
      await Should.ThrowAsync<System.ComponentModel.Win32Exception>(() =>
        Shell.Builder("nonexistentcommand12345").WithZeroExitCodeValidation().CaptureAsync());
    }

    public static async Task MissingWorkingDirectory_Should_Throw()
    {
      await Should.ThrowAsync<System.ComponentModel.Win32Exception>(() =>
        Shell.Builder("echo").WithWorkingDirectory(Path.GetRandomFileName()).CaptureAsync());
    }

    public static async Task NonZeroExitWithNoValidation_Should_ReturnEmptyStdout()
    {
      CommandOutput commandOutput = await Shell.Builder("ls")
        .WithArguments("/nonexistent/path/12345")
        .WithNoValidation()
        .CaptureAsync();

      commandOutput.Stdout.ShouldBeNullOrEmpty();
    }

    public static async Task NonZeroExit_Should_ReportFailureWithoutThrowing()
    {
      CommandOutput commandOutput = await Shell.Builder("ls")
        .WithArguments("/nonexistent/path/12345")
        .CaptureAsync();

      commandOutput.Success.ShouldBeFalse();
      commandOutput.NotFound.ShouldBeFalse();
      commandOutput.ExitCode.ShouldNotBe(0);
    }

    public static async Task NonZeroExitWithZeroExitCodeValidation_Should_Throw()
    {
      await Should.ThrowAsync<Exception>(async () =>
        await Shell.Builder("ls")
          .WithArguments("/nonexistent/path/12345")
          .WithZeroExitCodeValidation()
          .CaptureAsync()
      );
    }

    public static async Task FailedCommandWithNoValidation_Should_ReturnEmptyLines()
    {
      CommandOutput commandOutput = await Shell.Builder("ls")
        .WithArguments("/nonexistent/path/12345")
        .WithNoValidation()
        .CaptureAsync();
      string[] lines = commandOutput.GetStdoutLines();

      lines.Length.ShouldBe(0);
    }

    public static async Task SpecialCharacters_Should_PassThrough()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("Hello \"World\" with 'quotes' and $pecial chars!")
        .CaptureAsync();

      commandOutput.Stdout.ShouldNotBeNullOrEmpty();
    }

    public static async Task EmptyCommand_Should_ReportNeverRanFailure()
    {
      CommandOutput commandOutput = await Shell.Builder("").CaptureAsync();

      commandOutput.Stdout.ShouldBeNullOrEmpty();
      commandOutput.Success.ShouldBeFalse();
      commandOutput.ExitCode.ShouldBe(CommandResult.NeverRanExitCode);
      commandOutput.NotFound.ShouldBeFalse();
    }

    public static async Task WhitespaceCommand_Should_ReportNeverRanFailure()
    {
      CommandOutput commandOutput = await Shell.Builder("   ").CaptureAsync();

      commandOutput.Stdout.ShouldBeNullOrEmpty();
      commandOutput.Success.ShouldBeFalse();
      commandOutput.ExitCode.ShouldBe(CommandResult.NeverRanExitCode);
      commandOutput.NotFound.ShouldBeFalse();
    }

    public static async Task FailedCommandWithNoValidation_Should_SetSuccessFalse()
    {
      CommandOutput commandOutput = await Shell.Builder("ls")
        .WithArguments("/nonexistent/path/12345")
        .WithNoValidation()
        .CaptureAsync();

      commandOutput.Success.ShouldBeFalse();
    }
  }
}
