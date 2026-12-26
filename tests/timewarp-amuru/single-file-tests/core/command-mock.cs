#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for CommandMock - validates mocking command execution for testing
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// CommandMock allows mocking command responses without executing real commands.
// Matched calls record configured standard input the same way the real path receives it.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace CommandMock_
{
  [TestTag("Core")]
  public class Enable_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Enable_Given_>();

    public static async Task ProgramNotFound_Should_MatchMissingExecutable()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("missing-tool").ProgramNotFound();
        CommandResult commandResult = Shell.Builder("missing-tool").Build();
        CommandOutput commandOutput = await commandResult.CaptureAsync();

        commandResult.LastOutput.ShouldBeSameAs(commandOutput);
        commandOutput.NotFound.ShouldBeTrue();
        commandOutput.Success.ShouldBeFalse();
        commandOutput.TimedOut.ShouldBeFalse();
        commandOutput.ExitCode.ShouldBe(CommandResult.NeverRanExitCode);
        commandOutput.Stdout.ShouldBeEmpty();
        commandOutput.Stderr.ShouldContain("missing-tool");
      }
    }

    public static async Task StrictProgramNotFound_Should_ThrowExceptForTty()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("missing-tool").ProgramNotFound();
        CommandResult commandResult = Shell.Builder("missing-tool").WithZeroExitCodeValidation().Build();

        await Should.ThrowAsync<System.ComponentModel.Win32Exception>(() => commandResult.CaptureAsync());
        CommandOutput commandOutput = await commandResult.TtyPassthroughAsync();
        commandOutput.NotFound.ShouldBeTrue();
        commandOutput.ExitCode.ShouldBe(CommandResult.NeverRanExitCode);
        commandOutput.Stderr.ShouldContain("missing-tool");
      }
    }

    public static async Task StrictNonZeroExit_Should_ThrowExceptForTty()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "status").ReturnsError("denied", 7);
        CommandResult commandResult = Shell.Builder("git").WithArguments("status").WithZeroExitCodeValidation().Build();

        CliWrap.Exceptions.CommandExecutionException commandExecutionException =
          await Should.ThrowAsync<CliWrap.Exceptions.CommandExecutionException>(() => commandResult.CaptureAsync());

        commandExecutionException.ExitCode.ShouldBe(7);
        commandResult.LastOutput.ShouldBeNull();
        CommandOutput commandOutput = await commandResult.TtyPassthroughAsync();
        commandOutput.ExitCode.ShouldBe(7);
      }
    }

    public static async Task BasicSetup_Should_ReturnMockedOutput()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "status")
          .Returns("On branch main\nnothing to commit", "");

        CommandOutput commandOutput = await Shell.Builder("git")
          .WithArguments("status")
          .CaptureAsync();

        commandOutput.Stdout.ShouldContain("On branch main");
        CommandMock.VerifyCalled("git", "status");
      }
    }

    public static async Task ErrorSetup_Should_ReturnErrorResponse()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "push")
          .ReturnsError("remote: Permission denied", 128);

        CommandOutput commandOutput = await Shell.Builder("git")
          .WithArguments("push")
          .WithNoValidation()
          .CaptureAsync();

        commandOutput.Stderr.ShouldContain("Permission denied");
        commandOutput.ExitCode.ShouldBe(128);
      }
    }

    public static async Task ArgumentWithSpaces_Should_Match()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "commit", "-m", "my commit message")
          .Returns("[main abc1234] my commit message");

        CommandOutput commandOutput = await Shell.Builder("git")
          .WithArguments("commit", "-m", "my commit message")
          .CaptureAsync();

        commandOutput.Stdout.ShouldContain("abc1234");
        CommandMock.VerifyCalled("git", "commit", "-m", "my commit message");
      }
    }

    public static async Task ArgumentWithPipeChar_Should_NotCollideWithSplitArguments()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("echo", "a|b").Returns("piped-arg");
        CommandMock.Setup("echo", "a", "b").Returns("two-args");

        CommandOutput commandOutput = await Shell.Builder("echo")
          .WithArguments("a|b")
          .CaptureAsync();

        commandOutput.Stdout.Trim().ShouldBe("piped-arg");
      }
    }

    public static async Task StrictMode_Should_ThrowOnUnmockedCommand()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "status").Returns("clean");

        InvalidOperationException invalidOperationException = await Should.ThrowAsync<InvalidOperationException>(async () =>
          await Shell.Builder("git").WithArguments("push").CaptureAsync()
        );

        invalidOperationException.Message.ShouldContain("strict mode");
      }
    }

    public static async Task LooseMode_Should_AllowUnmockedCommand()
    {
      using (CommandMock.Enable(MockBehavior.Loose))
      {
        CommandMock.Setup("git", "status").Returns("clean");

        CommandOutput commandOutput = await Shell.Builder("echo")
          .WithArguments("real execution")
          .CaptureAsync();

        commandOutput.Stdout.ShouldContain("real execution");
      }
    }

    public static async Task StreamStdout_Should_ReturnMockedLines()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "log", "--oneline")
          .Returns("abc1234 first\ndef5678 second");

        List<string> lines = [];
        await foreach (string line in Shell.Builder("git").WithArguments("log", "--oneline").Build().StreamStdoutAsync())
        {
          lines.Add(line);
        }

        lines.Count.ShouldBe(2);
        lines[0].ShouldContain("abc1234");
      }
    }

    public static async Task StreamStdout_Should_PreserveInteriorBlankLines()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "log")
          .Returns("line1\n\nline2");

        List<string> lines = [];
        await foreach (string line in Shell.Builder("git").WithArguments("log").Build().StreamStdoutAsync())
        {
          lines.Add(line);
        }

        lines.Count.ShouldBe(3);
        lines[0].ShouldBe("line1");
        lines[1].ShouldBe("");
        lines[2].ShouldBe("line2");
      }
    }

    public static async Task CaptureAsync_Should_PreserveInteriorBlankLines()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "log")
          .Returns("line1\n\nline2");

        CommandOutput commandOutput = await Shell.Builder("git")
          .WithArguments("log")
          .CaptureAsync();
        string[] lines = commandOutput.GetLines();

        lines.Length.ShouldBe(3);
        lines[0].ShouldBe("line1");
        lines[1].ShouldBe("");
        lines[2].ShouldBe("line2");
      }
    }

    public static async Task DelaysOnly_Should_RegisterSetup()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("sleep", "1").Delays(TimeSpan.FromMilliseconds(10));

        CommandOutput commandOutput = await Shell.Builder("sleep")
          .WithArguments("1")
          .CaptureAsync();

        commandOutput.Success.ShouldBeTrue();
        CommandMock.VerifyCalled("sleep", "1");
      }
    }

    public static async Task MultipleScopes_Should_BeIsolated()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("echo", "test1")
          .Returns("mocked1");

        CommandOutput result1CommandOutput = await Shell.Builder("echo")
          .WithArguments("test1")
          .CaptureAsync();

        result1CommandOutput.Stdout.Trim().ShouldBe("mocked1");
      }

      using (CommandMock.Enable())
      {
        CommandMock.Setup("echo", "test2")
          .Returns("mocked2");

        CommandOutput result2CommandOutput = await Shell.Builder("echo")
          .WithArguments("test2")
          .CaptureAsync();

        result2CommandOutput.Stdout.Trim().ShouldBe("mocked2");

        CommandMock.CallCount("echo", "test1").ShouldBe(0);
      }
    }

    public static async Task LooseMode_PipedCommand_Should_NotMatchLastStageSetup()
    {
      using (CommandMock.Enable(MockBehavior.Loose))
      {
        CommandMock.Setup("grep", "World").Returns("MOCKED");

        CommandOutput commandOutput = await Shell.Builder("echo")
          .WithArguments("Hello\nWorld\nTest")
          .Build()
          .Pipe("grep", "World")
          .CaptureAsync();

        commandOutput.Stdout.Trim().ShouldBe("World");
      }
    }

    public static async Task StrictMode_PipedCommand_Should_ThrowPipeSpecificMessage()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("grep", "World").Returns("MOCKED");

        InvalidOperationException invalidOperationException = await Should.ThrowAsync<InvalidOperationException>(async () =>
          await Shell.Builder("echo")
            .WithArguments("Hello\nWorld\nTest")
            .Build()
            .Pipe("grep", "World")
            .CaptureAsync()
        );

        invalidOperationException.Message.ShouldContain("Pipe compositions bypass mock matching");
        invalidOperationException.Message.ShouldNotContain("MOCKED");
      }
    }

    public static async Task DisposedFromOtherContext_Should_IgnoreLeftoverAsyncLocal()
    {
      IDisposable scopeDisposable = CommandMock.Enable();
      try
      {
        CommandMock.Setup("echo", "hello").Returns("MOCKED");

        await Task.Run(() => scopeDisposable.Dispose());

        Should.Throw<InvalidOperationException>(() => CommandMock.Setup("echo", "hello"))
          .Message.ShouldContain("not enabled");

        CommandOutput realOutputCommandOutput = await Shell.Builder("echo")
          .WithArguments("hello")
          .CaptureAsync();
        realOutputCommandOutput.Stdout.Trim().ShouldBe("hello");

        using (CommandMock.Enable())
        {
          CommandMock.Setup("echo", "hello").Returns("after-reenable");

          CommandOutput mockedCommandOutput = await Shell.Builder("echo")
            .WithArguments("hello")
            .CaptureAsync();

          mockedCommandOutput.Stdout.Trim().ShouldBe("after-reenable");
        }
      }
      finally
      {
        scopeDisposable.Dispose();
      }
    }

    public static async Task PathOverride_Should_MatchLogicalExecutableName()
    {
      string overridePath = await CreateExecutableTempFile();
      try
      {
        CliConfiguration.SetCommandPath("git", overridePath);

        using (CommandMock.Enable())
        {
          CommandMock.Setup("git", "status").Returns("On branch main");

          CommandOutput commandOutput = await Shell.Builder("git")
            .WithArguments("status")
            .CaptureAsync();

          commandOutput.Stdout.Trim().ShouldBe("On branch main");
          CommandMock.VerifyCalled("git", "status");
        }
      }
      finally
      {
        CliConfiguration.ClearCommandPath("git");
        if (File.Exists(overridePath))
        {
          File.Delete(overridePath);
        }
      }
    }

    public static async Task PassthroughConfiguredStdin_Should_RecordTheSameInput()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("sort").Returns("sorted");

        CommandOutput commandOutput = await Shell.Builder("sort")
          .WithStandardInput("b\na\n")
          .PassthroughAsync();

        commandOutput.ExitCode.ShouldBe(0);
        CommandMock.GetConfiguredStandardInput("sort").ShouldBe("b\na\n");
      }
    }

    public static async Task PassthroughEmptyStdin_Should_RecordImmediateEof()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("sort").Returns("");

        await Shell.Builder("sort")
          .WithStandardInput("")
          .PassthroughAsync();

        CommandMock.GetConfiguredStandardInput("sort").ShouldBe(string.Empty);
      }
    }

    public static async Task PassthroughWithoutStdin_Should_RecordNull()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("echo", "hi").Returns("hi");

        await Shell.Builder("echo")
          .WithArguments("hi")
          .PassthroughAsync();

        CommandMock.GetConfiguredStandardInput("echo", "hi").ShouldBeNull();
      }
    }

    public static async Task CaptureConfiguredStdin_Should_RecordTheSameInput()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("cat").Returns("hello");

        await Shell.Builder("cat")
          .WithStandardInput("hello")
          .CaptureAsync();

        CommandMock.GetConfiguredStandardInput("cat").ShouldBe("hello");
      }
    }

    public static async Task TtyConfiguredStdin_Should_ThrowBeforeTheMockRuns()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("echo", "hi").Returns("hi");

        InvalidOperationException invalidOperationException = await Should.ThrowAsync<InvalidOperationException>
        (
          async () =>
            await Shell.Builder("echo")
              .WithArguments("hi")
              .WithStandardInput("data")
              .TtyPassthroughAsync()
        );

        invalidOperationException.Message.ShouldBe(
          "TtyPassthroughAsync requires console stdin; configured standard input cannot be used with a TTY");
        CommandMock.CallCount("echo", "hi").ShouldBe(0);
      }
    }
  }
}
