#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for FzfBuilder.FromInput() - validates various input source methods
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: FzfBuilder (the builder class)
// Action: FromInput (params and collection overloads)
// Tests verify input sources are configured correctly
// - WorkingDirectoryAndEnvironment_Should_NotAppearInCommand: Note: Working directory and environment
//   variables don't appear in ToCommandString()
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace FzfBuilder_
{
  [TestTag("FzfCommand")]
  public class FromInput_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<FromInput_Given_>();

    public static async Task Items_Should_ProduceBasicCommand()
    {
      string command = Fzf.Builder()
        .FromInput("apple", "banana", "cherry")
        .Build()
        .ToCommandString();

      command.ShouldBe("fzf ", $"Expected 'fzf ', got '{command}'");

      await Task.CompletedTask;
    }

    public static async Task Collection_Should_ProduceBasicCommand()
    {
      var items = new List<string> { "collection1", "collection2", "collection3" };
      string command = Fzf.Builder()
        .FromInput(items)
        .WithPrompt("From collection: ")
        .Build()
        .ToCommandString();

      command.ShouldBe("fzf \"--prompt=From collection: \"", $"Expected 'fzf \"--prompt=From collection: \"', got '{command}'");

      await Task.CompletedTask;
    }

    public static async Task WorkingDirectoryAndEnvironment_Should_NotAppearInCommand()
    {
      string command = Fzf.Builder()
        .WithWorkingDirectory("/tmp")
        .WithEnvironmentVariable("FZF_DEFAULT_OPTS", "--height 40%")
        .FromInput("env1", "env2", "env3")
        .Build()
        .ToCommandString();

      command.ShouldBe("fzf ", $"Expected 'fzf ', got '{command}'");

      await Task.CompletedTask;
    }

    public static async Task EchoFlagItems_Should_StayOnStdin()
    {
      string mockFzfPath = await CreateStdinCatMock();

      try
      {
        CliConfiguration.SetCommandPath("fzf", mockFzfPath);

        FzfSelection fzfSelection = await Fzf.Builder()
          .FromInput("-n", "-e", "-E", "keep")
          .SelectAsync();

        fzfSelection.Items.ShouldBe(["-n", "-e", "-E", "keep"]);
      }
      finally
      {
        CliConfiguration.Reset();
        if (File.Exists(mockFzfPath))
        {
          File.Delete(mockFzfPath);
        }
      }
    }

    private static async Task<string> CreateStdinCatMock()
    {
      string mockPath = Path.GetTempFileName();
      File.Delete(mockPath);
      mockPath += ".sh";

      const string mockScript = "#!/bin/sh\ncat\n";
      await File.WriteAllTextAsync(mockPath, mockScript);

      if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
      {
        await Shell.Builder("chmod")
          .WithArguments("+x", mockPath)
          .RunAsync();
      }

      return mockPath;
    }
  }
}
