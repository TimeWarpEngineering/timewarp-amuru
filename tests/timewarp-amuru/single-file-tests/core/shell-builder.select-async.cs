#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for ShellBuilder.SelectAsync() - validates interactive selection via pipeline
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SelectAsync captures stdout while rendering UI to stderr (for tools like fzf)
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ShellBuilder_
{
  [TestTag("Core")]
  public class SelectAsync_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<SelectAsync_Given_>();

    public static async Task MissingExecutable_Should_RecordNeverRanAndReturnEmpty()
    {
      CommandResult commandResult = Shell.Builder("amuru-missing-selector-178").Build();

      string selection = await commandResult.SelectAsync();

      selection.ShouldBe(string.Empty);
      CommandOutput commandOutput = commandResult.LastOutput.ShouldNotBeNull();
      commandOutput.NotFound.ShouldBeTrue();
      commandOutput.Stderr.ShouldContain("amuru-missing-selector-178");
      commandOutput.ExitCode.ShouldBe(CommandResult.NeverRanExitCode);
    }

    public static async Task MissingExecutableWithStrictValidation_Should_Throw()
    {
      await Should.ThrowAsync<System.ComponentModel.Win32Exception>(() =>
        Shell.Builder("amuru-missing-selector-178").WithZeroExitCodeValidation().SelectAsync());
    }

    public static async Task PipelineWithMockFzf_Should_ReturnFirstLine()
    {
      string mockFzfPath = await CreateMockFzf();

      try
      {
        CliConfiguration.SetCommandPath("fzf", mockFzfPath);

        string result = await Shell.Builder("echo")
          .WithArguments("red\ngreen\nblue")
          .Pipe("fzf", "--prompt", "Select color: ")
          .SelectAsync();

        result.ShouldBe("red");
      }
      finally
      {
        CliConfiguration.Reset();
        File.Delete(mockFzfPath);
      }
    }

    public static async Task EmptyCommand_Should_ReturnEmpty()
    {
      CommandResult nullCommandResult = Shell.Builder("").Build();

      string stringResult = await nullCommandResult.SelectAsync();

      stringResult.ShouldBeNullOrEmpty();
    }

    public static async Task NonZeroExitWithZeroExitCodeValidation_Should_Throw()
    {
      await Should.ThrowAsync<CliWrap.Exceptions.CommandExecutionException>(async () =>
        await Shell.Builder("ls")
          .WithArguments("/nonexistent/path/12345")
          .WithZeroExitCodeValidation()
          .SelectAsync()
      );
    }

    public static async Task NonZeroExitWithoutValidation_Should_ReturnStdout()
    {
      CommandResult commandResult = Shell.Builder("sh")
        .WithArguments("-c", "echo selected; echo broken >&2; exit 2")
        .Build();

      string result = await commandResult.SelectAsync();

      result.ShouldBe("selected");
      CommandOutput commandOutput = commandResult.LastOutput.ShouldNotBeNull();
      commandOutput.Stderr.TrimEnd('\r', '\n').ShouldBe("broken");
      commandOutput.ExitCode.ShouldBe(2);
    }

    private static async Task<string> CreateMockFzf()
    {
      string mockPath = Path.GetTempFileName();
      File.Delete(mockPath);
      mockPath = mockPath + ".sh";

      string mockScript = @"#!/bin/bash
# Mock FZF - just output the first line of input
head -n 1
";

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
