#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for ShellBuilder.PassthroughAsync() - validates interactive passthrough execution
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// PassthroughAsync sends stdout and stderr to the console.
// Configured standard input is kept; console stdin is used only when none was configured.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ShellBuilder_
{
  [TestTag("Core")]
  public class PassthroughAsync_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<PassthroughAsync_Given_>();

    public static async Task EchoCommand_Should_ReturnZeroExitCode()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("Hello from interactive mode")
        .PassthroughAsync();

      commandOutput.ExitCode.ShouldBe(0);
      commandOutput.Stdout.ShouldBeNullOrEmpty();
    }

    public static async Task EmptyCommand_Should_ReportNeverRanFailure()
    {
      CommandResult nullCommandResult = Shell.Builder("").Build();

      CommandOutput execResultCommandOutput = await nullCommandResult.PassthroughAsync();

      execResultCommandOutput.ExitCode.ShouldBe(CommandResult.NeverRanExitCode);
      execResultCommandOutput.Success.ShouldBeFalse();
    }

    public static async Task ConfiguredStandardInput_Should_ReachTheChild()
    {
      string directory = Directory.CreateTempSubdirectory("amuru-passthrough-").FullName;
      string outputPath = Path.Combine(directory, "sorted.txt");
      try
      {
        CommandOutput commandOutput = await Shell.Builder("sort")
          .WithArguments("-o", outputPath)
          .WithStandardInput("b\na\nc\n")
          .PassthroughAsync();

        commandOutput.ExitCode.ShouldBe(0);
        string[] lines = (await File.ReadAllTextAsync(outputPath))
          .Split('\n', StringSplitOptions.RemoveEmptyEntries);
        lines.ShouldBe(["a", "b", "c"]);
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    public static async Task Pipeline_Should_FeedTheUpstreamStage()
    {
      string directory = Directory.CreateTempSubdirectory("amuru-passthrough-pipe-").FullName;
      string outputPath = Path.Combine(directory, "sorted.txt");
      try
      {
        CommandOutput commandOutput = await Shell.Builder("printf")
          .WithArguments("b\na\nc\n")
          .Pipe("sort", "-o", outputPath)
          .PassthroughAsync();

        commandOutput.ExitCode.ShouldBe(0);
        string[] lines = (await File.ReadAllTextAsync(outputPath))
          .Split('\n', StringSplitOptions.RemoveEmptyEntries);
        lines.ShouldBe(["a", "b", "c"]);
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    public static async Task EmptyStandardInput_Should_SendImmediateEof()
    {
      string directory = Directory.CreateTempSubdirectory("amuru-passthrough-empty-").FullName;
      string outputPath = Path.Combine(directory, "sorted.txt");
      try
      {
        CommandOutput commandOutput = await Shell.Builder("sort")
          .WithArguments("-o", outputPath)
          .WithStandardInput("")
          .PassthroughAsync();

        commandOutput.ExitCode.ShouldBe(0);
        string written = await File.ReadAllTextAsync(outputPath);
        written.ShouldBeEmpty();
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }
  }
}
