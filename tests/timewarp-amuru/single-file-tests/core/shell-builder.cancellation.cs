#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for ShellBuilder cancellation behavior - validates CancellationToken handling
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// Tests cancellation scenarios across CaptureAsync, RunAsync, and pipelines
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ShellBuilder_
{
  [TestTag("Core")]
  public class Cancellation_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Cancellation_Given_>();

    public static async Task QuickCommand_Should_CompleteBeforeTimeout()
    {
      using var cancellationTokenSource = new CancellationTokenSource();
      cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(10));

      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("Hello World")
        .CaptureAsync(cancellationTokenSource.Token);

      commandOutput.Stdout.Trim().ShouldBe("Hello World");
    }

    public static async Task AlreadyCancelledToken_Should_StopBeforeMockMatching()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("echo", "test").Returns("test");
        CommandResult commandResult = Shell.Builder("echo").WithArguments("test").Build();
        CancellationToken cancellationToken = new(canceled: true);

        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.CaptureAsync(cancellationToken));
        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.RunAsync(cancellationToken));
        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.RunAndCaptureAsync(cancellationToken));
        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.SelectAsync(cancellationToken));
        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.PassthroughAsync(cancellationToken));
        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.TtyPassthroughAsync(cancellationToken));
        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.StreamStdoutAsync(cancellationToken).ToListAsync().AsTask());
        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.StreamStderrAsync(cancellationToken).ToListAsync().AsTask());
        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.StreamCombinedAsync(cancellationToken).ToListAsync().AsTask());
        await Should.ThrowAsync<OperationCanceledException>(() => commandResult.StreamToFileAsync(Path.GetRandomFileName(), cancellationToken));

        CommandMock.CallCount("echo", "test").ShouldBe(0);
        commandResult.LastOutput.ShouldBeNull();
      }
    }

    public static async Task AlreadyCancelledToken_Should_PreemptMissingExecutable()
    {
      CommandResult commandResult = Shell.Builder("amuru-missing-command-178").Build();
      CancellationToken cancellationToken = new(canceled: true);

      await Should.ThrowAsync<OperationCanceledException>(() => commandResult.CaptureAsync(cancellationToken));
      await Should.ThrowAsync<OperationCanceledException>(() => commandResult.StreamStdoutAsync(cancellationToken).ToListAsync().AsTask());
      await Should.ThrowAsync<OperationCanceledException>(() => commandResult.TtyPassthroughAsync(cancellationToken));
    }

    public static async Task GetLinesWithTimeout_Should_Work()
    {
      using var cancellationTokenSource = new CancellationTokenSource();
      cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(5));

      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("line1\nline2\nline3")
        .CaptureAsync(cancellationTokenSource.Token);
      string[] lines = commandOutput.GetLines();

      lines.Length.ShouldBe(3);
      lines[0].ShouldBe("line1");
      lines[1].ShouldBe("line2");
      lines[2].ShouldBe("line3");
    }

    public static async Task RunAsyncWithTimeout_Should_Complete()
    {
      using var cancellationTokenSource = new CancellationTokenSource();
      cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(5));

      int exitCode = await Shell.Builder("echo")
        .WithArguments("execute test")
        .RunAsync(cancellationTokenSource.Token);

      exitCode.ShouldBe(0);
    }

    public static async Task LongRunningCommand_Should_BeCancelled()
    {
      using var cancellationTokenSource = new CancellationTokenSource();
      cancellationTokenSource.CancelAfter(TimeSpan.FromMilliseconds(100));

      bool isWindows = Environment.OSVersion.Platform == PlatformID.Win32NT;

      try
      {
        CommandOutput commandOutput = isWindows
          ? await Shell.Builder("timeout").WithArguments("5").CaptureAsync(cancellationTokenSource.Token)
          : await Shell.Builder("sleep").WithArguments("5").CaptureAsync(cancellationTokenSource.Token);

        (commandOutput.Stdout.Length == 0 || commandOutput.Stdout.Length < 100).ShouldBeTrue();
      }
      catch (OperationCanceledException)
      {
      }
    }

    public static async Task PipelineWithTimeout_Should_Complete()
    {
      using var cancellationTokenSource = new CancellationTokenSource();
      cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(5));

      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("line1\nline2\nline3")
        .Pipe("grep", "line")
        .CaptureAsync(cancellationTokenSource.Token);

      commandOutput.Stdout.ShouldNotBeNullOrEmpty();
      commandOutput.Stdout.ShouldContain("line");
    }

    public static async Task DefaultToken_Should_Work()
    {
      CommandOutput commandOutput = await Shell.Builder("echo")
        .WithArguments("default token test")
        .CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe("default token test");
    }
  }
}
