#region Purpose
// Provides the execution surface over a pre-built command.
// Exposes shell-like run, capture, stream, pipe, selection, and passthrough behaviors from one fluent object.
#endregion

#region Design
// - CommandExtensions builds commands; this class executes them.
// - InternalCommand may be null, representing invalid construction or graceful degradation.
// - NullCommandResult is a shared sentinel to avoid repeated null-instance allocation.
// - Execution modes intentionally separate common scripting cases:
//   * RunAsync: stream to terminal
//   * CaptureAsync: capture silently
//   * RunAndCaptureAsync: stream and capture
//   * PassthroughAsync: interactive stream piping without true TTY
//   * TtyPassthroughAsync: real terminal inheritance for TUI apps
//   * SelectAsync: capture stdout while leaving interactive UI on stderr
// - Configured standard input is a string on the command, including empty (immediate EOF).
//   Null means the caller owns stdin. Capture, run, select, and stream modes pass that string through.
//   PassthroughAsync keeps it and sends stdout and stderr to the console. Console stdin is opened
//   only when no string was configured and the command is not a pipeline (the upstream stage owns
//   stdin there). TtyPassthroughAsync throws InvalidOperationException when a
//   string is configured: redirecting stdin would clear isatty on that stream, and inheriting the
//   console would drop the text with no error. CommandMock records the string on matched calls.
//   The TTY refusal runs before mock matching, so both paths refuse instead of dropping the text.
//   A configured stdin file and the stdout tee follow the same rules; see command-result.standard-streams.cs.
//   TtyPassthroughAsync also throws for Pipe compositions: it starts one process, so the upstream
//   stage would be dropped.
// - CaptureAsync and RunAndCaptureAsync set CommandOutput.RunTime from CliWrap, matching PassthroughAsync and TtyPassthroughAsync. Mocks and Empty stay at zero.
// - SelectAsync lets CommandExecutionException (zero-exit-code validation) and cancellation propagate; only unexpected runtime failures degrade to empty. TtyPassthroughAsync remains the documented validation exemption.
// - Streaming methods use CliWrap event streams for low-buffer processing.
// - Every launch hands the child TRACEPARENT/TRACESTATE from Activity.Current, resolved at start time.
//   See command-result.trace-context.cs. Caller-set values (including null removal) win.
// - Pipe composes commands by building the next stage and using CliWrap's pipe operator.
//   The options overload applies working directory, environment, and validation to that stage.
//   Upstream configured stdin stays the pipeline stdin.
// - Mock support applies to ALL execution modes (run, capture, stream, select, passthrough, TTY).
//   Strict mode (the default) throws on unmocked commands so tests can never silently run real processes.
//   Pipe compositions are the exception: they bypass mock matching (use MockBehavior.Loose for pipelines).
//   Piped CommandResults have no mock identity; ResolveMockSetup must not fall back to last-stage CliWrap TargetFilePath.
//   Matched calls record configured standard input (empty included). Null means none was configured.
// - Null commands never throw, preserving shell-like composition, but they report FAILURE:
//   NeverRanExitCode (-1) via ExitCode/Success so a command that never ran is distinguishable from one that succeeded.
// - Timeout is per command, stored with the options snapshot. CliWrap 3.12.0 ExecuteAsync(forceful, graceful)
//   sends SIGINT on the graceful token and kills on the forceful token. The graceful token fires at Timeout;
//   the forceful token fires at Timeout plus TimeoutGracePeriod, or immediately when the caller cancels.
//   A child that exits during a positive grace period keeps its own exit code and TimedOut stays false. That exit moves the forceful deadline to Timeout plus two grace periods, so a slow reader can finish inside that drain. A descendant that still holds a pipe is cut off at the armed deadline with the same code. An exit before the graceful signal leaves Timeout plus one grace period.
//   That includes a child that dies from an unhandled SIGINT: Unix reports 130 (128 + SIGINT), and that is an exit, not a timeout.
//   Only the forceful token, when the child is still running, records TimedOut and exit 124.
//   A zero grace period is that kill when the child is still running. An exit before the signal keeps the child's code, and the deadline stays at Timeout.
//   Zero-exit validation throws TimeoutException for that kill, and CommandExecutionException for any other non-zero code.
//   The caller's own cancellation still propagates as OperationCanceledException and does not set TimedOut.
//   CliWrap's cancellation exception does not carry the exit code and the process is already disposed.
//   The runner reads the code from the process exit event before that exception surfaces.
// - Pipe stages share one window: the pipeline keeps the shorter timeout and that stage's grace period.
//   CliWrap delivers the graceful signal to the last stage. That stage's own exit code is the pipeline result when it exits during grace.
// - TtyPassthroughAsync sends SIGINT itself on Linux and macOS, then kills the tree after the grace period.
//   A child that exits during the grace period keeps its exit code, including 130 for an unhandled SIGINT.
//   Windows non-console children receive no SIGINT, so the grace period ends in the kill.
//   TtyPassthroughAsync still does not throw on timeout or on a non-zero exit; it reports the result.
// - The instance is immutable aside from LastOutput. Execution methods may be called concurrently.
//   Each call returns its own CommandOutput, exit code, or streamed lines.
// - LastOutput is the most recent execution on this instance. It is not meaningful when the same
//   instance executes concurrently: the last writer wins. Prefer the returned CommandOutput.
//   StreamStdoutAsync, StreamStderrAsync, StreamCombinedAsync, and StreamToFileAsync do not return
//   CommandOutput, so LastOutput is their completion record (exit code, timeout, runtime).
//   It is set when an execution produces a result, including a timeout result (set before a strict TimeoutException).
//   It is not updated when the caller cancels, when any other exception escapes (strict non-zero exit
//   CommandExecutionException, mock Throws), or when a stream is abandoned before completion.
// - CaptureAsync and RunAndCaptureAsync retain every line plus the combined strings.
//   StreamStdoutAsync, StreamStderrAsync, and StreamCombinedAsync keep one line at a time. RunAsync and PassthroughAsync do not
//   buffer output. There is no size limit; the limit is process memory.
//   CaptureAsync records arrival order. RunAndCaptureAsync rebuilds OutputLines from separate strings,
//   so those lines are all stdout, then all stderr.
// - Streaming enumerators complete on a grace-period kill under default validation. LastOutput is set before the enumerator ends.
//   A child that exits during the grace period completes the enumerator with that exit code and TimedOut false, including when the drain bound cuts off a descendant that still holds a pipe.
//   Real stream text stays on the enumerator. LastOutput records exit code, timeout, and runtime.
//   The no-timeout path disposes CliWrap's ListenAsync, which awaits the command task again. A caller cancellation
//   stored on that task surfaces from dispose and is swallowed; the loop already propagated it.
//   The timeout path cannot use that event for the exit code: ListenAsync yields ExitedCommandEvent only after
//   ExecuteAsync returns a result, and a graceful cancellation throws instead. It reads the process exit event
//   and keeps one unread line, the same backpressure as ListenAsync.
// - File: Choose methods based on interaction model: - Non-interactive terminal output: RunAsync -
//   Non-interactive data processing: CaptureAsync - Non-interactive logging + capture: RunAndCaptureAsync -
//   Interactive stream-based tools like fzf: PassthroughAsync or SelectAsync - True TTY applications like
//   vim/nano/edit: TtyPassthroughAsync - Large outputs: StreamStdoutAsync / StreamStderrAsync /
//   StreamCombinedAsync
// - File: Most behavior is implemented with CliWrap pipes and event streams. TtyPassthroughAsync is the
//   intentional exception: it uses Process/ProcessStartInfo because true TTY inheritance cannot be
//   expressed through redirected pipes. That raw-process boundary is a core implementation detail, not a
//   preferred public pattern.
// - CommandResult: The instance is immutable aside from LastOutput. Execution methods may be called
//   concurrently. Each call returns its own result. LastOutput is the most recent execution on this
//   instance. It is not meaningful when the same instance executes concurrently. Prefer the returned
//   CommandOutput.
// - MockExecutable: Original executable/arguments as provided at construction, used for mock matching.
//   CliWrap's Arguments property is an escaped string; re-splitting it breaks on arguments containing
//   spaces, so the raw array must be carried through (null for piped compositions).
// - ConfiguredStandardInput: Null: caller owns stdin. A string, including empty, is already attached to the
//   CliWrap command.
// - IsPipeline: True for Pipe compositions: the upstream stage owns stdin of the last stage.
// - ResolveMockSetup: Piped compositions drop MockExecutable. Do not fall back to CliWrap's last-stage
//   identity — Setup("grep", "World") would otherwise match `echo … | grep World`.
// - ListenWithTimeoutAsync: The caller token is already the ListenAsync argument. None avoids linking a
//   second token.
// - ListenWithTimeoutAsync: ListenAsync awaits the command task again while disposing. A caller
//   cancellation stored on that task surfaces here. The loop above already propagated it.
// - PassthroughAsync: This method uses CliWrap's stream piping which does NOT preserve TTY characteristics.
//   For TUI applications like vim, nano, or edit that require a real TTY, use TtyPassthroughAsync instead.
//   Use this method for: - Interactive filter tools like fzf - Simple interactive prompts - Commands that
//   don't check isatty() Use TtyPassthroughAsync for: - Full-screen TUI editors (vim, nano, edit) - SSH
//   sessions with terminal allocation - Applications that call isatty() to verify terminal When standard
//   input was configured (including an empty string, which is immediate EOF), that text is the child's
//   stdin. Stdout and stderr still go to the console. Console stdin is opened only when no standard input
//   was configured. For a Pipe(string, string[]) composition, the upstream stage stays the stdin. Caveat:
//   when stdin comes from the console, a child that exits without draining it can leave a pending console
//   read that swallows the parent's next line of input. Prefer TtyPassthroughAsync (stream inheritance, no
//   pending reads) when the child may ignore stdin.
// - PassthroughAsync: Keep a configured string pipe (including empty) or the upstream pipe stage. Replace
//   stdin only when the caller owns it.
// - TtyPassthroughAsync: Use this method for TUI applications like vim, nano, edit, etc. that require a
//   real terminal (TTY) to function properly. These applications check isatty() and fail when
//   stdin/stdout/stderr are pipes. Note: Output cannot be captured with this method since streams are not
//   redirected. Use PassthroughAsync for non-TUI interactive commands where you want stream access.
//   Configured standard input is refused. Redirecting only stdin would make isatty fail on that stream, and
//   leaving stdin inherited would discard the configured text. Validation options do not apply here: this
//   method never throws on a non-zero exit code (even with WithZeroExitCodeValidation); inspect the
//   returned CommandOutput's ExitCode/Success instead. A child that exits during the grace period keeps its
//   own exit code, and CommandOutput.TimedOut stays false. On Unix an unhandled SIGINT is exit 130 and is
//   that exit, not a timeout. When the grace period elapses the result is CommandOutput.TimedOut and exit
//   TimeoutExitCode, with no exception. On Linux and macOS the child receives SIGINT when the timeout
//   elapses, then a tree kill after the grace period. Windows non-console children receive no SIGINT, so
//   the grace period ends in that kill.
// - TtyPassthroughAsync: CRITICAL: Do NOT redirect any streams - this preserves TTY inheritance
// - TtyPassthroughAsync: Caller variables, then the current span unless the caller set or removed it (start
//   time).
// - TtyPassthroughAsync: The forceful token fired after the grace period. Kill again in case the callback
//   lost the race.
// - SelectAsync: Mock resolution happens outside the graceful-degradation try below so strict-mode
//   violations and configured mock exceptions propagate to the test instead of being swallowed.
// - SelectAsync: Configure command: - stdout is captured (for the result) - stderr goes to console (for
//   interactive UI) - stdin comes from pipeline or was already configured
// - SelectAsync: Cancellation must remain observable so callers can distinguish "user cancelled" from "user
//   selected nothing"
// - SelectAsync: Validation / command-execution failures propagate; only TtyPassthroughAsync is exempt.
// - SelectAsync: Keep startup errors in LastOutput while preserving the empty string on failure.
// - PipeCore: Command creation failures return null command (graceful degradation)
// - StreamToFileAsync: CliWrap pumps stdout and stderr concurrently; two PipeTarget.ToStream targets
//   sharing one FileStream race and corrupt the file (FileStream is not thread-safe). Serialize line writes
//   under a lock instead; interleaving granularity is one line.
#endregion

namespace TimeWarp.Amuru;

public partial class CommandResult
{
  public const int NeverRanExitCode = -1;

  public const int TimeoutExitCode = 124;

  private const string TtyConfiguredStandardInputMessage =
    "TtyPassthroughAsync requires console stdin; configured standard input cannot be used with a TTY";

  private const string TtyPipelineMessage =
    "TtyPassthroughAsync cannot run a pipeline; the upstream stage would be dropped";

  internal static readonly CommandResult NullCommandResult = new(null);

  private Command? InternalCommand { get; }

  private string? MockExecutable { get; }
  private string[]? MockArguments { get; }
  private string? ConfiguredStandardInput { get; }
  private bool IsPipeline { get; }

  private TimeSpan? Timeout { get; }
  private TimeSpan TimeoutGracePeriod { get; }
  private CommandResultValidation CommandResultValidation { get; }

  [TypeStemIdentifier("Shipped public API name")]
  public CommandOutput? LastOutput { get; private set; }

  private Testing.MockSetupData? ResolveMockSetup()
  {
    if (Testing.CommandMock.MockState is not { } mockState || InternalCommand == null)
    {
      return null;
    }

    if (MockExecutable is null)
    {
      if (mockState.MockBehavior == Testing.MockBehavior.Strict)
      {
        throw new InvalidOperationException(
          "CommandMock strict mode: Pipe compositions bypass mock matching. " +
          "Use CommandMock.Enable(MockBehavior.Loose) to run the real pipeline.");
      }

      return null;
    }

    string executable = MockExecutable;
    string[] arguments = MockArguments ?? [];

    if (mockState.TryGetSetup(executable, arguments, out Testing.MockSetupData? mockSetupData) && mockSetupData != null)
    {
      mockState.RecordCall(executable, arguments, StandardInputForMock());
      return mockSetupData;
    }

    if (mockState.MockBehavior == Testing.MockBehavior.Strict)
    {
      string argumentText = arguments.Length > 0 ? " " + string.Join(' ', arguments) : string.Empty;
      throw new InvalidOperationException(
        $"CommandMock strict mode: no setup matches '{executable}{argumentText}'. " +
        "Add a matching CommandMock.Setup(...) or use CommandMock.Enable(MockBehavior.Loose) to allow real execution.");
    }

    return null;
  }

  private static async Task ApplyMockPreludeAsync(Testing.MockSetupData mockSetupData, CancellationToken cancellationToken)
  {
    if (mockSetupData.Delay.HasValue)
    {
      await Task.Delay(mockSetupData.Delay.Value, cancellationToken).ConfigureAwait(false);
    }

    if (mockSetupData.Exception != null)
    {
      throw mockSetupData.Exception;
    }
  }

  private static string[] SplitMockLines(string? text) =>
    CommandOutput.SplitLines(text ?? string.Empty);

  private static TimeSpan? MergeTimeout(TimeSpan? upstream, TimeSpan? stage)
  {
    if (upstream is null)
    {
      return stage;
    }

    if (stage is null)
    {
      return upstream;
    }

    return upstream.Value <= stage.Value ? upstream : stage;
  }

  private static TimeSpan GraceForSharedTimeout(
    TimeSpan? upstreamTimeout,
    TimeSpan upstreamGrace,
    TimeSpan? stageTimeout,
    TimeSpan stageGrace,
    TimeSpan? sharedTimeout)
  {
    if (sharedTimeout is null || upstreamTimeout is null)
    {
      return stageTimeout is null ? upstreamGrace : stageGrace;
    }

    if (stageTimeout is null || upstreamTimeout.Value < stageTimeout.Value)
    {
      return upstreamGrace;
    }

    if (stageTimeout.Value < upstreamTimeout.Value)
    {
      return stageGrace;
    }

    return upstreamGrace <= stageGrace ? upstreamGrace : stageGrace;
  }

  private static CommandResultValidation MergeValidation(
    CommandResultValidation upstreamCommandResultValidation,
    CommandResultValidation? stageCommandResultValidation)
  {
    CommandResultValidation resolvedStageCommandResultValidation = stageCommandResultValidation ?? CommandResultValidation.None;
    if (upstreamCommandResultValidation == CommandResultValidation.ZeroExitCode || resolvedStageCommandResultValidation == CommandResultValidation.ZeroExitCode)
    {
      return CommandResultValidation.ZeroExitCode;
    }

    return CommandResultValidation.None;
  }

  private string DescribeTimeout()
  {
    if (Timeout is TimeSpan timeout)
    {
      string unit = timeout.TotalSeconds == 1 ? "second" : "seconds";
      return $"Command timed out after {timeout.TotalSeconds.ToString("G", CultureInfo.InvariantCulture)} {unit} and was terminated.";
    }

    return "Command timed out and was terminated.";
  }

  private CommandOutput Remember(CommandOutput commandOutput)
  {
    LastOutput = commandOutput;
    return commandOutput;
  }

  private CommandOutput RememberTimeout(string stdout, string stderr, TimeSpan runTime, bool throwOnStrictTimeout)
  {
    return RememberTimeout(
      new CommandOutput(stdout, stderr, TimeoutExitCode) { RunTime = runTime, TimedOut = true },
      throwOnStrictTimeout);
  }

  private CommandOutput RememberTimeout(CommandOutput commandOutput, bool throwOnStrictTimeout)
  {
    LastOutput = commandOutput;
    if (throwOnStrictTimeout && CommandResultValidation == CommandResultValidation.ZeroExitCode)
    {
      throw new TimeoutException(DescribeTimeout());
    }

    return commandOutput;
  }

  private readonly struct CliExecution
  {
    public bool TimedOut { get; init; }
    public int ExitCode { get; init; }
    public TimeSpan RunTime { get; init; }
  }

  private async Task<CliExecution> ExecuteCliAsync(
    Command command,
    CancellationToken cancellationToken,
    CancellationToken abandonTokenCancellationToken = default)
  {
    var stopwatch = Stopwatch.StartNew();
    using var timeoutSession = new TimeoutSession(Timeout, TimeoutGracePeriod, cancellationToken, abandonTokenCancellationToken);
    ProcessExitCapture? processExitCapture = null;
    try
    {
      CliWrap.CommandResult commandResult;
      if (timeoutSession.HasTimeout)
      {
        processExitCapture = new ProcessExitCapture(timeoutSession.NoteChildExit);
        commandResult = await command.ExecuteAsync
        (
          configureProcessStartInfo: null,
          configureProcess: processExitCapture.Attach,
          forcefulCancellationToken: timeoutSession.ForcefulTokenCancellationToken,
          gracefulCancellationToken: timeoutSession.GracefulTokenCancellationToken
        ).ConfigureAwait(false);
      }
      else
      {
        commandResult = await command.ExecuteAsync(cancellationToken).ConfigureAwait(false);
      }

      stopwatch.Stop();
      return new CliExecution
      {
        ExitCode = commandResult.ExitCode,
        RunTime = commandResult.RunTime
      };
    }
    catch (OperationCanceledException operationCanceledException) when (timeoutSession.CallerCancelled)
    {
      throw PropagateCallerCancellation(operationCanceledException, cancellationToken);
    }
    catch (OperationCanceledException) when (timeoutSession.GraceElapsed && !timeoutSession.ChildExitedBeforeDeadline)
    {
      stopwatch.Stop();
      return new CliExecution
      {
        TimedOut = true,
        ExitCode = TimeoutExitCode,
        RunTime = stopwatch.Elapsed
      };
    }
    catch (OperationCanceledException) when (timeoutSession.Abandoned)
    {
      throw;
    }
    catch (OperationCanceledException) when (timeoutSession.GracefulSignaled || timeoutSession.ChildExitedBeforeDeadline)
    {
      stopwatch.Stop();
      if (processExitCapture is null)
      {
        throw new InvalidOperationException(
          "The child exited during the timeout grace period, and its exit code was not captured.");
      }

      int exitCode = await processExitCapture.ReadExitCodeAsync().ConfigureAwait(false);
      ThrowIfStrictNonZero(command, exitCode);
      return new CliExecution
      {
        ExitCode = exitCode,
        RunTime = stopwatch.Elapsed
      };
    }
  }

  private void ThrowIfStrictNonZero(Command command, int exitCode)
  {
    if (CommandResultValidation != CommandResultValidation.ZeroExitCode || exitCode == 0)
    {
      return;
    }

    throw new CliWrap.Exceptions.CommandExecutionException(
      command,
      exitCode,
      "Command execution failed because the underlying process returned a non-zero exit code ("
        + exitCode.ToString(CultureInfo.InvariantCulture)
        + ").");
  }

  private CommandOutput FinishCli(CliExecution cliExecution, string stdout, string stderr, bool throwOnStrictTimeout)
  {
    if (cliExecution.TimedOut)
    {
      return RememberTimeout(stdout, stderr, cliExecution.RunTime, throwOnStrictTimeout);
    }

    return Remember(new CommandOutput(stdout, stderr, cliExecution.ExitCode) { RunTime = cliExecution.RunTime });
  }

  private CommandOutput FinishCli(CliExecution cliExecution, IReadOnlyList<OutputLine> lines, bool throwOnStrictTimeout)
  {
    if (cliExecution.TimedOut)
    {
      return RememberTimeout(new CommandOutput(lines, TimeoutExitCode) { RunTime = cliExecution.RunTime, TimedOut = true }, throwOnStrictTimeout);
    }

    return Remember(new CommandOutput(lines, cliExecution.ExitCode) { RunTime = cliExecution.RunTime });
  }

  private readonly struct MockExecution
  {
    public bool Handled { get; init; }
    public bool TimedOut { get; init; }
    public Testing.MockSetupData? MockSetupData { get; init; }
  }

  private async Task<MockExecution> TryExecuteMockAsync(CancellationToken cancellationToken)
  {
    cancellationToken.ThrowIfCancellationRequested();
    Testing.MockSetupData? mockSetupData = ResolveMockSetup();
    if (mockSetupData is null)
    {
      return default;
    }

    CreateMockTeeFile();

    bool timesOut = mockSetupData.TimesOut
      || (Timeout is TimeSpan timeout && mockSetupData.Delay is TimeSpan delay && delay >= timeout);
    if (timesOut)
    {
      await WaitForMockTimeoutAsync(mockSetupData, cancellationToken).ConfigureAwait(false);
      await WriteMockTeeAsync(mockSetupData).ConfigureAwait(false);
      return new MockExecution
      {
        Handled = true,
        TimedOut = true,
        MockSetupData = mockSetupData
      };
    }

    await ApplyMockPreludeAsync(mockSetupData, cancellationToken).ConfigureAwait(false);
    await WriteMockTeeAsync(mockSetupData).ConfigureAwait(false);
    return new MockExecution
    {
      Handled = true,
      MockSetupData = mockSetupData
    };
  }

  private async Task WaitForMockTimeoutAsync(Testing.MockSetupData mockSetupData, CancellationToken cancellationToken)
  {
    TimeSpan wait = mockSetupData.Delay ?? TimeSpan.Zero;
    if (Timeout is TimeSpan timeout && wait > timeout)
    {
      wait = timeout;
    }

    if (wait <= TimeSpan.Zero)
    {
      return;
    }

    await Task.Delay(wait, cancellationToken).ConfigureAwait(false);
  }

  private CommandOutput CompleteMock(
    Testing.MockSetupData mockSetupData,
    bool timedOut,
    bool validateExitCode,
    bool includeText)
  {
    string stdout = includeText ? mockSetupData.Stdout ?? string.Empty : string.Empty;
    string stderr = includeText ? mockSetupData.Stderr ?? string.Empty : string.Empty;
    if (timedOut)
    {
      return RememberTimeout(stdout, stderr, TimeSpan.Zero, validateExitCode);
    }

    if (validateExitCode && InternalCommand is { } command)
    {
      ThrowIfStrictNonZero(command, mockSetupData.ExitCode);
    }

    return Remember(new CommandOutput(stdout, stderr, mockSetupData.ExitCode));
  }

  private static async Task WriteMockToTerminalAsync(Testing.MockSetupData mockSetupData)
  {
    if (!string.IsNullOrEmpty(mockSetupData.Stdout))
    {
      await TimeWarpTerminal.Default.WriteLineAsync(mockSetupData.Stdout).ConfigureAwait(false);
    }

    if (!string.IsNullOrEmpty(mockSetupData.Stderr))
    {
      await TimeWarpTerminal.Default.WriteErrorLineAsync(mockSetupData.Stderr).ConfigureAwait(false);
    }
  }

  private static OperationCanceledException PropagateCallerCancellation(
    OperationCanceledException operationCanceledException,
    CancellationToken cancellationToken)
  {
    if (operationCanceledException.CancellationToken == cancellationToken)
    {
      return operationCanceledException;
    }

    return new OperationCanceledException(operationCanceledException.Message, operationCanceledException, cancellationToken);
  }

  private async IAsyncEnumerable<CommandEvent> ListenWithTimeoutAsync(
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    if (Timeout is not null)
    {
      await foreach (CommandEvent commandEvent in ListenDuringTimeoutAsync(cancellationToken).ConfigureAwait(false))
      {
        yield return commandEvent;
      }

      yield break;
    }

    var stopwatch = Stopwatch.StartNew();
    IAsyncEnumerable<CommandEvent> eventsAsyncEnumerable = StartTeeCommand().ListenAsync(cancellationToken);

    IAsyncEnumerator<CommandEvent> asyncEnumerator = eventsAsyncEnumerable.GetAsyncEnumerator(CancellationToken.None);
    try
    {
      int exitCode = 0;
      while (true)
      {
        bool moved;
        try
        {
          moved = await asyncEnumerator.MoveNextAsync().ConfigureAwait(false);
        }
        catch (OperationCanceledException operationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
          throw PropagateCallerCancellation(operationCanceledException, cancellationToken);
        }

        if (!moved)
        {
          break;
        }

        if (asyncEnumerator.Current is ExitedCommandEvent exitedCommandEvent)
        {
          exitCode = exitedCommandEvent.ExitCode;
        }

        yield return asyncEnumerator.Current;
      }

      stopwatch.Stop();
      Remember(new CommandOutput(string.Empty, string.Empty, exitCode) { RunTime = stopwatch.Elapsed });
    }
    finally
    {
      try
      {
        await asyncEnumerator.DisposeAsync().ConfigureAwait(false);
      }
      catch (OperationCanceledException)
      {
      }
    }
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      return Remember(CommandOutput.Empty(NeverRanExitCode));
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      await WriteMockToTerminalAsync(mockSetupData).ConfigureAwait(false);
      return CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: true, includeText: false);
    }

    Stream stdOutStream = TimeWarpTerminal.Default.OpenStandardOutput();
    await using System.Runtime.CompilerServices.ConfiguredAsyncDisposable stdOutScopeConfiguredAsyncDisposable = stdOutStream.ConfigureAwait(false);
    Stream stdErrStream = TimeWarpTerminal.Default.OpenStandardError();
    await using System.Runtime.CompilerServices.ConfiguredAsyncDisposable stdErrScopeConfiguredAsyncDisposable = stdErrStream.ConfigureAwait(false);

    Command interactiveCommand = StartCommand()
      .WithStandardOutputPipe(WithTeeStandardOutput(PipeTarget.ToStream(stdOutStream)))
      .WithStandardErrorPipe(PipeTarget.ToStream(stdErrStream));

    Stream? stdInStream = null;
    if (!HasConfiguredStandardInput && !IsPipeline)
    {
      stdInStream = TimeWarpTerminal.Default.OpenStandardInput();
      interactiveCommand = interactiveCommand.WithStandardInputPipe(PipeSource.FromStream(stdInStream));
    }

    CliExecution cliExecution;
    try
    {
      cliExecution = await ExecuteCliAsync(interactiveCommand, cancellationToken).ConfigureAwait(false);
    }
    finally
    {
      if (stdInStream is not null)
      {
        await stdInStream.DisposeAsync().ConfigureAwait(false);
      }
    }

    return FinishCli(cliExecution, string.Empty, string.Empty, throwOnStrictTimeout: true);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      return Remember(CommandOutput.Empty(NeverRanExitCode));
    }

    ThrowIfTtyCannotUseStandardStreams();

    if (IsPipeline)
    {
      throw new InvalidOperationException(TtyPipelineMessage);
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      return CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: false, includeText: false);
    }

    DateTimeOffset startTime = DateTimeOffset.Now;

#pragma warning disable RS0030 // Banned symbol: Amuru itself must use Process/ProcessStartInfo to implement TTY passthrough
    using var process = new Process
    {
      StartInfo = new ProcessStartInfo
      {
        FileName = InternalCommand.TargetFilePath,
        Arguments = InternalCommand.Arguments,
        WorkingDirectory = string.IsNullOrEmpty(InternalCommand.WorkingDirPath)
          ? null
          : InternalCommand.WorkingDirPath,
        UseShellExecute = false,
        RedirectStandardInput = false,
        RedirectStandardOutput = false,
        RedirectStandardError = false
      }
    };

    FillTtyEnvironment(process.StartInfo.EnvironmentVariables);

    process.Start();
#pragma warning restore RS0030

    using var timeoutSession = new TimeoutSession(Timeout, TimeoutGracePeriod, cancellationToken);
    using CancellationTokenRegistration gracefulRegistrationCancellationTokenRegistration = timeoutSession.GracefulTokenCancellationToken.CanBeCanceled
      ? timeoutSession.GracefulTokenCancellationToken.Register(() => TryInterrupt(process))
      : default;
    using CancellationTokenRegistration forcefulRegistrationCancellationTokenRegistration = timeoutSession.ForcefulTokenCancellationToken.CanBeCanceled
      ? timeoutSession.ForcefulTokenCancellationToken.Register(() => TryKill(process))
      : default;

    try
    {
      await process.WaitForExitAsync(timeoutSession.ForcefulTokenCancellationToken).ConfigureAwait(false);
    }
    catch (OperationCanceledException operationCanceledException) when (timeoutSession.CallerCancelled)
    {
      await WaitForExitAfterKillAsync(process).ConfigureAwait(false);
      throw PropagateCallerCancellation(operationCanceledException, cancellationToken);
    }
    catch (OperationCanceledException) when (timeoutSession.TimedOut)
    {
      await WaitForExitAfterKillAsync(process).ConfigureAwait(false);
    }

    TimeSpan runTime = DateTimeOffset.Now - startTime;
    if (timeoutSession.TimedOut)
    {
      return RememberTimeout(string.Empty, string.Empty, runTime, throwOnStrictTimeout: false);
    }

    return Remember(new CommandOutput(string.Empty, string.Empty, process.ExitCode) { RunTime = runTime });
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI boundary: interactive selection should degrade gracefully and return empty result on unexpected runtime failures."
  )]
  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      Remember(CommandOutput.Empty(NeverRanExitCode));
      return string.Empty;
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      CommandOutput commandOutput = CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: true, includeText: true);
      return commandOutput.Stdout.TrimEnd('\n', '\r');
    }

    StringBuilder outputBuilderStringBuilder = new();
    StringBuilder errorStringBuilder = new();
    Stream stdErrStream = TimeWarpTerminal.Default.OpenStandardError();
    await using System.Runtime.CompilerServices.ConfiguredAsyncDisposable stdErrScopeConfiguredAsyncDisposable = stdErrStream.ConfigureAwait(false);

    Command interactiveCommand = StartCommand()
      .WithStandardOutputPipe(WithTeeStandardOutput(PipeTarget.ToStringBuilder(outputBuilderStringBuilder)))
      .WithStandardErrorPipe(PipeTarget.Merge(PipeTarget.ToStream(stdErrStream), PipeTarget.ToStringBuilder(errorStringBuilder)));

    CliExecution cliExecution;
    try
    {
      cliExecution = await ExecuteCliAsync(interactiveCommand, cancellationToken).ConfigureAwait(false);
    }
    catch (Exception exception) when (exception is not OperationCanceledException and not CliWrap.Exceptions.CommandExecutionException)
    {
      Remember(new CommandOutput(string.Empty, exception.Message, NeverRanExitCode));
      return string.Empty;
    }

    CommandOutput capturedCommandOutput = FinishCli(
      cliExecution,
      outputBuilderStringBuilder.ToString(),
      errorStringBuilder.ToString(),
      throwOnStrictTimeout: true);
    return capturedCommandOutput.Stdout.TrimEnd('\n', '\r');
  }

  public CommandResult Pipe
  (
    string executable,
    params string[]? arguments
  )
  {
    return PipeCore(executable, arguments, commandOptions: null);
  }

  public CommandResult Pipe
  (
    string executable,
    [TypeStemIdentifier("Shipped public API name")] CommandOptions options,
    params string[]? arguments
  )
  {
    ArgumentNullException.ThrowIfNull(options);
    return PipeCore(executable, arguments, options);
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI composition boundary: invalid or unavailable pipeline commands intentionally degrade to NullCommandResult instead of throwing."
  )]
  private CommandResult PipeCore
  (
    string executable,
    string[]? arguments,
    CommandOptions? commandOptions
  )
  {
    if (InternalCommand == null)
    {
      return NullCommandResult;
    }

    if (string.IsNullOrWhiteSpace(executable))
    {
      return NullCommandResult;
    }

    try
    {
      CommandResult nextCommandResult = commandOptions is null
        ? CommandExtensions.Run(executable, arguments)
        : CommandExtensions.Run(executable, arguments, commandOptions);

      if (nextCommandResult.InternalCommand == null)
      {
        return NullCommandResult;
      }

      Command pipedCommand = InternalCommand | nextCommandResult.InternalCommand;

      TimeSpan? stageTimeout = commandOptions?.Timeout;
      TimeSpan? sharedTimeout = MergeTimeout(Timeout, stageTimeout);
      TimeSpan sharedGrace = commandOptions is null
        ? TimeoutGracePeriod
        : GraceForSharedTimeout(Timeout, TimeoutGracePeriod, stageTimeout, commandOptions.TimeoutGracePeriod, sharedTimeout);
      CommandResultValidation sharedValidationCommandResultValidation = commandOptions is null
        ? CommandResultValidation
        : MergeValidation(CommandResultValidation, commandOptions.CommandResultValidation);

      return new CommandResult(
        pipedCommand,
        ConfiguredStandardInput,
        isPipeline: true,
        mockExecutable: null,
        mockArguments: null,
        sharedTimeout,
        sharedGrace,
        sharedValidationCommandResultValidation,
        StandardInputFile,
        StandardOutputTeeFile,
        StagesForPipe(nextCommandResult.InternalCommand));
    }
    catch
    {
      return NullCommandResult;
    }
  }

  public string ToCommandString() => InternalCommand?.ToString() ?? "[No command]";

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      return Remember(CommandOutput.Empty(NeverRanExitCode)).ExitCode;
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      await WriteMockToTerminalAsync(mockSetupData).ConfigureAwait(false);
      return CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: true, includeText: false).ExitCode;
    }

    Command consoleCommand = StartCommand()
      .WithStandardOutputPipe(WithTeeStandardOutput(PipeTarget.ToDelegate(line => TimeWarpTerminal.Default.WriteLine(line))))
      .WithStandardErrorPipe(PipeTarget.ToDelegate(line => TimeWarpTerminal.Default.WriteErrorLine(line)));

    CliExecution cliExecution = await ExecuteCliAsync(consoleCommand, cancellationToken).ConfigureAwait(false);
    return FinishCli(cliExecution, string.Empty, string.Empty, throwOnStrictTimeout: true).ExitCode;
  }

  public async Task<CommandOutput> RunAndCaptureAsync(CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      return Remember(CommandOutput.Empty(NeverRanExitCode));
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      await WriteMockToTerminalAsync(mockSetupData).ConfigureAwait(false);
      return CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: true, includeText: true);
    }

    StringBuilder stdOutBuilderStringBuilder = new();
    StringBuilder stdErrBuilderStringBuilder = new();

    var stdOutTargetPipeTarget = PipeTarget.Merge(
      PipeTarget.ToDelegate(line => TimeWarpTerminal.Default.WriteLine(line)),
      PipeTarget.ToStringBuilder(stdOutBuilderStringBuilder)
    );

    var stdErrTargetPipeTarget = PipeTarget.Merge(
      PipeTarget.ToDelegate(line => TimeWarpTerminal.Default.WriteErrorLine(line)),
      PipeTarget.ToStringBuilder(stdErrBuilderStringBuilder)
    );

    Command captureCommand = StartCommand()
      .WithStandardOutputPipe(WithTeeStandardOutput(stdOutTargetPipeTarget))
      .WithStandardErrorPipe(stdErrTargetPipeTarget);

    CliExecution cliExecution = await ExecuteCliAsync(captureCommand, cancellationToken).ConfigureAwait(false);
    return FinishCli(cliExecution, stdOutBuilderStringBuilder.ToString(), stdErrBuilderStringBuilder.ToString(), throwOnStrictTimeout: true);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      return Remember(CommandOutput.Empty(NeverRanExitCode));
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      return CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: true, includeText: true);
    }

    List<OutputLine> outputLines = [];
    Lock outputLock = new();

    Command captureCommand = StartCommand()
      .WithStandardOutputPipe(WithTeeStandardOutput(PipeTarget.ToDelegate(line =>
      {
        using (outputLock.EnterScope())
        {
          outputLines.Add(new OutputLine(line, false));
        }
      })))
      .WithStandardErrorPipe(PipeTarget.ToDelegate(line =>
      {
        using (outputLock.EnterScope())
        {
          outputLines.Add(new OutputLine(line, true));
        }
      }));

    CliExecution cliExecution = await ExecuteCliAsync(captureCommand, cancellationToken).ConfigureAwait(false);
    return FinishCli(cliExecution, outputLines, throwOnStrictTimeout: true);
  }

  public async IAsyncEnumerable<string> StreamStdoutAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      Remember(CommandOutput.Empty(NeverRanExitCode));
      yield break;
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      foreach (string line in SplitMockLines(mockSetupData.Stdout))
      {
        yield return line;
      }

      _ = CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: true, includeText: true);
      yield break;
    }

    await foreach (CommandEvent commandEvent in ListenWithTimeoutAsync(cancellationToken).ConfigureAwait(false))
    {
      if (commandEvent is StandardOutputCommandEvent standardOutputCommandEvent)
      {
        yield return standardOutputCommandEvent.Text;
      }
    }
  }

  public async IAsyncEnumerable<string> StreamStderrAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      Remember(CommandOutput.Empty(NeverRanExitCode));
      yield break;
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      foreach (string line in SplitMockLines(mockSetupData.Stderr))
      {
        yield return line;
      }

      _ = CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: true, includeText: true);
      yield break;
    }

    await foreach (CommandEvent commandEvent in ListenWithTimeoutAsync(cancellationToken).ConfigureAwait(false))
    {
      if (commandEvent is StandardErrorCommandEvent standardErrorCommandEvent)
      {
        yield return standardErrorCommandEvent.Text;
      }
    }
  }

  public async IAsyncEnumerable<OutputLine> StreamCombinedAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      Remember(CommandOutput.Empty(NeverRanExitCode));
      yield break;
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      foreach (string line in SplitMockLines(mockSetupData.Stdout))
      {
        yield return new OutputLine(line, false);
      }

      foreach (string line in SplitMockLines(mockSetupData.Stderr))
      {
        yield return new OutputLine(line, true);
      }

      _ = CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: true, includeText: true);
      yield break;
    }

    await foreach (CommandEvent commandEvent in ListenWithTimeoutAsync(cancellationToken).ConfigureAwait(false))
    {
      if (commandEvent is StandardOutputCommandEvent standardOutputCommandEvent)
      {
        yield return new OutputLine(standardOutputCommandEvent.Text, false);
      }
      else if (commandEvent is StandardErrorCommandEvent standardErrorCommandEvent)
      {
        yield return new OutputLine(standardErrorCommandEvent.Text, true);
      }
    }
  }

  public async Task StreamToFileAsync(string filePath, CancellationToken cancellationToken = default)
  {
    if (InternalCommand == null)
    {
      Remember(CommandOutput.Empty(NeverRanExitCode));
      return;
    }

    MockExecution mockExecution = await TryExecuteMockAsync(cancellationToken).ConfigureAwait(false);
    if (mockExecution is { Handled: true, MockSetupData: { } mockSetupData })
    {
      await File.WriteAllTextAsync(
        filePath,
        (mockSetupData.Stdout ?? string.Empty) + (mockSetupData.Stderr ?? string.Empty),
        cancellationToken).ConfigureAwait(false);
      _ = CompleteMock(mockSetupData, mockExecution.TimedOut, validateExitCode: true, includeText: true);
      return;
    }

    FileStream fileStream = File.Create(filePath);
    await using System.Runtime.CompilerServices.ConfiguredAsyncDisposable fileStreamScopeConfiguredAsyncDisposable = fileStream.ConfigureAwait(false);
    StreamWriter streamWriter = new(fileStream);
    await using System.Runtime.CompilerServices.ConfiguredAsyncDisposable writerScopeConfiguredAsyncDisposable = streamWriter.ConfigureAwait(false);

    Lock writeLock = new();

    Command fileCommand = StartCommand()
      .WithStandardOutputPipe(WithTeeStandardOutput(PipeTarget.ToDelegate(line =>
      {
        using (writeLock.EnterScope())
        {
          streamWriter.WriteLine(line);
        }
      })))
      .WithStandardErrorPipe(PipeTarget.ToDelegate(line =>
      {
        using (writeLock.EnterScope())
        {
          streamWriter.WriteLine(line);
        }
      }));

    CliExecution cliExecution = await ExecuteCliAsync(fileCommand, cancellationToken).ConfigureAwait(false);
    _ = FinishCli(cliExecution, string.Empty, string.Empty, throwOnStrictTimeout: true);
  }
}
