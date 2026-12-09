#region Purpose
// The real JSON-RPC process seam: one child, newline-delimited frames on stdin and stdout.
#endregion

#region Design
// Amuru creates the three anonymous pipes and passes the child ends through ProcessStartInfo
// handle properties. The parent keeps the other ends. CliWrap is not on this path.
// Stdout and stderr reads are asynchronous. Stderr is drained on its own task and never joined
// to the JSON-RPC frames. Blank lines are not frames. StopAsync disposes the stderr cancellation source.
// A closed stdout ends the session. The read path waits asynchronously for the child to exit,
// then kills a child that is still running. That wait uses WaitForExitStatusAsync.
// KillOnParentExit is set where that property exists. Stop sends SIGTERM on Unix, then
// SafeProcessHandle.WaitForExitOrKillOnCancellationAsync when the grace period or the caller token fires.
// ProcessExitStatus records an exit code or a terminating signal.
// The child gets TRACEPARENT/TRACESTATE from Activity.Current at start, unless the caller set them.
// ProcessStartInfo is banned for callers. This file is the same kind of boundary as TTY passthrough.
// - ObserveStandardErrorAsync: Keep reading. The JSON-RPC stream is stdout.
#endregion

namespace TimeWarp.Amuru.JsonRpc;

[SuppressMessage(
  "Design",
  "CA1001",
  Justification = "StopAsync releases the process, pipes, readers, and the standard-error cancellation source. JsonRpcClient.DisposeAsync is that path."
)]
internal sealed partial class JsonRpcChildProcess : IJsonRpcProcessSeam
{
  private readonly string Executable;
  private readonly string[] Arguments;
  private readonly string? WorkingDirectory;
  private readonly Dictionary<string, string?>? EnvironmentVariables;
  private readonly Action<string>? StandardErrorObserver;
  private readonly CancellationTokenSource StandardErrorCancellationTokenSource = new();
  private Process? ChildProcess;
  private Stream? InputStream;
  private StreamReader? OutputReaderStreamReader;
  private StreamReader? ErrorReaderStreamReader;
  private Task? StandardErrorTask;
  private ProcessExitStatus? ExitStatusValueProcessExitStatus;
  private int Stopped;

  public JsonRpcChildProcess
  (
    string executable,
    string[] arguments,
    string? workingDirectory,
    Dictionary<string, string?>? environmentVariables,
    TimeSpan grace,
    Action<string>? standardErrorObserver
  )
  {
    ArgumentException.ThrowIfNullOrEmpty(executable);
    ArgumentNullException.ThrowIfNull(arguments);
    Executable = executable;
    Arguments = arguments;
    WorkingDirectory = workingDirectory;
    EnvironmentVariables = environmentVariables;
    Grace = grace;
    StandardErrorObserver = standardErrorObserver;
  }

  internal TimeSpan Grace { get; }

  public ProcessExitStatus? ProcessExitStatus => Volatile.Read(ref ExitStatusValueProcessExitStatus);

  public async Task StartAsync(CancellationToken cancellationToken)
  {
    cancellationToken.ThrowIfCancellationRequested();
    using PipeEnds pipesPipeEnds = OpenPipes();
    try
    {
      ChildProcess = StartChild(pipesPipeEnds);
      InputStream = new FileStream(pipesPipeEnds.ParentInputSafeFileHandle, FileAccess.Write, 4096, isAsync: true);
      Stream outputStream = new FileStream(pipesPipeEnds.ParentOutputSafeFileHandle, FileAccess.Read, 4096, isAsync: true);
      Stream errorStream = new FileStream(pipesPipeEnds.ParentErrorSafeFileHandle, FileAccess.Read, 4096, isAsync: true);
      OutputReaderStreamReader = new StreamReader(outputStream, Encoding.UTF8);
      ErrorReaderStreamReader = new StreamReader(errorStream, Encoding.UTF8);
      StandardErrorTask = ObserveStandardErrorAsync(StandardErrorCancellationTokenSource.Token);
    }
    catch
    {
      await DisposeQuietlyAsync().ConfigureAwait(false);
      throw;
    }
  }

  public async Task WriteFrameAsync(string frame, CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(frame);
    if (InputStream is null)
    {
      throw new InvalidOperationException("the child has not started");
    }

    byte[] bytes = Encoding.UTF8.GetBytes(frame);
    await InputStream.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
    await InputStream.FlushAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string?> ReadFrameAsync(CancellationToken cancellationToken)
  {
    if (OutputReaderStreamReader is null)
    {
      throw new InvalidOperationException("the child has not started");
    }

    while (true)
    {
      string? line = await OutputReaderStreamReader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
      if (line is null)
      {
        await FinishAfterStdoutClosedAsync().ConfigureAwait(false);
        return null;
      }

      if (line.Length > 0)
      {
        return line;
      }
    }
  }

  public async Task StopAsync(CancellationToken cancellationToken)
  {
    if (Interlocked.Exchange(ref Stopped, 1) != 0)
    {
      return;
    }

    await DisposeWriterAsync().ConfigureAwait(false);
    if (ChildProcess is not null && !HasExited())
    {
      TrySignalTerminate();
      using CancellationTokenSource graceCancellationTokenSource = new();
      graceCancellationTokenSource.CancelAfter(Grace);
      using var linkedCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource
      (
        cancellationToken,
        graceCancellationTokenSource.Token
      );
      await WaitOrKillAsync(linkedCancellationTokenSource.Token).ConfigureAwait(false);
    }

    await RememberExitStatusAsync().ConfigureAwait(false);
    await DisposeReadersAsync().ConfigureAwait(false);
    await StandardErrorCancellationTokenSource.CancelAsync().ConfigureAwait(false);
    if (StandardErrorTask is not null)
    {
      try
      {
        await StandardErrorTask.ConfigureAwait(false);
      }
      catch (OperationCanceledException)
      {
      }
    }

    ChildProcess?.Dispose();
    ChildProcess = null;
    StandardErrorCancellationTokenSource.Dispose();
  }

  [SuppressMessage(
    "Design",
    "CA1031",
    Justification = "A standard-error observer must not stop the drain. A full stderr pipe would stall the child."
  )]
  private async Task ObserveStandardErrorAsync(CancellationToken cancellationToken)
  {
    if (ErrorReaderStreamReader is null)
    {
      return;
    }

    try
    {
      while (true)
      {
        string? line = await ErrorReaderStreamReader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
        if (line is null)
        {
          return;
        }

        if (StandardErrorObserver is null)
        {
          continue;
        }

        try
        {
          StandardErrorObserver(line);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
        }
      }
    }
    catch (OperationCanceledException)
    {
    }
    catch (ObjectDisposedException)
    {
    }
    catch (IOException)
    {
    }
  }

  private async Task FinishAfterStdoutClosedAsync()
  {
    if (ChildProcess is null)
    {
      return;
    }

    if (!HasExited() && !OperatingSystem.IsIOS() && !OperatingSystem.IsTvOS())
    {
      ProcessExitStatus? processExitStatus = await WaitForExitStatusAsync(TimeSpan.FromMilliseconds(500)).ConfigureAwait(false);
      if (processExitStatus is not null)
      {
        Volatile.Write(ref ExitStatusValueProcessExitStatus, processExitStatus);
        return;
      }

      try
      {
        ChildProcess.Kill(entireProcessTree: true);
      }
      catch (InvalidOperationException)
      {
      }
    }

    await RememberExitStatusAsync().ConfigureAwait(false);
  }

  private async Task WaitOrKillAsync(CancellationToken cancellationToken)
  {
    if (ChildProcess is null)
    {
      return;
    }

    if (OperatingSystem.IsIOS() || OperatingSystem.IsTvOS())
    {
      try
      {
        await ChildProcess.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
      }
      catch (OperationCanceledException)
      {
        TryKill();
        await ChildProcess.WaitForExitAsync(CancellationToken.None).ConfigureAwait(false);
      }

      return;
    }

    try
    {
      ProcessExitStatus processExitStatus = await ChildProcess.SafeHandle
        .WaitForExitOrKillOnCancellationAsync(cancellationToken)
        .ConfigureAwait(false);
      Volatile.Write(ref ExitStatusValueProcessExitStatus, processExitStatus);
    }
    catch (InvalidOperationException)
    {
      await RememberExitStatusAsync().ConfigureAwait(false);
    }
  }

  private async Task RememberExitStatusAsync()
  {
    if (ProcessExitStatus is not null || ChildProcess is null || OperatingSystem.IsIOS() || OperatingSystem.IsTvOS())
    {
      return;
    }

    ProcessExitStatus? processExitStatus = await WaitForExitStatusAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false);
    if (processExitStatus is not null)
    {
      Volatile.Write(ref ExitStatusValueProcessExitStatus, processExitStatus);
    }
  }

  private async Task<ProcessExitStatus?> WaitForExitStatusAsync(TimeSpan timeout)
  {
    if (ChildProcess is null)
    {
      return null;
    }

    using CancellationTokenSource timeoutSourceCancellationTokenSource = new(timeout);
    try
    {
      return await ChildProcess.WaitForExitStatusAsync(timeoutSourceCancellationTokenSource.Token).ConfigureAwait(false);
    }
    catch (OperationCanceledException)
    {
      return null;
    }
  }

  private bool HasExited()
  {
    try
    {
      return ChildProcess is not null && ChildProcess.HasExited;
    }
    catch (InvalidOperationException)
    {
      return true;
    }
  }

  private void TrySignalTerminate()
  {
    if (ChildProcess is null)
    {
      return;
    }

    if (!OperatingSystem.IsLinux()
      && !OperatingSystem.IsMacOS()
      && !OperatingSystem.IsFreeBSD()
      && !OperatingSystem.IsAndroid())
    {
      return;
    }

    try
    {
      _ = ChildProcess.Signal(PosixSignal.SIGTERM);
    }
    catch (InvalidOperationException)
    {
    }
  }

  private void TryKill()
  {
    try
    {
      ChildProcess?.Kill(entireProcessTree: true);
    }
    catch (InvalidOperationException)
    {
    }
  }

  private async Task DisposeWriterAsync()
  {
    if (InputStream is null)
    {
      return;
    }

    await InputStream.DisposeAsync().ConfigureAwait(false);
    InputStream = null;
  }

  private async Task DisposeReadersAsync()
  {
    if (OutputReaderStreamReader is not null)
    {
      OutputReaderStreamReader.Dispose();
      OutputReaderStreamReader = null;
    }

    if (ErrorReaderStreamReader is not null)
    {
      ErrorReaderStreamReader.Dispose();
      ErrorReaderStreamReader = null;
    }

    await Task.CompletedTask.ConfigureAwait(false);
  }

  private async Task DisposeQuietlyAsync()
  {
    try
    {
      await StopAsync(CancellationToken.None).ConfigureAwait(false);
    }
    catch (Exception exception) when (exception is not OperationCanceledException)
    {
    }
  }

#pragma warning disable RS0030 // Banned symbol: the JSON-RPC channel owns ProcessStartInfo so it can redirect handle pipes.
  private Process StartChild(PipeEnds pipesPipeEnds)
  {
    ProcessStartInfo processStartInfo = new()
    {
      FileName = Executable,
      UseShellExecute = false,
      StandardInputHandle = pipesPipeEnds.ChildInputSafeFileHandle,
      StandardOutputHandle = pipesPipeEnds.ChildOutputSafeFileHandle,
      StandardErrorHandle = pipesPipeEnds.ChildErrorSafeFileHandle
    };
    if (!string.IsNullOrWhiteSpace(WorkingDirectory))
    {
      processStartInfo.WorkingDirectory = WorkingDirectory;
    }

    if (OperatingSystem.IsLinux() || OperatingSystem.IsWindows() || OperatingSystem.IsAndroid())
    {
      processStartInfo.KillOnParentExit = true;
    }

    foreach (string argument in Arguments)
    {
      processStartInfo.ArgumentList.Add(argument);
    }

    if (EnvironmentVariables is not null)
    {
      foreach (KeyValuePair<string, string?> keyValuePair in EnvironmentVariables)
      {
        if (keyValuePair.Value is null)
        {
          processStartInfo.Environment.Remove(keyValuePair.Key);
        }
        else
        {
          processStartInfo.Environment[keyValuePair.Key] = keyValuePair.Value;
        }
      }
    }

    foreach (KeyValuePair<string, string> traceVariableKeyValuePair in
      TraceContextPropagation.VariablesToAdd(EnvironmentVariables, TraceContextPropagation.Capture()))
    {
      processStartInfo.Environment[traceVariableKeyValuePair.Key] = traceVariableKeyValuePair.Value;
    }

    Process process = new() { StartInfo = processStartInfo };
    if (!process.Start())
    {
      process.Dispose();
      throw new InvalidOperationException("the child process did not start");
    }

    pipesPipeEnds.DisposeChildEnds();
    return process;
  }
#pragma warning restore RS0030
}
