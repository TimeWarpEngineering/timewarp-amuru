#!/usr/bin/env -S dotnet --

#region Purpose
// Proves DotNetBuilder.WithTimeout is on the base builder and reaches execution.
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// This file proves the base builder. Build, Run, and Test prove their own WithTimeout methods.
// dotnet --version is a fast success path, so TimedOut stays false.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace DotNet_
{
  [TestTag("DotNetCommands")]
  public class WithTimeout_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<WithTimeout_Given_>();

    [Timeout(30000)]
    public static async Task BaseBuilder_Should_RunWithinTheTimeout()
    {
      CommandOutput commandOutput = await DotNet.Builder()
        .WithArguments("--version")
        .WithTimeout(TimeSpan.FromSeconds(30))
        .WithTimeoutGracePeriod(TimeSpan.FromSeconds(1))
        .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
        .WithEnvironmentVariable("DOTNET_NOLOGO", "1")
        .Build()
        .CaptureAsync();

      commandOutput.Success.ShouldBeTrue();
      commandOutput.TimedOut.ShouldBeFalse();
      commandOutput.Stdout.ShouldNotBeNullOrEmpty();
    }

    public static async Task MockDelayLongerThanTheTimeout_Should_ReportTimeout()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("dotnet", "--version")
          .Delays(TimeSpan.FromSeconds(5))
          .Returns("10.0.0");

        CommandOutput commandOutput = await DotNet.Builder()
          .WithArguments("--version")
          .WithTimeout(TimeSpan.FromMilliseconds(200))
          .Build()
          .CaptureAsync();

        commandOutput.TimedOut.ShouldBeTrue();
        commandOutput.ExitCode.ShouldBe(CommandResult.TimeoutExitCode);
      }
    }
  }
}
