#!/usr/bin/env -S dotnet --

#region Purpose
// Tail -f polls a file for appended bytes and notices truncation.
#endregion

#region Design
// Direct writes while it polls, so the test can watch the streams. Commands buffers
// until the call returns, which hides the follow. A file follow without a cancellation
// token fails instead of blocking.
// With headers on, a change of file prints that file's header before the new bytes.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TextTailFollow_
{
using System.Text;
using Text = TimeWarp.Amuru.Native.Text;

[TestTag("Native")]
public class Follow_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Follow_Given_>();

  public static async Task FollowWithoutAToken_Should_Fail()
  {
    string directory = NewDirectory();
    try
    {
      string path = await WriteAsync(directory, "log.txt", "a\n");
      Text.TailOutput tailOutput = Text.Commands.Tail(["-f", path]);
      tailOutput.ExitCode.ShouldBe(1);
      tailOutput.StderrText.ShouldContain("Follow requires a cancellation token.");

      Text.TailOptions tailOptions = new() { Follow = true };
      ArgumentException errorArgumentException = Should.Throw<ArgumentException>(() =>
        Text.Direct.Tail(tailOptions, [path], Stream.Null, Stream.Null, Stream.Null, CancellationToken.None));
      errorArgumentException.Message.ShouldContain("Follow requires a cancellation token.");
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task Follow_Should_PrintAppendedBytesAndTruncation()
  {
    string directory = NewDirectory();
    using CancellationTokenSource cancelCancellationTokenSource = new();
    using CapturedOutput stdoutCapturedOutput = new();
    using CapturedOutput stderrCapturedOutput = new();
    Task<Text.TailRunResult>? running = null;
    try
    {
      string path = await WriteAsync(directory, "log.txt", "a\nb\nc\n");
      Text.TailOptions tailOptions = new()
      {
        Measure = Text.TailMeasure.LastLines(2),
        Follow = true,
        FollowInterval = TimeSpan.FromMilliseconds(20),
        SaveStream = false
      };
      running = Task.Run(() =>
        Text.Direct.Tail(tailOptions, [path], Stream.Null, stdoutCapturedOutput, stderrCapturedOutput, cancelCancellationTokenSource.Token));

      await WaitFor(() => TextOf(stdoutCapturedOutput).Contains("b\nc\n", StringComparison.Ordinal), stdoutCapturedOutput, stderrCapturedOutput, "initial slice");
      await File.AppendAllTextAsync(path, "d\n");
      await WaitFor(() => TextOf(stdoutCapturedOutput).Contains("b\nc\nd\n", StringComparison.Ordinal), stdoutCapturedOutput, stderrCapturedOutput, "appended line");
      await File.WriteAllTextAsync(path, "Z\n");
      await WaitFor(
        () => TextOf(stderrCapturedOutput).Contains("file truncated\n", StringComparison.Ordinal)
          && TextOf(stdoutCapturedOutput).Contains("Z\n", StringComparison.Ordinal),
        stdoutCapturedOutput,
        stderrCapturedOutput,
        "truncation");
    }
    finally
    {
      await cancelCancellationTokenSource.CancelAsync();
      if (running is not null)
      {
        Text.TailRunResult tailRunResult = await running.WaitAsync(TimeSpan.FromSeconds(3));
        tailRunResult.ExitCode.ShouldBe(0);
      }

      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task FollowSeveralFiles_Should_PrintAHeaderWhenTheSourceChanges()
  {
    string directory = NewDirectory();
    using CancellationTokenSource cancelCancellationTokenSource = new();
    using CapturedOutput stdoutCapturedOutput = new();
    using CapturedOutput stderrCapturedOutput = new();
    Task<Text.TailRunResult>? running = null;
    try
    {
      string first = await WriteAsync(directory, "a.txt", "a\n");
      string second = await WriteAsync(directory, "b.txt", "b\n");
      Text.TailOptions tailOptions = new()
      {
        Measure = Text.TailMeasure.LastLines(10),
        Follow = true,
        FollowInterval = TimeSpan.FromMilliseconds(20),
        SaveStream = false
      };
      running = Task.Run(() =>
        Text.Direct.Tail(tailOptions, [first, second], Stream.Null, stdoutCapturedOutput, stderrCapturedOutput, cancelCancellationTokenSource.Token));

      string initial = $"==> {first} <==\na\n\n==> {second} <==\nb\n";
      await WaitFor(() => TextOf(stdoutCapturedOutput) == initial, stdoutCapturedOutput, stderrCapturedOutput, "initial slices");
      await File.AppendAllTextAsync(first, "a2\n");
      string afterFirst = initial + $"\n==> {first} <==\na2\n";
      await WaitFor(() => TextOf(stdoutCapturedOutput) == afterFirst, stdoutCapturedOutput, stderrCapturedOutput, "header for the first file");
      await File.AppendAllTextAsync(second, "b2\n");
      string afterSecond = afterFirst + $"\n==> {second} <==\nb2\n";
      await WaitFor(() => TextOf(stdoutCapturedOutput) == afterSecond, stdoutCapturedOutput, stderrCapturedOutput, "header for the second file");
      TextOf(stderrCapturedOutput).ShouldBeEmpty();
    }
    finally
    {
      await cancelCancellationTokenSource.CancelAsync();
      if (running is not null)
      {
        Text.TailRunResult tailRunResult = await running.WaitAsync(TimeSpan.FromSeconds(3));
        tailRunResult.ExitCode.ShouldBe(0);
      }

      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task FollowFromZero_Should_PrintOnlyNewBytes()
  {
    string directory = NewDirectory();
    using CancellationTokenSource cancelCancellationTokenSource = new();
    using CapturedOutput stdoutCapturedOutput = new();
    using CapturedOutput stderrCapturedOutput = new();
    Task? running = null;
    try
    {
      string path = await WriteAsync(directory, "log.txt", "a\nb\nc\n");
      Text.TailOptions tailOptions = new()
      {
        Measure = Text.TailMeasure.LastLines(0),
        Follow = true,
        FollowInterval = TimeSpan.FromMilliseconds(20),
        SaveStream = false
      };
      running = Task.Run(() =>
        Text.Direct.Tail(tailOptions, [path], Stream.Null, stdoutCapturedOutput, stderrCapturedOutput, cancelCancellationTokenSource.Token));

      await Task.Delay(100);
      await File.AppendAllTextAsync(path, "d\n");
      try
      {
        await WaitFor(() => TextOf(stdoutCapturedOutput).Contains("d\n", StringComparison.Ordinal), stdoutCapturedOutput, stderrCapturedOutput, "appended line");
      }
      catch (TimeoutException)
      {
        await File.AppendAllTextAsync(path, "e\n");
        await WaitFor(() => TextOf(stdoutCapturedOutput).Contains("e\n", StringComparison.Ordinal), stdoutCapturedOutput, stderrCapturedOutput, "later appended line");
      }

      TextOf(stdoutCapturedOutput).ShouldNotContain("a\n");
    }
    finally
    {
      await cancelCancellationTokenSource.CancelAsync();
      if (running is not null)
      {
        await running.WaitAsync(TimeSpan.FromSeconds(3));
      }

      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task FollowOnAPipe_Should_ReadUntilEof()
  {
    using PipeStream pipeStream = new("a\nb\nc\n"u8.ToArray());
    Text.TailOutput tailOutput = Text.Commands.Tail(["-fn", "1"], pipeStream, CancellationToken.None);

    tailOutput.ExitCode.ShouldBe(0);
    tailOutput.StdoutText.ShouldBe("c\n");
    tailOutput.SavedPath.ShouldBeNull();
    tailOutput.StderrText.ShouldBeEmpty();
    await Task.CompletedTask;
  }

  public static async Task MissingFollowFile_Should_ReportNoFilesRemaining()
  {
    string directory = NewDirectory();
    try
    {
      string missing = Path.Combine(directory, "gone.txt");
      using CancellationTokenSource cancelCancellationTokenSource = new();
      Text.TailOptions tailOptions = new() { Follow = true, FollowInterval = TimeSpan.FromMilliseconds(20) };
      Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [missing], Stream.Null, cancelCancellationTokenSource.Token);

      tailOutput.ExitCode.ShouldBe(1);
      tailOutput.StderrText.ShouldBe(
        $"tail: cannot open '{missing}' for reading: No such file or directory\ntail: no files remaining\n");
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  private static string NewDirectory()
  {
    string path = Path.Combine(Path.GetTempPath(), "amuru-text-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(path);
    return path;
  }

  private static async Task<string> WriteAsync(string directory, string name, string content)
  {
    string path = Path.Combine(directory, name);
    await File.WriteAllTextAsync(path, content);
    return path;
  }

  private static string TextOf(CapturedOutput capturedOutput)
  {
    return Encoding.UTF8.GetString(capturedOutput.Snapshot());
  }

  private static async Task WaitFor(Func<bool> done, CapturedOutput stdoutCapturedOutput, CapturedOutput stderrCapturedOutput, string what)
  {
    DateTime deadline = DateTime.UtcNow.AddSeconds(3);
    while (!done())
    {
      if (DateTime.UtcNow >= deadline)
      {
        throw new TimeoutException(
          what + " stdout=[" + TextOf(stdoutCapturedOutput) + "] stderr=[" + TextOf(stderrCapturedOutput) + "]");
      }

      await Task.Delay(20);
    }
  }

  private sealed class PipeStream : Stream
  {
    private readonly MemoryStream InnerMemoryStream;

    public PipeStream(byte[] data)
    {
      InnerMemoryStream = new MemoryStream(data);
    }

    public override bool CanRead => true;

    public override bool CanSeek => false;

    public override bool CanWrite => false;

    public override long Length => throw new NotSupportedException();

    public override long Position
    {
      get => throw new NotSupportedException();
      set => throw new NotSupportedException();
    }

    public override void Flush()
    {
    }

    public override int Read(byte[] buffer, int offset, int count) => InnerMemoryStream.Read(buffer, offset, count);

    public override int Read(Span<byte> buffer) => InnerMemoryStream.Read(buffer);

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        InnerMemoryStream.Dispose();
      }

      base.Dispose(disposing);
    }
  }

  private sealed class CapturedOutput : Stream
  {
    private readonly MemoryStream InnerMemoryStream = new();
    private readonly object Gate = new();

    public byte[] Snapshot()
    {
      lock (Gate)
      {
        return InnerMemoryStream.ToArray();
      }
    }

    public override bool CanRead => false;

    public override bool CanSeek => false;

    public override bool CanWrite => true;

    public override long Length => throw new NotSupportedException();

    public override long Position
    {
      get => throw new NotSupportedException();
      set => throw new NotSupportedException();
    }

    public override void Flush()
    {
    }

    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count)
    {
      lock (Gate)
      {
        InnerMemoryStream.Write(buffer, offset, count);
      }
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        InnerMemoryStream.Dispose();
      }

      base.Dispose(disposing);
    }
  }
}
}
