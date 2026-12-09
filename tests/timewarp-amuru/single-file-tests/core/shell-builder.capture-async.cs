#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for ShellBuilder fluent API - validates command execution and output capture
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// - Namespace = SUT (ShellBuilder_)
// - Class = Action + Given (CaptureAsync_Given_)
// - Method = Given condition + Should + Result (EchoCommand_Should_CaptureStdout)
// Full test name: ShellBuilder_.CaptureAsync_Given_.EchoCommand_Should_CaptureStdout
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ShellBuilder_
{
  [TestTag("Core")]
  public class CaptureAsync_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<CaptureAsync_Given_>();

    public static async Task EchoCommand_Should_CaptureStdout()
    {
      CommandOutput commandOutput = await Shell.Builder("echo").WithArguments("Hello World").CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("Hello World");
    }

    public static async Task MultipleArgs_Should_PassAllArgs()
    {
      CommandOutput commandOutput = await Shell.Builder("echo").WithArguments("arg1", "arg2", "arg3").CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("arg1 arg2 arg3");
    }

    public static async Task SuccessfulCommand_Should_SetSuccessTrue()
    {
      CommandOutput commandOutput = await Shell.Builder("echo").WithArguments("test").CaptureAsync();

      commandOutput.Success.ShouldBeTrue();
    }

    public static async Task DateCommand_Should_ReturnOutput()
    {
      CommandOutput commandOutput = await Shell.Builder("date").CaptureAsync();

      commandOutput.Stdout.Trim().ShouldNotBeNullOrEmpty();
    }

    public static async Task EnvironmentVariable_Should_SetEnvVar()
    {
      CommandOutput commandOutput = await Shell.Builder("printenv")
        .WithEnvironmentVariable("TEST_VAR", "test_value")
        .WithArguments("TEST_VAR")
        .CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("test_value");
    }

    public static async Task WorkingDirectory_Should_ChangeDirectory()
    {
      string tempDir = Path.GetTempPath();
      CommandOutput commandOutput = await Shell.Builder("pwd")
        .WithWorkingDirectory(tempDir)
        .CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe(tempDir.TrimEnd('/'));
    }

    public static async Task FluentChaining_Should_CombineOptions()
    {
      CommandOutput commandOutput = await Shell.Builder("bash")
        .WithArguments("-c", "echo $TEST1 $TEST2")
        .WithEnvironmentVariable("TEST1", "Hello")
        .WithEnvironmentVariable("TEST2", "World")
        .WithNoValidation()
        .CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("Hello World");
    }

    public static async Task StandardInput_Should_PassToCommand()
    {
      CommandOutput commandOutput = await Shell.Builder("grep")
        .WithArguments("World")
        .WithStandardInput("Hello World\nGoodbye Moon\nHello Universe")
        .CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("Hello World");
    }

    public static async Task StandardInputLines_Should_CountCorrectly()
    {
      CommandOutput commandOutput = await Shell.Builder("wc")
        .WithArguments("-l")
        .WithStandardInput("Line 1\nLine 2\nLine 3\nLine 4\nLine 5\n")
        .CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("5");
    }

    public static async Task EmptyStandardInput_Should_ReturnEmpty()
    {
      CommandOutput commandOutput = await Shell.Builder("cat")
        .WithStandardInput("")
        .CaptureAsync();

      commandOutput.Stdout.Length.ShouldBe(0);
    }

    public static async Task PrintfOutput_Should_SplitIntoLines()
    {
      CommandOutput commandOutput = await Shell.Builder("printf")
        .WithArguments("line1\\nline2\\nline3")
        .CaptureAsync();
      string[] lines = commandOutput.GetLines();

      lines.Length.ShouldBe(3);
      lines[0].ShouldBe("line1");
      lines[1].ShouldBe("line2");
      lines[2].ShouldBe("line3");
    }

    public static async Task SleepCommand_Should_CaptureRunTime()
    {
      CommandOutput commandOutput = await Shell.Builder("sleep")
        .WithArguments("0.1")
        .CaptureAsync();

      commandOutput.ExitCode.ShouldBe(0);
      commandOutput.RunTime.TotalMilliseconds.ShouldBeGreaterThan(50);
    }
  }
}
