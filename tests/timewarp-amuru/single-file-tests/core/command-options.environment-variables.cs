#!/usr/bin/env -S dotnet --

#region Purpose
// Tests that CommandOptions.With* copies EnvironmentVariables instead of aliasing the dictionary
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// Mutating the source options dictionary must not change a derived instance
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace CommandOptions_
{
  [TestTag("Core")]
  public class EnvironmentVariables_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<EnvironmentVariables_Given_>();

    public static Task WithWorkingDirectory_Should_CopyEnvironmentVariables()
    {
      CommandOptions originalCommandOptions = new CommandOptions().WithEnvironmentVariable("K", "V");
      CommandOptions derivedCommandOptions = originalCommandOptions.WithWorkingDirectory(Path.GetTempPath());

      originalCommandOptions.EnvironmentVariables!["K"] = "mutated";

      derivedCommandOptions.EnvironmentVariables!["K"].ShouldBe("V");
      derivedCommandOptions.WorkingDirectory.ShouldBe(Path.GetTempPath());
      return Task.CompletedTask;
    }

    public static Task WithNoValidation_Should_CopyEnvironmentVariables()
    {
      CommandOptions originalCommandOptions = new CommandOptions().WithEnvironmentVariable("K", "V");
      CommandOptions derivedCommandOptions = originalCommandOptions.WithNoValidation();

      originalCommandOptions.EnvironmentVariables!["K"] = "mutated";

      derivedCommandOptions.EnvironmentVariables!["K"].ShouldBe("V");
      return Task.CompletedTask;
    }

    public static Task WithZeroExitCodeValidation_Should_CopyEnvironmentVariables()
    {
      CommandOptions originalCommandOptions = new CommandOptions().WithEnvironmentVariable("K", "V");
      CommandOptions derivedCommandOptions = originalCommandOptions.WithZeroExitCodeValidation();

      originalCommandOptions.EnvironmentVariables!["K"] = "mutated";

      derivedCommandOptions.EnvironmentVariables!["K"].ShouldBe("V");
      return Task.CompletedTask;
    }
  }
}
