#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for DotNet.Run() - validates the fluent API for running .NET projects
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: DotNet (the static class providing command builders)
// Action: Run (the method being tested)
// Tests verify command string generation for various configuration options.
// WithTimeout is an execution limit, so the command string stays unchanged and a mock proves the limit.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace DotNet_
{
  [TestTag("DotNetCommands")]
  public class Run_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Run_Given_>();

    public static async Task NoOptions_Should_BuildBasicCommand()
    {
      string command = DotNet.Run()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet run");

      await Task.CompletedTask;
    }

    public static async Task FluentConfiguration_Should_BuildCompleteCommand()
    {
      string command = DotNet.Run()
        .WithTarget(RunTarget.Project("test.csproj"))
        .WithConfiguration("Debug")
        .WithFramework("net11.0")
        .WithNoRestore()
        .WithArguments("--help")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet run --project test.csproj --configuration Debug --framework net11.0 --no-restore -- --help");

      await Task.CompletedTask;
    }

    public static async Task MethodChaining_Should_BuildCompleteCommand()
    {
      string command = DotNet.Run()
        .WithTarget(RunTarget.Project("test.csproj"))
        .WithConfiguration("Release")
        .WithNoRestore()
        .WithNoBuild()
        .WithVerbosity(Verbosity.Minimal)
        .WithArguments("arg1", "arg2")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet run --project test.csproj --configuration Release --no-restore --no-build --verbosity minimal -- arg1 arg2");

      await Task.CompletedTask;
    }

    public static async Task WorkingDirectoryAndEnvVars_Should_NotAppearInCommandString()
    {
      string command = DotNet.Run()
        .WithTarget(RunTarget.Project("test.csproj"))
        .WithWorkingDirectory("/tmp")
        .WithEnvironmentVariable("TEST_VAR", "test_value")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet run --project test.csproj");

      await Task.CompletedTask;
    }

    public static async Task ExtendedOptions_Should_IncludeAllOptions()
    {
      string command = DotNet.Run()
        .WithTarget(RunTarget.Project("test.csproj"))
        .WithArchitecture("x64")
        .WithOperatingSystem("linux")
        .WithLaunchProfile("Development")
        .WithInteractive()
        .WithTerminalLogger(TerminalLoggerMode.Auto)
        .WithProperty("Configuration", "Debug")
        .WithProperty("Platform", "AnyCPU")
        .WithProcessEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development")
        .WithNoLaunchProfile()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet run --project test.csproj --arch x64 --os linux --launch-profile Development --interactive --tl:auto --property:Configuration=Debug --property:Platform=AnyCPU -e ASPNETCORE_ENVIRONMENT=Development --no-launch-profile");

      await Task.CompletedTask;
    }

    public static async Task WithFile_Should_IncludeFileOption()
    {
      string command = DotNet.Run()
        .WithTarget(RunTarget.File("app.cs"))
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet run --file app.cs");

      await Task.CompletedTask;
    }

    public static async Task LastTarget_Should_ReplacePreviousTarget()
    {
      DotNet.Run().WithTarget(RunTarget.Project("test.csproj")).WithTarget(RunTarget.File("app.cs"))
        .Build().ToCommandString().ShouldBe("dotnet run --file app.cs");
      Should.Throw<ArgumentException>(() => RunTarget.File(" "));
      Should.Throw<ArgumentOutOfRangeException>(() => DotNet.Run().WithVerbosity((Verbosity)999));

      await Task.CompletedTask;
    }

    public static async Task NonExistentProject_Should_BuildValidCommand()
    {
      string command = DotNet.Run()
        .WithTarget(RunTarget.Project("nonexistent.csproj"))
        .WithConfiguration("Debug")
        .WithNoRestore()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet run --project nonexistent.csproj --configuration Debug --no-restore");

      await Task.CompletedTask;
    }

    public static async Task WithNoCacheAndArtifactsPath_Should_IncludeFlags()
    {
      string command = DotNet.Run()
        .WithTarget(RunTarget.File("app.cs"))
        .WithNoCache()
        .WithArtifactsPath("artifacts/owned")
        .WithArguments("--repo", "src")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet run --file app.cs --no-cache --artifacts-path artifacts/owned -- --repo src");

      await Task.CompletedTask;
    }

    public static async Task WithArtifactsPathBlank_Should_Throw()
    {
      DotNetRunBuilder dotNetRunBuilder = DotNet.Run();

      Should.Throw<ArgumentException>(() => dotNetRunBuilder.WithArtifactsPath(""));
      Should.Throw<ArgumentException>(() => dotNetRunBuilder.WithArtifactsPath(" "));

      await Task.CompletedTask;
    }

    public static async Task WithTimeout_Should_LeaveTheCommandStringUnchanged()
    {
      string command = DotNet.Run()
        .WithTimeout(TimeSpan.FromMinutes(10))
        .WithTimeoutGracePeriod(TimeSpan.Zero)
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet run");

      await Task.CompletedTask;
    }

    public static async Task WithTimeoutInvalid_Should_Throw()
    {
      Should.Throw<ArgumentOutOfRangeException>(() => DotNet.Run().WithTimeout(TimeSpan.Zero));
      Should.Throw<ArgumentOutOfRangeException>(() => DotNet.Run().WithTimeoutGracePeriod(TimeSpan.FromMilliseconds(-1)));

      await Task.CompletedTask;
    }

    public static async Task WithTimeout_Should_StopASlowRun()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("dotnet", "run", "--file", "app.cs")
          .Delays(TimeSpan.FromSeconds(5))
          .Returns("ran");

        CommandOutput commandOutput = await DotNet.Run()
          .WithTarget(RunTarget.File("app.cs"))
          .WithTimeout(TimeSpan.FromMilliseconds(200))
          .WithTimeoutGracePeriod(TimeSpan.Zero)
          .Build()
          .CaptureAsync();

        commandOutput.TimedOut.ShouldBeTrue();
        commandOutput.ExitCode.ShouldBe(CommandResult.TimeoutExitCode);
      }
    }
  }
}
