#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for CommandOutput.GetLines() - validates line splitting and empty line handling
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// CommandOutput is the result object from CaptureAsync(), GetLines() parses stdout into array
// - InteriorEmptyLines_Should_BePreserved: Interior blank lines are data (e.g. git log block delimiters);
//   only the trailing newline is trimmed so no final empty entry appears.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace CommandOutput_
{
  [TestTag("Core")]
  public class GetLines_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<GetLines_Given_>();

    public static async Task MultilineOutput_Should_ContainAllLines()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("line1\nline2\nline3")
        .CaptureAsync();

      commandOutput.Stdout.ShouldContain("line1");
      commandOutput.Stdout.ShouldContain("line2");
      commandOutput.Stdout.ShouldContain("line3");
    }

    public static async Task MultilineOutput_Should_SplitCorrectly()
    {
      CommandOutput commandOutput = await Shell.Builder("printf")
        .WithArguments("line1\nline2\nline3")
        .CaptureAsync();
      string[] lines = commandOutput.GetLines();

      lines.Length.ShouldBe(3);
      lines[0].ShouldBe("line1");
      lines[1].ShouldBe("line2");
      lines[2].ShouldBe("line3");
    }

    public static async Task InteriorEmptyLines_Should_BePreserved()
    {
      CommandOutput commandOutput = await Shell.Builder("printf")
        .WithArguments("line1\n\nline2\n\n")
        .CaptureAsync();
      string[] lines = commandOutput.GetLines();

      lines.Length.ShouldBe(3);
      lines[0].ShouldBe("line1");
      lines[1].ShouldBe("");
      lines[2].ShouldBe("line2");
    }

    public static async Task EmptyOutput_Should_ReturnEmptyArray()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("")
        .CaptureAsync();
      string[] lines = commandOutput.GetLines();

      commandOutput.Stdout.Length.ShouldBeLessThanOrEqualTo(2);
      lines.Length.ShouldBe(0);
    }

    public static async Task LsCommand_Should_ReturnFiles()
    {
      CommandOutput commandOutput = await Shell.Builder("ls")
        .WithArguments("-1")
        .CaptureAsync();
      string[] files = commandOutput.GetLines();

      files.Length.ShouldBeGreaterThan(0);
    }

    public static Task StringConstructor_Should_PreserveInteriorBlankLines()
    {
      CommandOutput commandOutput = new("line1\n\nline2\n", "err1\n\nerr2\n", 0);

      string[] stdoutLines = commandOutput.GetStdoutLines();
      stdoutLines.Length.ShouldBe(3);
      stdoutLines[0].ShouldBe("line1");
      stdoutLines[1].ShouldBe("");
      stdoutLines[2].ShouldBe("line2");

      string[] stderrLines = commandOutput.GetStderrLines();
      stderrLines.Length.ShouldBe(3);
      stderrLines[0].ShouldBe("err1");
      stderrLines[1].ShouldBe("");
      stderrLines[2].ShouldBe("err2");
      return Task.CompletedTask;
    }

    public static Task StringConstructor_Should_PreserveWhitespaceOnlyLines()
    {
      CommandOutput commandOutput = new("line1\n   \nline2", "", 0);
      string[] lines = commandOutput.GetStdoutLines();

      lines.Length.ShouldBe(3);
      lines[0].ShouldBe("line1");
      lines[1].ShouldBe("   ");
      lines[2].ShouldBe("line2");
      return Task.CompletedTask;
    }
  }
}
