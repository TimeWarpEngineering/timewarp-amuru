#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for FzfBuilder.SelectAsync() - validates fzf interactive selection
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// FzfBuilder provides fluent API for fzf command, SelectAsync runs interactive selection
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace FzfBuilder_
{
  [TestTag("FzfCommand")]
  public class SelectAsync_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<SelectAsync_Given_>();

    public static async Task MockFzfWithOptions_Should_ReturnFirstOption()
    {
      string mockFzfPath = await CreateMockFzf();

      try
      {
        CliConfiguration.SetCommandPath("fzf", mockFzfPath);

        FzfSelection fzfSelection = await Fzf.Builder()
          .FromInput("option1", "option2", "option3")
          .WithPrompt("Select: ")
          .SelectAsync();

        fzfSelection.FzfSelectionStatus.ShouldBe(FzfSelectionStatus.Selected);
        fzfSelection.Items.Single().ShouldBe("option1");
      }
      finally
      {
        CliConfiguration.Reset();
        File.Delete(mockFzfPath);
      }
    }

    public static async Task MultipleItems_Should_PreserveOrderAndWhitespace()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("fzf", "--multi", "--header=Pick some", "--style", "full")
          .Returns(" first \nsecond\n");

        FzfSelection fzfSelection = await Fzf.Builder()
          .WithArgument("--multi")
          .WithHeader("Pick some")
          .WithArguments("--style", "full")
          .SelectAsync();

        fzfSelection.FzfSelectionStatus.ShouldBe(FzfSelectionStatus.Selected);
        fzfSelection.Items.ShouldBe([" first ", "second"]);
        fzfSelection.Error.ShouldBeNull();
      }
    }

    public static async Task NonzeroExit_Should_DistinguishMissAbortAndError()
    {
      foreach ((int exitCode, FzfSelectionStatus expectedFzfSelectionStatus) in new[]
      {
        (1, FzfSelectionStatus.NoMatch),
        (130, FzfSelectionStatus.Cancelled),
        (2, FzfSelectionStatus.Failed)
      })
      {
        using (CommandMock.Enable())
        {
          CommandMock.Setup("fzf").Returns("partial", "invalid option", exitCode);
          FzfSelection fzfSelection = await Fzf.Builder().SelectAsync();
          fzfSelection.FzfSelectionStatus.ShouldBe(expectedFzfSelectionStatus);
          fzfSelection.Items.Count.ShouldBe(0);
          fzfSelection.Error.ShouldBe(exitCode == 2 ? "invalid option" : null);
        }
      }
    }

    public static async Task MissingExecutable_Should_ReportStartError()
    {
      string missingPath = await CreateMockFzf();
      try
      {
        CliConfiguration.SetCommandPath("fzf", missingPath);
        File.Delete(missingPath);
        FzfSelection fzfSelection = await Fzf.Builder().SelectAsync();
        fzfSelection.FzfSelectionStatus.ShouldBe(FzfSelectionStatus.Failed);
        fzfSelection.Error.ShouldNotBeNull().ShouldContain(missingPath);
      }
      finally
      {
        CliConfiguration.Reset();
        File.Delete(missingPath);
      }
    }

    private static async Task<string> CreateMockFzf()
    {
      string mockPath = Path.GetTempFileName();
      File.Delete(mockPath);
      mockPath += ".sh";

      const string mockScript = @"#!/bin/bash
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
