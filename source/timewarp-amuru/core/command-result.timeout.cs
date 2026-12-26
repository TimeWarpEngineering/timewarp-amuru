#region Purpose
// Timeout classification for CommandResult: the grace-period session, the process exit capture, and the timed stream.
#endregion

#region Design
// This file is the timeout half of CommandResult. The line-cap ratchet on command-result.cs cannot grow.
// CliWrap's cancellation exception has no exit code and the process is already disposed, so ProcessExitCapture
// copies the code from the Exited event. TimedOut is the grace-period kill only.
// A zero grace period is that kill when the child is still running. A positive grace period keeps the child's code, including Unix exit 130.
// An exit during that grace moves the forceful deadline to Timeout plus two grace periods. The drain stays bounded.
// An exit before the graceful signal leaves the original deadline. Zero grace does not move it, and that early exit still keeps the child's code.
// A later deadline cancel after either exit reports the captured code with TimedOut false.
// The caller token and an abandoned enumerator still cancel the drain.
// The timed stream cannot use ListenAsync: that event arrives only after ExecuteAsync returns a result.
// It writes each line into a one-slot channel and waits. CliWrap's pipe token cancels a blocked write
// when the run is abandoned or killed, so a slow consumer pushes back on the child instead of buffering the run.
// - ListenDuringTimeoutAsync: One waiting line. Stdout and stderr both write, so the channel is not
//   single-writer.
// - ListenDuringTimeoutAsync: The iterator already threw this failure, or the consumer left before
//   completion.
// - CompleteChannelWhenDoneAsync: ExecuteCliAsync's caller classifies the same task. Completing the channel
//   lets that await run.
// - WaitForExitAfterKillAsync: The process outlived the kill. The caller still reports timeout or
//   cancellation.
// - TryKill: Runs as a cancellation-token callback on a timer thread: must never throw. Covers
//   already-exited processes, Win32/permission failures, and AggregateException from tree kill.
// - TryInterrupt: Windows has no SIGINT for a non-console child. The grace timer still force-kills it.
// - TryInterrupt: Runs as a cancellation-token callback on a timer thread: must never throw.
// - ProcessExitCapture: CliWrap throws after it disposes the process, so the exit code has to be copied
//   while Exited still can read it.
// - Publish: ExitCode throws InvalidOperationException, and ObjectDisposedException derives from it, once
//   CliWrap has disposed the process. The read then times out instead of inventing 124.
// - GraceElapsed: A zero grace period has no cooperative window: the signal and the kill are one deadline.
// - ChildExitedBeforeDeadline: The direct child exited before the forceful deadline fired.
// - NoteChildExit: A positive grace period keeps a wall-clock bound after the direct child exits. An exit
//   before the graceful signal leaves the deadline at Timeout plus grace. An exit after that signal moves
//   it to Timeout plus two grace periods. An already-canceled source stays canceled, so a grace-period kill
//   stays a timeout. A zero grace period does not move the deadline. An exit before that signal still
//   records the child. An exit at or after the zero-grace signal stays the kill, because the signal and the
//   deadline are one instant.
// - NoteChildExit: Zero grace has no drain window to extend. Skip CancelAfter and keep the original
//   deadline.
// - NoteChildExit: The exit event can be delivered after the session is disposed.
// - Kill: The libc import stays beside the grace-period kill that sends SIGINT.
#endregion

namespace TimeWarp.Amuru;

public partial class CommandResult
{
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "Disposing the enumerator must not replace the classified failure, and an abandoned stream must not surface the kill."
  )]
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Roslynator",
    "RCS1075",
    Justification = "The second await observes the same failure the iterator already threw, or the kill from an abandoned stream."
  )]
  private async IAsyncEnumerable<CommandEvent> ListenDuringTimeoutAsync(
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    var channel = Channel.CreateBounded<CommandEvent>
    (
      new BoundedChannelOptions(1)
      {
        FullMode = BoundedChannelFullMode.Wait,
        SingleReader = true
      }
    );
    Command teeCommand = StartTeeCommand();
    Command command = teeCommand
      .WithStandardOutputPipe
      (
        PipeTarget.Merge
        (
          teeCommand.StandardOutputPipe,
          PipeTarget.ToDelegate
          (
            async (line, pipeCancellationToken) =>
            {
              await channel.Writer.WriteAsync(new StandardOutputCommandEvent(line), pipeCancellationToken).ConfigureAwait(false);
            },
            Encoding.Default
          )
        )
      )
      .WithStandardErrorPipe
      (
        PipeTarget.Merge
        (
          teeCommand.StandardErrorPipe,
          PipeTarget.ToDelegate
          (
            async (line, pipeCancellationToken) =>
            {
              await channel.Writer.WriteAsync(new StandardErrorCommandEvent(line), pipeCancellationToken).ConfigureAwait(false);
            },
            Encoding.Default
          )
        )
      );

    CancellationTokenSource abandonCancellationTokenSource = new();
    try
    {
      Task<CliExecution> execution = ExecuteCliAsync(command, cancellationToken, abandonCancellationTokenSource.Token);
      Task completing = CompleteChannelWhenDoneAsync(execution, channel.Writer);
      bool finished = false;
      try
      {
        await foreach
        (
          CommandEvent commandEvent in channel.Reader.ReadAllAsync(CancellationToken.None).ConfigureAwait(false)
        )
        {
          yield return commandEvent;
        }

        CliExecution cliExecution = await execution.ConfigureAwait(false);
        finished = true;
        if (cliExecution.TimedOut)
        {
          RememberTimeout(string.Empty, string.Empty, cliExecution.RunTime, throwOnStrictTimeout: true);
          yield break;
        }

        Remember(new CommandOutput(string.Empty, string.Empty, cliExecution.ExitCode) { RunTime = cliExecution.RunTime });
      }
      finally
      {
        if (!finished)
        {
          await abandonCancellationTokenSource.CancelAsync().ConfigureAwait(false);
          try
          {
            await execution.ConfigureAwait(false);
          }
          catch (Exception)
          {
          }
        }

        await completing.ConfigureAwait(false);
      }
    }
    finally
    {
      abandonCancellationTokenSource.Dispose();
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "The channel has to close so the enumerator can classify the same task. The exception stays on that task."
  )]
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Roslynator",
    "RCS1075",
    Justification = "Swallowing here only unblocks the reader. ExecuteCliAsync's caller awaits the same task."
  )]
  private static async Task CompleteChannelWhenDoneAsync(Task execution, ChannelWriter<CommandEvent> channelWriter)
  {
    try
    {
      await execution.ConfigureAwait(false);
    }
    catch (Exception)
    {
    }
    finally
    {
      channelWriter.TryComplete();
    }
  }

  private static async Task WaitForExitAfterKillAsync(Process process)
  {
    TryKill(process);
    using CancellationTokenSource boundCancellationTokenSource = new(TimeSpan.FromSeconds(2));
    try
    {
      await process.WaitForExitAsync(boundCancellationTokenSource.Token).ConfigureAwait(false);
    }
    catch (OperationCanceledException)
    {
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "Cancellation-token callback on a timer thread must never throw."
  )]
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Roslynator",
    "RCS1075",
    Justification = "Swallowing is the contract: the callback must never throw."
  )]
  private static void TryKill(Process process, Action? noteSignal = null)
  {
    try
    {
      if (!process.HasExited)
      {
        noteSignal?.Invoke();
        process.Kill(entireProcessTree: true);
      }
    }
    catch (Exception)
    {
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "Cancellation-token callback on a timer thread must never throw."
  )]
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Roslynator",
    "RCS1075",
    Justification = "Swallowing is the contract: the callback must never throw."
  )]
  private static void TryInterrupt(Process process, Action noteSignal)
  {
    try
    {
      if (process.HasExited)
      {
        return;
      }

      if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
      {
        noteSignal();
        _ = NativeSignals.Kill(process.Id, NativeSignals.Interrupt);
      }
    }
    catch (Exception)
    {
    }
  }

  private sealed class ProcessExitCapture
  {
    private readonly Action? ChildExited;
    private readonly TaskCompletionSource<int> ExitCodeSourceTaskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public ProcessExitCapture(Action? childExited = null)
    {
      ChildExited = childExited;
    }

    public void Attach(Process process)
    {
      process.EnableRaisingEvents = true;
      process.Exited += (_, _) => Publish(process);
      if (process.HasExited)
      {
        Publish(process);
      }
    }

    public async Task<int> ReadExitCodeAsync()
    {
      using CancellationTokenSource waitCancellationTokenSource = new(TimeSpan.FromSeconds(2));
      try
      {
        return await ExitCodeSourceTaskCompletionSource.Task.WaitAsync(waitCancellationTokenSource.Token).ConfigureAwait(false);
      }
      catch (OperationCanceledException)
      {
        throw new InvalidOperationException(
          "The child exited during the timeout grace period, and its exit code was not captured.");
      }
    }

    private void Publish(Process process)
    {
      ChildExited?.Invoke();
      try
      {
        ExitCodeSourceTaskCompletionSource.TrySetResult(process.ExitCode);
      }
      catch (InvalidOperationException)
      {
      }
    }
  }

  private sealed class TimeoutSession : IDisposable
  {
    private readonly CancellationToken CallerTokenCancellationToken;
    private readonly CancellationToken AbandonTokenCancellationToken;
    private readonly CommandTimeout CommandTimeout;
    private readonly CancellationTokenSource? GracefulSourceCancellationTokenSource;
    private readonly CancellationTokenSource? ForcefulDelaySourceCancellationTokenSource;
    private readonly CancellationTokenSource? LinkedForcefulSourceCancellationTokenSource;
    private readonly long StartedTimestamp;
    private int ChildExitedBeforeDeadlineFlag;

    public bool HasTimeout { get; }
    public CancellationToken GracefulTokenCancellationToken { get; }
    public CancellationToken ForcefulTokenCancellationToken { get; }
    public bool CallerCancelled => CallerTokenCancellationToken.IsCancellationRequested;
    public bool Abandoned => AbandonTokenCancellationToken.IsCancellationRequested;

    public bool GracefulSignaled =>
      HasTimeout
      && !CallerTokenCancellationToken.IsCancellationRequested
      && (GracefulSourceCancellationTokenSource?.IsCancellationRequested ?? false);

    public bool GraceElapsed =>
      HasTimeout
      && !CallerTokenCancellationToken.IsCancellationRequested
      && ((ForcefulDelaySourceCancellationTokenSource?.IsCancellationRequested ?? false)
        || (CommandTimeout.Grace == TimeSpan.Zero && GracefulSignaled));

    public bool ChildExitedBeforeDeadline => Volatile.Read(ref ChildExitedBeforeDeadlineFlag) == 1;

    public void NoteChildExit()
    {
      if (ForcefulDelaySourceCancellationTokenSource is not CancellationTokenSource forcefulDelaySourceCancellationTokenSource)
      {
        return;
      }

      try
      {
        if (forcefulDelaySourceCancellationTokenSource.IsCancellationRequested)
        {
          return;
        }

        if (CommandTimeout.Grace <= TimeSpan.Zero)
        {
          if (!GracefulSignaled)
          {
            Volatile.Write(ref ChildExitedBeforeDeadlineFlag, 1);
          }

          return;
        }

        if (GracefulSignaled)
        {
          TimeSpan target = AddGrace(AddGrace(CommandTimeout.Limit, CommandTimeout.Grace), CommandTimeout.Grace);
          TimeSpan elapsed = Stopwatch.GetElapsedTime(StartedTimestamp);
          TimeSpan remaining = target - elapsed;
          if (remaining > TimeSpan.Zero)
          {
            forcefulDelaySourceCancellationTokenSource.CancelAfter(remaining);
          }
        }

        if (!forcefulDelaySourceCancellationTokenSource.IsCancellationRequested)
        {
          Volatile.Write(ref ChildExitedBeforeDeadlineFlag, 1);
        }
      }
      catch (ObjectDisposedException)
      {
      }
    }

    public TimeoutSession(
      CommandTimeout? commandTimeout,
      CancellationToken callerTokenCancellationToken,
      CancellationToken abandonTokenCancellationToken = default)
    {
      CallerTokenCancellationToken = callerTokenCancellationToken;
      AbandonTokenCancellationToken = abandonTokenCancellationToken;
      if (commandTimeout is not CommandTimeout windowCommandTimeout)
      {
        StartedTimestamp = 0;
        GracefulTokenCancellationToken = CancellationToken.None;
        ForcefulTokenCancellationToken = callerTokenCancellationToken;
        return;
      }

      HasTimeout = true;
      CommandTimeout = windowCommandTimeout;
      StartedTimestamp = Stopwatch.GetTimestamp();
      GracefulSourceCancellationTokenSource = new CancellationTokenSource(CommandTimeout.Limit);
      ForcefulDelaySourceCancellationTokenSource = new CancellationTokenSource(AddGrace(CommandTimeout.Limit, CommandTimeout.Grace));
      LinkedForcefulSourceCancellationTokenSource = abandonTokenCancellationToken.CanBeCanceled
        ? CancellationTokenSource.CreateLinkedTokenSource(callerTokenCancellationToken, ForcefulDelaySourceCancellationTokenSource.Token, abandonTokenCancellationToken)
        : CancellationTokenSource.CreateLinkedTokenSource(callerTokenCancellationToken, ForcefulDelaySourceCancellationTokenSource.Token);
      GracefulTokenCancellationToken = GracefulSourceCancellationTokenSource.Token;
      ForcefulTokenCancellationToken = LinkedForcefulSourceCancellationTokenSource.Token;
    }

    public void Dispose()
    {
      LinkedForcefulSourceCancellationTokenSource?.Dispose();
      ForcefulDelaySourceCancellationTokenSource?.Dispose();
      GracefulSourceCancellationTokenSource?.Dispose();
    }

    private static TimeSpan AddGrace(TimeSpan timeout, TimeSpan grace)
    {
      double milliseconds = timeout.TotalMilliseconds + grace.TotalMilliseconds;
      if (milliseconds > int.MaxValue)
      {
        return TimeSpan.FromMilliseconds(int.MaxValue);
      }

      return TimeSpan.FromMilliseconds(milliseconds);
    }
  }

  private static class NativeSignals
  {
    internal const int Interrupt = 2;

    [DllImport("libc", EntryPoint = "kill", SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]
    [System.Runtime.Versioning.SupportedOSPlatform("linux")]
    [System.Runtime.Versioning.SupportedOSPlatform("macos")]
    internal static extern int Kill(int pid, int signal);
  }
}
