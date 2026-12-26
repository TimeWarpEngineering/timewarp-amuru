#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for CliConfiguration.ClearCommandPath() - validates clearing custom command paths
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// ClearCommandPath removes a previously set custom path for a command
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace CliConfiguration_
{
  [TestTag("Configuration")]
  public class ClearCommandPath_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<ClearCommandPath_Given_>();

    public static async Task ExistingPath_Should_RemoveCustomPath()
    {
      if (OperatingSystem.IsWindows())
      {
        return;
      }

      try
      {
        CliConfiguration.SetCommandPath("echo", "/bin/true");
        (await Shell.Builder("echo").WithArguments("original").CaptureAsync()).Stdout.ShouldBeEmpty();

        CliConfiguration.ClearCommandPath("echo");

        (await Shell.Builder("echo").WithArguments("original").CaptureAsync()).Stdout.ShouldBe("original");
      }
      finally
      {
        CliConfiguration.Reset();
      }
    }
  }
}
