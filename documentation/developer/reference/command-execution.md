# Command execution

`Shell.Builder` and `Shell.Run` build a command. `CommandResult` runs it. `CommandOutput` is the result: stdout, stderr, exit code, runtime, and whether the command exceeded its timeout.

## Timeout

Timeout is per command. There is no process-wide default.

```csharp
CommandOutput output = await Shell.Builder("python3")
  .WithArguments("-c", "import time; time.sleep(30)")
  .WithTimeout(TimeSpan.FromSeconds(2))
  .WithTimeoutGracePeriod(TimeSpan.FromSeconds(1))
  .CaptureAsync();
```

Both methods are available on `CommandOptions` and every builder through `CommandBuilderOptions<TBuilder>`, including individual tool verbs. `WithTimeout` rejects a non-positive duration. `WithTimeoutGracePeriod` allows zero. Both reject a duration above `Int32.MaxValue` milliseconds, because the timer is millisecond-based.

`CommandOptions.Timeout` is null when unset. `TimeoutGracePeriod` defaults to `CommandOptions.DefaultTimeoutGracePeriod` (5 seconds).

### Signals

CliWrap 3.12.0 runs the process with `ExecuteAsync(forcefulCancellationToken, gracefulCancellationToken)`. On .NET 11 it also sets `KillOnParentExit` where the runtime allows it, and it cancels in-flight commands when the parent process exits. Amuru does not expose a switch for that.

- The graceful token fires when `Timeout` elapses. CliWrap sends the graceful signal (SIGINT on Linux and macOS, Ctrl+C on Windows).
- The forceful token is armed for `Timeout` plus `TimeoutGracePeriod`. It also fires immediately when the caller's `CancellationToken` is cancelled. CliWrap then kills the process tree. When the direct child exits during a positive grace period, that deadline moves to `Timeout` plus twice the grace period. It does not turn off. An exit before the graceful signal leaves the original deadline in place. A descendant that keeps a pipe open is cut off at whichever deadline is armed, and the result is the child's exit code with `TimedOut` false.
- The caller's token and the forceful timer share one linked source. Caller cancellation wins when both fire.

`TtyPassthroughAsync` does not use CliWrap. On Linux and macOS it sends SIGINT itself, then kills the tree after the grace period. Windows has no SIGINT for a non-console child, so the graceful signal is skipped and the grace period ends in the kill. That Windows limit applies to CliWrap's graceful signal as well.

### Result contract

Default validation (`None`) reports a timeout as a result. It does not throw.

| Outcome | What the caller sees |
| --- | --- |
| Missing executable | For a missing executable, default validation returns `NotFound` true, exit -1 and the launch error in `Stderr`. Strict validation throws `Win32Exception`. `TtyPassthroughAsync` always returns the result. |
| Grace period elapses, child killed, default validation | `CommandOutput.TimedOut` is true, `ExitCode` is `CommandResult.TimeoutExitCode` (124), `Success` is false |
| Child exits during the grace period | The child's exit code, `TimedOut` false. A handled SIGINT that exits 0 is success. A handled SIGINT that exits 7 is exit 7 |
| Direct child has already exited, and a descendant still holds a pipe when the armed deadline fires | The child's exit code, `TimedOut` false. The run ends at that deadline. An exit before the graceful signal keeps `Timeout` plus one grace period. A zero grace period leaves that deadline at `Timeout`. An exit during a positive grace period uses `Timeout` plus two grace periods |
| Unhandled SIGINT on Unix | Exit 130 (128 + SIGINT), `TimedOut` false. The signal killed the child. That is not a timeout |
| Grace period elapses, `WithZeroExitCodeValidation()` | `TimeoutException` whose message says the command timed out and was terminated. Captured stdout and stderr are on `CommandResult.LastOutput` |
| Child exits non-zero during the grace period, `WithZeroExitCodeValidation()` | `CommandExecutionException`, as for any other non-zero exit. `LastOutput` is left unchanged |
| Caller cancels | `OperationCanceledException`. `TimedOut` is not set and `LastOutput` is left unchanged. `LastOutput` is likewise not updated when any other exception escapes (strict non-zero exit, a mock that throws) or when a stream is abandoned before completion |
| `TtyPassthroughAsync` grace period elapses | The same exit-124 result, including under strict validation. This method does not throw on timeout or on a non-zero exit |
| `TtyPassthroughAsync`, child exits during the grace period | The child's exit code, `TimedOut` false, and no exception |

A zero grace period is the kill when the child is still running. The signal and the deadline are the same instant, so the result is exit 124 even if the signal also ends the child. A direct child that already exited before that signal keeps its code, and a descendant that holds a pipe is cut off at `Timeout` with `TimedOut` false.

124 is the exit code GNU `timeout` uses, so a shell-minded caller can recognize it.

Streaming methods (`StreamStdoutAsync`, `StreamStderrAsync`, `StreamCombinedAsync`) finish the enumerator on timeout under default validation. The lines already produced are yielded. When the child exits during a positive grace period, the forceful deadline moves to `Timeout` plus twice `TimeoutGracePeriod`. A reader that finishes inside that window receives the lines the child wrote, and the result stays that child's exit code with `TimedOut` false. Lines still unread when the window ends are dropped, and the result is still the child's code. An exit before the graceful signal does not move the deadline. A descendant that keeps the pipe open is cut off at the armed deadline with that same code. Caller cancellation and an abandoned enumerator still interrupt that read. A zero grace period does not move the deadline. `LastOutput` is set before the enumerator ends; for a real stream it records exit code, timeout, and runtime. Strict validation throws `TimeoutException` after that. `SelectAsync` returns the captured text under default validation and throws under strict validation.

`Pipe` keeps one window for the whole pipeline. The shorter timeout wins. The grace period is the one from that shorter side; equal timeouts keep the smaller grace. Each stage checks its own exit code against its own validation setting. If either stage requires a zero exit code, a kill at the end of the grace period throws `TimeoutException`. Without an options argument, `Pipe` keeps the upstream timeout and grace period and gives the new stage default exit validation.

CliWrap applies those two tokens to the last stage. An earlier stage is the last stage's stdin command, and CliWrap cancels it with the forceful token when that pipe stops. The graceful signal is delivered to the last stage. That stage's own exit code is the pipeline result when it exits during the grace period. Earlier stages are killed when the pipe cancellation fires, which is when the last stage exits or the forceful timer elapses.

### Mocks

`CommandMock` produces the same result shape. `TimesOut()` sets `TimedOut` and exit 124. A `Delays` value greater than or equal to the command timeout does too. The mock runtime stays zero. Under strict validation the mock throws `TimeoutException`, except `TtyPassthroughAsync`, which still returns the result. Cancelling the caller's token throws `OperationCanceledException`.

## Concurrency

A `CommandResult` is immutable aside from `LastOutput`. Execution methods may be called concurrently on one instance. Each call returns its own `CommandOutput`, exit code, or streamed lines.

`LastOutput` is the most recent execution on this instance. It is not meaningful when the same instance executes concurrently: the last writer wins. Prefer the `CommandOutput` returned by the call. `StreamStdoutAsync`, `StreamStderrAsync`, `StreamCombinedAsync`, and `StreamToFileAsync` do not return `CommandOutput`. For those methods `LastOutput` is the completion record (exit code, timeout, and runtime) when the enumerator or write finishes. A strict timeout still sets `LastOutput` before throwing `TimeoutException`. That property has the same single-writer limit.

`CommandMock` keeps its state in `AsyncLocal`. Parallel async flows that each call `CommandMock.Enable` do not see each other's setups.

## Output size

There is no size limit. The limit is process memory.

| Method | What it retains |
| --- | --- |
| `CaptureAsync`, `RunAndCaptureAsync` | The full output: one `OutputLine` per line, plus the combined strings (`Stdout`, `Stderr`, `Combined`) |
| `StreamStdoutAsync`, `StreamStderrAsync`, `StreamCombinedAsync` | Constant memory per line. A line stays allocated only while the caller keeps it |
| `RunAsync`, `PassthroughAsync` | Do not buffer the output. `RunAsync` writes each line to the terminal. `PassthroughAsync` copies the child's streams to the console |
| `StreamToFileAsync` | Writes each line to the file and does not keep the text on `CommandOutput` |
| `WithStandardOutputTee` (any mode) | Adds no memory. Copies stdout bytes to the file as they arrive |

`CaptureAsync` and `RunAndCaptureAsync` timestamp lines as they arrive and preserve trailing blank lines in `OutputLines`. Stdout and stderr can interleave in the order their callbacks run. A `CommandOutput` built from separate strings lists stdout before stderr because those strings carry no timing information.

## Standard input file and stdout tee

`ShellBuilder.WithStandardInputFile(path)` uses a file as the child's standard input. The bytes are streamed as they are, with no text decoding, so a large prompt is not held in memory. It replaces any earlier `WithStandardInput(text)`, and a later text call replaces the file. It counts as configured standard input everywhere the text form does: `PassthroughAsync` keeps it, `TtyPassthroughAsync` and `AsJsonRpcClient` refuse it, and a pipeline keeps it as the first stage's stdin. The file is opened when the command runs, and a missing file throws `FileNotFoundException`.

`ShellBuilder.WithStandardOutputTee(path)` copies the child's standard output to a file, byte for byte, as the bytes arrive. The execution method still returns or streams stdout, stderr, and the exit code as it would without the tee.

- The file is created (or truncated) when the run starts. Each chunk the child writes is flushed at once, with no line splitting, so an unterminated last line is in the file while the child is still running. The line-based modes (`CaptureAsync`, `StreamStdoutAsync`, and the rest) deliver that last line only when the child exits.
- The file is opened shared for read, write, and delete, so another reader can open or tail it during the run.
- A cancelled or timed-out run leaves every byte written so far.
- Standard error is not written to the file.
- For a `Pipe` composition the tee records the last stage's stdout, which is the pipeline output.
- `TtyPassthroughAsync` and `AsJsonRpcClient` refuse a tee.

Both paths are made absolute against the current directory when the builder method is called, not against `WithWorkingDirectory`.

Under `CommandMock`, a matched call records the stdin file's text (read through `CommandMock.GetConfiguredStandardInput`). The tee file is created when the setup matches, and the setup's stdout text is written after its delay. A mock cancelled during that delay leaves the file empty.

```csharp
string promptPath = "prompt.txt";
string transcriptPath = "transcript.txt";
CancellationToken cancellationToken = CancellationToken.None;

CommandOutput output = await Shell.Builder("agent")
  .WithArguments("--print")
  .WithStandardInputFile(promptPath)       // the prompt can be any size
  .WithStandardOutputTee(transcriptPath)   // another reader can tail this during the run
  .CaptureAsync(cancellationToken);
```

## Trace context

Amuru hands the caller's span to every child process. When `Activity.Current` has a non-default trace id and span id at the moment the command starts, the child environment gets:

- `TRACEPARENT` = `00-{traceId}-{spanId}-{flags}`. Flags are `01` when `ActivityTraceFlags.Recorded` is set, else `00`.
- `TRACESTATE` = `Activity.TraceStateString`, only when it is non-empty.

The value is resolved at start time, not when the builder or `CommandResult` is built. A `CommandResult` built before a span opens still hands the child the span that is current when `RunAsync`, `CaptureAsync`, or another execution method runs. Every stage of a `Pipe` composition gets it. `TtyPassthroughAsync` and `AsJsonRpcClient` get it too.

With no current activity the environment is left alone, so a `TRACEPARENT` inherited from ganda or CI still reaches the child.

A variable set through `WithEnvironmentVariable` or `WithEnvironmentVariables` wins. A `null` value removes the variable, which opts the child out. Amuru never logs the header values.

## JSON-RPC

`ShellBuilder.AsJsonRpcClient()` uses the same `WithTimeout` value as the per-request limit and the same `WithTimeoutGracePeriod` for shutdown. The JSON-RPC stream is the child's standard output. Standard error is observed separately and is not merged. See [How to call a JSON-RPC child](../how-to-guides/how-to-use-json-rpc.md).
