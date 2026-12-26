#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for ShellBuilder.Pipe() - validates command pipeline chaining
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// Pipe chains commands, passing stdout of one to stdin of next.
// The options overload applies validation, working directory, and environment to the next stage.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ShellBuilder_
{
  [TestTag("Core")]
  public class Pipe_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Pipe_Given_>();

    public static async Task SinglePipe_Should_PassOutputToNextCommand()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("Hello\nWorld\nTest")
        .Build()
        .Pipe("grep", "World")
        .CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("World");
    }

    public static async Task PipelineToCommandString_Should_ReturnLastCommand()
    {
      string command = Shell.Builder("echo")
        .WithArguments("Hello\nWorld\nTest")
        .Build()
        .Pipe("grep", "World")
        .ToCommandString();

      command.ShouldBe("grep World");
    }

    public static async Task MultiplePipes_Should_ChainCorrectly()
    {
      CommandOutput commandOutput = await Shell.Builder("cat")
        .WithStandardInput("apple\nbanana\ncherry\ndate")
        .Pipe("sort")
        .Pipe("head", "-2")
        .CaptureAsync();
      string[] result = commandOutput.GetLines();

      result.Length.ShouldBe(2);
      result[0].ShouldBe("apple");
      result[1].ShouldBe("banana");
    }

    public static async Task MultiStagePipe_Should_CountLines()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("line1\nline2\nline3\nline4")
        .Pipe("grep", "line")
        .Pipe("wc", "-l")
        .CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("4");
    }

    public static async Task PipeWithGetLines_Should_FilterCorrectly()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("apple\nbanana\ncherry")
        .Pipe("grep", "a")
        .CaptureAsync();
      string[] lines = commandOutput.GetLines();

      lines.Length.ShouldBe(2);
      lines[0].ShouldBe("apple");
      lines[1].ShouldBe("banana");
    }

    public static async Task PipeWithRunAsync_Should_NotThrow()
    {
      await Shell.Builder("echo")
        .WithArguments("test")
        .Pipe("grep", "test")
        .RunAsync();

      true.ShouldBeTrue();
    }

    public static async Task FirstCommandMissing_Should_ReportNotFound()
    {
      CommandOutput commandOutput = await Shell.Builder("nonexistentcommand12345")
        .WithNoValidation()
        .Pipe("grep", "anything")
        .CaptureAsync();

      commandOutput.NotFound.ShouldBeTrue();
      commandOutput.Stderr.ShouldContain("nonexistentcommand12345");
    }

    public static async Task SecondCommandMissing_Should_ReportNotFound()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("test")
        .WithNoValidation()
        .Pipe("nonexistentcommand12345")
        .CaptureAsync();

      commandOutput.NotFound.ShouldBeTrue();
      commandOutput.Stderr.ShouldContain("nonexistentcommand12345");
    }

    public static async Task FindAndFilter_Should_ReturnCsFiles()
    {
      CommandOutput commandOutput = await Shell.Builder("find")
        .WithArguments(".", "-name", "*.cs", "-type", "f")
        .Pipe("head", "-5")
        .CaptureAsync();
      string[] files = commandOutput.GetLines();

      files.Length.ShouldBeLessThanOrEqualTo(5);
      files.All(f => f.EndsWith(".cs", StringComparison.Ordinal)).ShouldBeTrue();
    }

    public static async Task ComplexFourStagePipe_Should_CountCorrectly()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("The quick brown fox jumps over the lazy dog")
        .Pipe("tr", " ", "\n")
        .Pipe("grep", "o")
        .Pipe("wc", "-l")
        .CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("4");
    }

    public static async Task PipeWithNoArguments_Should_Work()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("zebra\napple\nbanana")
        .Build()
        .Pipe("sort")
        .CaptureAsync();
      string[] lines = commandOutput.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);

      lines.Length.ShouldBe(3);
      lines[0].Trim().ShouldBe("apple");
    }

    public static async Task DownstreamZeroExitCodeValidation_Should_Throw()
    {
      CommandOptions commandOptions = new CommandOptions().WithZeroExitCodeValidation();
      await Should.ThrowAsync<Exception>
      (
        async () =>
          await Shell.Builder("echo")
            .WithArguments("test")
            .Build()
            .Pipe("sh", commandOptions, "-c", "exit 7")
            .CaptureAsync()
      );
    }

    public static async Task DownstreamWithoutValidation_Should_ReportExitCode()
    {
      CommandOptions commandOptions = new CommandOptions().WithNoValidation();
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("test")
        .Build()
        .Pipe("sh", commandOptions, "-c", "exit 7")
        .CaptureAsync();

      commandOutput.Success.ShouldBeFalse();
      commandOutput.ExitCode.ShouldBe(7);
    }

    public static async Task DownstreamOptions_Should_ApplyWorkingDirectoryAndEnvironment()
    {
      string directory = Directory.CreateTempSubdirectory("amuru-pipe-options-").FullName;
      try
      {
        CommandOptions commandOptions = new CommandOptions()
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("PIPE_STAGE", "from-options");

        CommandOutput commandOutput = await Shell.Builder("echo")
          .WithArguments("x")
          .Build()
          .Pipe("sh", commandOptions, "-c", "printf '%s\\n%s' \"$PWD\" \"$PIPE_STAGE\"")
          .CaptureAsync();

        commandOutput.ExitCode.ShouldBe(0);
        string[] lines = commandOutput.GetLines();
        lines[0].ShouldBe(directory);
        lines[1].ShouldBe("from-options");
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }
  }
}
