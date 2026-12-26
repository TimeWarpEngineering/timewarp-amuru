#!/usr/bin/env -S dotnet --

#region Purpose
// Verify the shared execution surface and the options passed from command groups to verbs.
#endregion

#region Design
// Call all four builder families through the same generic execution method.
// The NuGet timeout is a CLI flag in seconds. The TimeSpan overload limits the process itself.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace CommandBuilder_
{
  [TestTag("Core")]
  public class CommandBuilder_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<CommandBuilder_Given_>();

    public static async Task ExecutableBuilders_Should_ShareExecution()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("echo", "hello").Returns("hello");
      CommandMock.Setup("dotnet", "clean").Returns("clean");
      CommandMock.Setup("gh", "run", "list").Returns("runs");
      CommandMock.Setup("fzf").Returns("selection");

      (await CaptureAsync(Shell.Builder("echo").WithArguments("hello"))).ShouldBe("hello");
      (await CaptureAsync(DotNet.Clean())).ShouldBe("clean");
      (await CaptureAsync(Gh.Run().List())).ShouldBe("runs");
      (await CaptureAsync(Fzf.Builder())).ShouldBe("selection");
    }

    private static async Task<string> CaptureAsync<TBuilder>(CommandBuilder<TBuilder> commandBuilder)
      where TBuilder : CommandBuilder<TBuilder>
    {
      CommandOutput commandOutput = await commandBuilder.WithZeroExitCodeValidation().CaptureAsync();
      return commandOutput.Stdout;
    }

    public static async Task GroupInput_Should_BeCopiedWhenChoosingAVerb()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("dotnet", "tool", "restore").Returns("ok");
      DotNetToolBuilder dotNetToolBuilder = DotNet.Tool().WithStandardInput("initial");
      DotNetToolRestoreBuilder dotNetToolRestoreBuilder = dotNetToolBuilder.Restore();
      dotNetToolBuilder.WithStandardInput("changed");

      await dotNetToolRestoreBuilder.CaptureAsync();
      CommandMock.GetConfiguredStandardInput("dotnet", "tool", "restore").ShouldBe("initial");
    }

    public static async Task NuGetPush_Should_KeepBothTimeouts()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("dotnet", "nuget", "push", "test.nupkg", "--timeout", "45")
        .Delays(TimeSpan.FromSeconds(5)).Returns("late");
      CommandOutput commandOutput = await DotNet.NuGet().Push("test.nupkg")
        .WithTimeout(45)
        .WithTimeout(TimeSpan.FromMilliseconds(100))
        .WithTimeoutGracePeriod(TimeSpan.Zero)
        .CaptureAsync();

      commandOutput.TimedOut.ShouldBeTrue();
    }

    public static async Task Fzf_Should_AppendItemsToConfiguredInput()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("fzf").Returns("second");
      FzfSelection fzfSelection = await Fzf.Builder().FromInput("discarded")
        .WithStandardInput("first\n").FromInput("second").SelectAsync();

      fzfSelection.FzfSelectionStatus.ShouldBe(FzfSelectionStatus.Selected);
      CommandMock.GetConfiguredStandardInput("fzf").ShouldBe("first\nsecond\n");
    }
  }
}
