#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for CliConfiguration.Reset() - validates resetting all configuration
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// Reset clears all custom command paths
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace CliConfiguration_
{
  [TestTag("Configuration")]
  public class Reset_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Reset_Given_>();

    public static async Task MultiplePaths_Should_ClearAll()
    {
      if (OperatingSystem.IsWindows())
      {
        return;
      }

      try
      {
        CliConfiguration.SetCommandPath("echo", "/bin/true");
        (await Shell.Builder("echo").WithArguments("original").CaptureAsync()).Stdout.ShouldBeEmpty();
        CliConfiguration.SetCommandPath("printf", "/bin/true");
        (await Shell.Builder("printf").WithArguments("original").CaptureAsync()).Stdout.ShouldBeEmpty();

        CliConfiguration.Reset();

        (await Shell.Builder("echo").WithArguments("original").CaptureAsync()).Stdout.ShouldBe("original");
        (await Shell.Builder("printf").WithArguments("original").CaptureAsync()).Stdout.ShouldBe("original");
      }
      finally
      {
        CliConfiguration.Reset();
      }
    }
  }
}
