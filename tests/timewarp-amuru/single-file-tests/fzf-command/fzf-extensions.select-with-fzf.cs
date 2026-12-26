#!/usr/bin/env -S dotnet --

#region Purpose
// Tests that SelectWithFzf forwards configured fzf options to the fzf process.
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// A stand-in fzf executable prints its argv. ToCommandString cannot see this:
// the old ExtractFzfArguments stub still built a command string of plain "fzf".
// - FilterOption_Should_FilterRealFzfMatches: ConfiguredOptions_Should_ReachTheFzfProcess covers option
//   pass-through on machines that do not have the fzf binary.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace FzfExtensions_
{
  [TestTag("FzfCommand")]
  public class SelectWithFzf_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<SelectWithFzf_Given_>();

    public static async Task ConfiguredOptions_Should_ReachTheFzfProcess()
    {
      string mockFzfPath = await CreateArgumentEchoMock();

      try
      {
        CliConfiguration.SetCommandPath("fzf", mockFzfPath);

        CommandOutput commandOutput = await Shell.Builder("printf")
          .WithArguments("%s", "alpha\nbeta\nalpine\n")
          .Build()
          .SelectWithFzf(fzfBuilder => fzfBuilder.WithArgument("--multi").WithHeight(20).WithPrompt("Select output: "))
          .CaptureAsync();

        commandOutput.Success.ShouldBeTrue(commandOutput.Stderr);
        string[] lines = commandOutput.GetLines();
        lines.ShouldContain("--multi");
        lines.ShouldContain("--height=20");
        lines.ShouldContain("--prompt=Select output: ");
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

    public static async Task FilterOption_Should_FilterRealFzfMatches()
    {
      if (ResolveFzf() is null)
      {
        return;
      }

      try
      {
        CliConfiguration.ClearCommandPath("fzf");

        CommandOutput commandOutput = await Shell.Builder("printf")
          .WithArguments("%s", "alpha\nbeta\nalpine\n")
          .Build()
          .SelectWithFzf(fzfBuilder => fzfBuilder.WithArguments("--filter=alp", "--print-query").WithHeight(20))
          .CaptureAsync();

        commandOutput.Success.ShouldBeTrue(commandOutput.Stderr);
        string[] lines = commandOutput.GetLines();
        lines[0].ShouldBe("alp");
        lines.ShouldContain("alpha");
        lines.ShouldContain("alpine");
        lines.ShouldNotContain("beta");
      }
      finally
      {
        CliConfiguration.Reset();
      }
    }

    private static string? ResolveFzf()
    {
      string pathVariable = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
      foreach (string directory in pathVariable.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
      {
        string candidate = Path.Combine(directory, OperatingSystem.IsWindows() ? "fzf.exe" : "fzf");
        if (File.Exists(candidate))
        {
          return candidate;
        }
      }

      return null;
    }

    public static async Task CommandOptions_Should_ReachTheFzfStage()
    {
      string root = Directory.CreateTempSubdirectory("fzf-select-options-").FullName;
      string mockFzfPath = await CreateStageProbeMock();
      try
      {
        CliConfiguration.SetCommandPath("fzf", mockFzfPath);

        CommandOutput commandOutput = await Shell.Builder("printf")
          .WithArguments("%s", "alpha\n")
          .Build()
          .SelectWithFzf(fzfBuilder => fzfBuilder
            .WithWorkingDirectory(root)
            .WithEnvironmentVariable("FZF_STAGE_MARKER", "stage-ok")
            .WithArgument("--multi"))
          .CaptureAsync();

        commandOutput.Success.ShouldBeTrue(commandOutput.Stderr);
        string[] lines = commandOutput.GetLines();
        lines.ShouldContain(root);
        lines.ShouldContain("stage-ok");
        lines.ShouldContain("--multi");
      }
      finally
      {
        CliConfiguration.Reset();
        if (File.Exists(mockFzfPath))
        {
          File.Delete(mockFzfPath);
        }

        if (Directory.Exists(root))
        {
          Directory.Delete(root, recursive: true);
        }
      }
    }

    private static async Task<string> CreateArgumentEchoMock()
    {
      string mockPath = Path.GetTempFileName();
      File.Delete(mockPath);
      mockPath += ".sh";

      const string mockScript = "#!/bin/sh\nprintf '%s\\n' \"$@\"\n";
      await File.WriteAllTextAsync(mockPath, mockScript);

      if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
      {
        await Shell.Builder("chmod")
          .WithArguments("+x", mockPath)
          .RunAsync();
      }

      return mockPath;
    }

    private static async Task<string> CreateStageProbeMock()
    {
      string mockPath = Path.GetTempFileName();
      File.Delete(mockPath);
      mockPath += ".sh";

      const string mockScript = "#!/bin/sh\nprintf '%s\\n' \"$PWD\"\nprintf '%s\\n' \"$FZF_STAGE_MARKER\"\nprintf '%s\\n' \"$@\"\n";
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
