#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for per-command timeout on ShellBuilder and CommandResult.
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// The child is python3 so SIGINT hits that process. A nested sleep would swallow the signal.
// Signal-specific cases run on Linux and macOS. Other platforms still assert the exit-124 result.
// Temp directories come from CreateTempSubdirectory, not a hardcoded /tmp path.
// Stream, passthrough, TTY, pipe, select, and run live in shell-builder.with-timeout.modes.cs.
// A timed stream keeps one unread line. A slow consumer must stall the child before the burst finishes.
// A child that exits during grace still yields every line to a slow reader, with the child's code and TimedOut false.
// A descendant that keeps a pipe open lives in shell-builder.with-timeout.descendants.cs.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ShellBuilder_
{
  [TestTag("Core")]
  public class WithTimeout_Given_
  {
    private const string GracefulScript =
      """
      import signal, sys, time
      def handle(signum, frame):
          print("GRACEFUL", flush=True)
          print("GRACEFUL-ERR", file=sys.stderr, flush=True)
          raise SystemExit(0)
      signal.signal(signal.SIGINT, handle)
      while True:
          time.sleep(0.05)
      """;

    private const string IgnoreScript =
      """
      import signal, time
      signal.signal(signal.SIGINT, signal.SIG_IGN)
      while True:
          time.sleep(0.05)
      """;

    private const string ExitSevenScript =
      """
      import signal, time
      def handle(signum, frame):
          raise SystemExit(7)
      signal.signal(signal.SIGINT, handle)
      while True:
          time.sleep(0.05)
      """;

    private const string DefaultDispositionScript =
      """
      import signal, time
      signal.signal(signal.SIGINT, signal.SIG_DFL)
      while True:
          time.sleep(0.05)
      """;

    [ModuleInitializer]
    internal static void Register() => RegisterTests<WithTimeout_Given_>();

    public static async Task NoTimeout_Should_LeaveTimedOutFalse()
    {
      CommandResult commandResult = Shell.Builder("echo").WithArguments("still-here").Build();

      CommandOutput commandOutput = await commandResult.CaptureAsync();

      commandOutput.TimedOut.ShouldBeFalse();
      commandOutput.ExitCode.ShouldBe(0);
      commandOutput.Success.ShouldBeTrue();
      commandOutput.Stdout.Trim().ShouldBe("still-here");
      commandResult.LastOutput.ShouldBeSameAs(commandOutput);
    }

    [Timeout(20000)]
    public static async Task GracefulExitZero_Should_ReportTheChildCode()
    {
      if (!CanDeliverSigInt())
      {
        CommandOutput forcedCommandOutput = await ForceTimeoutOnThisPlatform();
        forcedCommandOutput.TimedOut.ShouldBeTrue();
        forcedCommandOutput.ExitCode.ShouldBe(CommandResult.TimeoutExitCode);
        forcedCommandOutput.Success.ShouldBeFalse();
        return;
      }

      var timeout = TimeSpan.FromSeconds(1);
      var grace = TimeSpan.FromSeconds(3);
      var stopwatch = Stopwatch.StartNew();
      CommandOutput commandOutput = await Python(GracefulScript, timeout, grace).CaptureAsync();
      stopwatch.Stop();

      commandOutput.TimedOut.ShouldBeFalse();
      commandOutput.ExitCode.ShouldBe(0);
      commandOutput.Success.ShouldBeTrue();
      commandOutput.Stdout.ShouldContain("GRACEFUL");
      stopwatch.Elapsed.ShouldBeLessThan(timeout + TimeSpan.FromMilliseconds(1500));
    }

    [Timeout(20000)]
    public static async Task GracefulExitZero_Strict_Should_NotThrow()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      CommandResult commandResult = Python(GracefulScript, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3), strict: true);

      CommandOutput commandOutput = await commandResult.CaptureAsync();

      commandOutput.TimedOut.ShouldBeFalse();
      commandOutput.ExitCode.ShouldBe(0);
      commandOutput.Success.ShouldBeTrue();
      commandResult.LastOutput.ShouldBeSameAs(commandOutput);
    }

    [Timeout(20000)]
    public static async Task GracefulExitSeven_Should_ReportSeven()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      CommandOutput commandOutput = await Python(ExitSevenScript, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3))
        .CaptureAsync();

      commandOutput.TimedOut.ShouldBeFalse();
      commandOutput.ExitCode.ShouldBe(7);
      commandOutput.Success.ShouldBeFalse();
    }

    [Timeout(20000)]
    public static async Task GracefulExitSeven_Strict_Should_ThrowCommandExecutionException()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      CommandResult commandResult = Python(ExitSevenScript, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3), strict: true);

      CliWrap.Exceptions.CommandExecutionException commandExecutionException = await Should.ThrowAsync<CliWrap.Exceptions.CommandExecutionException>(
        async () => await commandResult.CaptureAsync());

      commandExecutionException.ExitCode.ShouldBe(7);
      commandResult.LastOutput.ShouldBeNull();
    }

    [Timeout(20000)]
    public static async Task UnhandledSigInt_Should_ReportExit130()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      CommandOutput commandOutput = await Python(DefaultDispositionScript, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3))
        .CaptureAsync();

      commandOutput.TimedOut.ShouldBeFalse();
      commandOutput.ExitCode.ShouldBe(130);
    }

    [Timeout(20000)]
    public static async Task StrictValidation_Should_ThrowTimeoutException()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      TimeoutException timeoutException = await Should.ThrowAsync<TimeoutException>(async () =>
        await Python(IgnoreScript, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1), strict: true)
          .CaptureAsync());

      timeoutException.Message.ShouldContain("timed out");
      timeoutException.Message.ShouldContain("terminated");
    }

    [Timeout(20000)]
    public static async Task StrictCapture_Should_RecordLastOutputBeforeThrowing()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      CommandResult commandResult = Python(IgnoreScript, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1), strict: true);

      await Should.ThrowAsync<TimeoutException>(async () => await commandResult.CaptureAsync());

      commandResult.LastOutput.ShouldNotBeNull();
      commandResult.LastOutput.TimedOut.ShouldBeTrue();
      commandResult.LastOutput.ExitCode.ShouldBe(CommandResult.TimeoutExitCode);
    }

    [Timeout(20000)]
    public static async Task CallerCancellation_Should_PropagateAndLeaveLastOutputUnset()
    {
      CommandResult commandResult = Python(IgnoreScript, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(1));
      using CancellationTokenSource cancellationTokenSource = new(TimeSpan.FromMilliseconds(300));

      await Should.ThrowAsync<OperationCanceledException>(async () => await commandResult.CaptureAsync(cancellationTokenSource.Token));

      commandResult.LastOutput.ShouldBeNull();
    }

    [Timeout(20000)]
    public static async Task IgnoredSigInt_Should_BeForceKilledAfterGrace()
    {
      if (!CanDeliverSigInt())
      {
        CommandOutput forcedCommandOutput = await ForceTimeoutOnThisPlatform();
        forcedCommandOutput.TimedOut.ShouldBeTrue();
        forcedCommandOutput.ExitCode.ShouldBe(CommandResult.TimeoutExitCode);
        return;
      }

      var timeout = TimeSpan.FromSeconds(1);
      var grace = TimeSpan.FromSeconds(1);
      var stopwatch = Stopwatch.StartNew();
      CommandOutput commandOutput = await Python(IgnoreScript, timeout, grace).CaptureAsync();
      stopwatch.Stop();

      commandOutput.TimedOut.ShouldBeTrue();
      commandOutput.ExitCode.ShouldBe(CommandResult.TimeoutExitCode);
      commandOutput.Stdout.ShouldNotContain("GRACEFUL");
      stopwatch.Elapsed.ShouldBeGreaterThanOrEqualTo(timeout + grace - TimeSpan.FromMilliseconds(400));
      stopwatch.Elapsed.ShouldBeLessThan(timeout + grace + TimeSpan.FromSeconds(4));
    }

    [Timeout(20000)]
    public static async Task StreamStdout_GracefulExit_Should_ReportTheChildCode()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      CommandResult commandResult = Python(GracefulScript, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3));
      List<string> lines = [];
      await foreach (string line in commandResult.StreamStdoutAsync())
      {
        lines.Add(line);
      }

      string.Join('\n', lines).ShouldContain("GRACEFUL");
      commandResult.LastOutput.ShouldNotBeNull();
      commandResult.LastOutput.TimedOut.ShouldBeFalse();
      commandResult.LastOutput.ExitCode.ShouldBe(0);
    }

    [Timeout(20000)]
    public static async Task StreamStderr_GracefulExit_Should_ReportTheChildCode()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      CommandResult commandResult = Python(GracefulScript, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3));
      List<string> lines = [];
      await foreach (string line in commandResult.StreamStderrAsync())
      {
        lines.Add(line);
      }

      string.Join('\n', lines).ShouldContain("GRACEFUL-ERR");
      commandResult.LastOutput.ShouldNotBeNull();
      commandResult.LastOutput.TimedOut.ShouldBeFalse();
      commandResult.LastOutput.ExitCode.ShouldBe(0);
    }

    [Timeout(20000)]
    public static async Task StrictStream_Should_ThrowAfterRecordingLastOutput()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      CommandResult commandResult = Python(
        IgnoreScript,
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(1),
        strict: true);

      await Should.ThrowAsync<TimeoutException>(async () =>
      {
        await foreach (string line in commandResult.StreamStdoutAsync())
        {
          _ = line;
        }
      });

      commandResult.LastOutput.ShouldNotBeNull();
      commandResult.LastOutput.TimedOut.ShouldBeTrue();
    }

    public static async Task StreamWithoutTimeout_Should_RecordExitCode()
    {
      CommandResult commandResult = Shell.Builder("bash").WithArguments("-c", "echo hi; exit 3").Build();
      List<string> lines = [];
      await foreach (string line in commandResult.StreamStdoutAsync())
      {
        lines.Add(line);
      }

      lines.ShouldContain("hi");
      commandResult.LastOutput.ShouldNotBeNull();
      commandResult.LastOutput.ExitCode.ShouldBe(3);
      commandResult.LastOutput.TimedOut.ShouldBeFalse();
    }

    [Timeout(20000)]
    public static async Task StreamStdout_WithTimeout_Should_PushBackOnASlowConsumer()
    {
      string directory = Directory.CreateTempSubdirectory("amuru-stream-backpressure-").FullName;
      try
      {
        string marker = Path.Combine(directory, "done");
        const string script =
          """
          import os, pathlib
          path = pathlib.Path(os.environ["AMURU_MARKER"])
          print("START", flush=True)
          line = "x" * 1024
          for _ in range(4096):
              print(line, flush=True)
          path.write_text("done", encoding="utf-8")
          print("DONE", flush=True)
          """;

        CommandResult commandResult = Shell.Builder("python3")
          .WithArguments("-c", script)
          .WithEnvironmentVariable("AMURU_MARKER", marker)
          .WithTimeout(TimeSpan.FromSeconds(15))
          .WithTimeoutGracePeriod(TimeSpan.FromSeconds(2))
          .Build();

        bool held = false;
        await foreach (string line in commandResult.StreamStdoutAsync())
        {
          if (held)
          {
            continue;
          }

          line.ShouldBe("START");
          held = true;
          await Task.Delay(TimeSpan.FromSeconds(2));
          File.Exists(marker).ShouldBeFalse();
        }

        held.ShouldBeTrue();
        File.Exists(marker).ShouldBeTrue();
        commandResult.LastOutput.ShouldNotBeNull();
        commandResult.LastOutput.ExitCode.ShouldBe(0);
        commandResult.LastOutput.TimedOut.ShouldBeFalse();
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    [Timeout(30000)]
    public static async Task StreamStdout_ChildExitsDuringGrace_Should_KeepEveryLineAndTheChildCode()
    {
      if (!CanDeliverSigInt())
      {
        return;
      }

      const string script =
        """
        import signal, time
        def handle(signum, frame):
            for index in range(40):
                print(f"LINE {index:02d}", flush=True)
            raise SystemExit(0)
        signal.signal(signal.SIGINT, handle)
        while True:
            time.sleep(0.05)
        """;

      var timeout = TimeSpan.FromSeconds(1);
      var grace = TimeSpan.FromSeconds(4);
      CommandResult commandResult = Python(script, timeout, grace);
      List<string> lines = [];
      var stopwatch = Stopwatch.StartNew();
      await foreach (string line in commandResult.StreamStdoutAsync())
      {
        lines.Add(line);
        await Task.Delay(TimeSpan.FromMilliseconds(150));
      }

      stopwatch.Stop();
      lines.Count.ShouldBe(40);
      lines[0].ShouldBe("LINE 00");
      lines[39].ShouldBe("LINE 39");
      stopwatch.Elapsed.ShouldBeGreaterThan(timeout + grace);
      commandResult.LastOutput.ShouldNotBeNull();
      commandResult.LastOutput.ExitCode.ShouldBe(0);
      commandResult.LastOutput.TimedOut.ShouldBeFalse();
    }

    private static bool CanDeliverSigInt() =>
      OperatingSystem.IsLinux() || OperatingSystem.IsMacOS();

    private static CommandResult Python(string script, TimeSpan timeout, TimeSpan grace, bool strict = false)
    {
      ShellBuilder shellBuilder = Shell.Builder("python3")
        .WithArguments("-c", script)
        .WithTimeout(timeout)
        .WithTimeoutGracePeriod(grace);
      if (strict)
      {
        shellBuilder = shellBuilder.WithZeroExitCodeValidation();
      }

      return shellBuilder.Build();
    }

    private static async Task<CommandOutput> ForceTimeoutOnThisPlatform()
    {
      return await Shell.Builder("ping")
        .WithArguments("-n", "30", "127.0.0.1")
        .WithTimeout(TimeSpan.FromSeconds(1))
        .WithTimeoutGracePeriod(TimeSpan.Zero)
        .CaptureAsync();
    }
  }
}
