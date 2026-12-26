#!/usr/bin/env -S dotnet --

#region Purpose
// A cut pipe is saved. An uncut pipe is not. The save stays private and ages out.
#endregion

#region Design
// Pipe cases use a non-seekable stream so the save runs. StreamDirectory keeps those
// files out of the real per-user folder. The default-folder case touches .cleanup-stamp
// first so the hourly sweep does not delete anyone else's files.
// An unwritable store still prints the slice and exits 0.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TextTailSave_
{
using System.Globalization;
using System.Text;
using Text = TimeWarp.Amuru.Native.Text;

[TestTag("Native")]
public class Save_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Save_Given_>();

  public static async Task PipeCapture_Should_KeepOnlyTheSliceOnStdout()
  {
    HoldDefaultCleanup();
    string? saved = null;
    try
    {
      using PipeStream pipeStream = new(Lines(100));
      Text.TailOutput tailOutput = Text.Commands.Tail(["-1"], pipeStream, CancellationToken.None);
      saved = tailOutput.SavedPath;

      tailOutput.ExitCode.ShouldBe(0);
      tailOutput.StdoutText.ShouldBe("100\n");
      tailOutput.StdoutText.ShouldNotContain("full output");
      tailOutput.StderrText.ShouldContain("tail: showed last 1 of 100 lines; full output: ");
      tailOutput.SavedPath.ShouldNotBeNull();
      File.Exists(tailOutput.SavedPath).ShouldBeTrue();
      Path.GetFileName(tailOutput.SavedPath).ShouldMatch(@"^tail-\d{8}T\d{9}Z-\d+-[0-9a-f]{8}$");
      tailOutput.SavedPath.ShouldStartWith(DefaultStreamDirectory());
    }
    finally
    {
      if (saved is not null && File.Exists(saved))
      {
        File.Delete(saved);
      }
    }
  }

  public static async Task UncutPipe_Should_DeleteTheSavedFile()
  {
    string directory = NewDirectory();
    try
    {
      using PipeStream pipeStream = new("a\nb\nc\n"u8.ToArray());
      Text.TailOptions tailOptions = Options(directory, Text.TailMeasure.LastLines(10));
      Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [], pipeStream, CancellationToken.None);

      tailOutput.ExitCode.ShouldBe(0);
      tailOutput.StdoutText.ShouldBe("a\nb\nc\n");
      tailOutput.StderrText.ShouldBeEmpty();
      tailOutput.SavedPath.ShouldBeNull();
      Directory.EnumerateFiles(directory, "tail-*").ShouldBeEmpty();
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task UnwritableStore_Should_StillPrintTheSlice()
  {
    string directory = NewDirectory();
    try
    {
      string blocker = Path.Combine(directory, "not-a-directory");
      await File.WriteAllBytesAsync(blocker, "x"u8.ToArray());
      string store = Path.Combine(blocker, "streams");
      using PipeStream pipeStream = new(Lines(20));
      Text.TailOptions tailOptions = Options(store, Text.TailMeasure.LastLines(1));
      Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [], pipeStream, CancellationToken.None);

      tailOutput.ExitCode.ShouldBe(0);
      tailOutput.StdoutText.ShouldBe("20\n");
      tailOutput.StderrText.ShouldBeEmpty();
      tailOutput.SavedPath.ShouldBeNull();
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task DeniedStore_Should_StillPrintTheSlice()
  {
    if (OperatingSystem.IsWindows())
    {
      return;
    }

    string directory = NewDirectory();
    try
    {
      File.SetUnixFileMode(directory, UnixFileMode.UserRead | UnixFileMode.UserExecute);
      string store = Path.Combine(directory, "streams");
      try
      {
        Directory.CreateDirectory(store);
        return;
      }
      catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
      {
      }

      using PipeStream pipeStream = new(Lines(20));
      Text.TailOptions tailOptions = Options(store, Text.TailMeasure.LastLines(1));
      Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [], pipeStream, CancellationToken.None);

      tailOutput.ExitCode.ShouldBe(0);
      tailOutput.StdoutText.ShouldBe("20\n");
      tailOutput.StderrText.ShouldBeEmpty();
      tailOutput.SavedPath.ShouldBeNull();
    }
    finally
    {
      File.SetUnixFileMode(directory, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task SaveDisabled_Should_DropTheNoteAndTheFile()
  {
    string directory = NewDirectory();
    try
    {
      using PipeStream pipeStream = new(Lines(20));
      Text.TailOptions tailOptions = Options(directory, Text.TailMeasure.LastLines(1)) with { SaveStream = false };
      Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [], pipeStream, CancellationToken.None);

      tailOutput.StdoutText.ShouldBe("20\n");
      tailOutput.StderrText.ShouldBeEmpty();
      tailOutput.SavedPath.ShouldBeNull();
      Directory.EnumerateFiles(directory, "tail-*").ShouldBeEmpty();
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task SaveCap_Should_StopAndSaySo()
  {
    string directory = NewDirectory();
    try
    {
      using PipeStream pipeStream = new(Lines(40));
      Text.TailOptions tailOptions = Options(directory, Text.TailMeasure.LastLines(1)) with { SaveLimit = 32 };
      Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [], pipeStream, CancellationToken.None);

      tailOutput.StdoutText.ShouldBe("40\n");
      tailOutput.StderrText.ShouldContain("tail: showed last 1 of 40 lines; full output: ");
      tailOutput.StderrText.ShouldContain(" (stopped at 32 bytes)\n");
      tailOutput.SavedPath.ShouldNotBeNull();
      new FileInfo(tailOutput.SavedPath).Length.ShouldBe(32);
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task SavedNames_Should_Differ()
  {
    string directory = NewDirectory();
    try
    {
      using PipeStream firstPipeStream = new(Lines(5));
      using PipeStream secondPipeStream = new(Lines(5));
      Text.TailOptions tailOptions = Options(directory, Text.TailMeasure.LastLines(1));
      Text.TailOutput leftTailOutput = Text.Commands.Tail(tailOptions, [], firstPipeStream, CancellationToken.None);
      Text.TailOutput rightTailOutput = Text.Commands.Tail(tailOptions, [], secondPipeStream, CancellationToken.None);

      leftTailOutput.SavedPath.ShouldNotBeNull();
      rightTailOutput.SavedPath.ShouldNotBeNull();
      leftTailOutput.SavedPath.ShouldNotBe(rightTailOutput.SavedPath);
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task UnixModes_Should_BePrivate()
  {
    if (OperatingSystem.IsWindows())
    {
      return;
    }

    string directory = NewDirectory();
    Directory.Delete(directory);
    try
    {
      using PipeStream pipeStream = new(Lines(5));
      Text.TailOptions tailOptions = Options(directory, Text.TailMeasure.LastLines(1));
      Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [], pipeStream, CancellationToken.None);

      tailOutput.SavedPath.ShouldNotBeNull();
      File.GetUnixFileMode(directory).ShouldBe(
        UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
      File.GetUnixFileMode(tailOutput.SavedPath).ShouldBe(UnixFileMode.UserRead | UnixFileMode.UserWrite);
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task LongUncutLine_Should_SpillWithoutASaveNote()
  {
    string directory = NewDirectory();
    try
    {
      byte[] data = new byte[9 * 1024 * 1024];
      data[^1] = 42;
      using PipeStream pipeStream = new(data);
      Text.TailOptions tailOptions = Options(directory, Text.TailMeasure.LastLines(1)) with { SaveLimit = 32 };
      Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [], pipeStream, CancellationToken.None);
      tailOutput.Stdout.Span.SequenceEqual(data).ShouldBeTrue();
      tailOutput.SavedPath.ShouldBeNull();
      tailOutput.StderrText.ShouldBeEmpty();
      Directory.EnumerateFiles(directory, "tail-*").ShouldBeEmpty();
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task OldSavedFiles_Should_BeDeletedWhenTheStampIsDue()
  {
    string directory = NewDirectory();
    try
    {
      string stale = Path.Combine(directory, "tail-20250101T000000000Z-123-abcd1234");
      await File.WriteAllBytesAsync(stale, "old"u8.ToArray());
      File.SetLastWriteTimeUtc(stale, DateTime.UtcNow.AddHours(-25));
      string unrelated = Path.Combine(directory, "tail-notes.txt");
      await File.WriteAllTextAsync(unrelated, "keep");
      File.SetLastWriteTimeUtc(unrelated, DateTime.UtcNow.AddHours(-25));
      UnixFileMode directoryUnixFileMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute | UnixFileMode.GroupExecute;
      if (!OperatingSystem.IsWindows())
      {
        File.SetUnixFileMode(directory, directoryUnixFileMode);
      }

      string stamp = Path.Combine(directory, ".cleanup-stamp");
      await File.WriteAllBytesAsync(stamp, []);
      File.SetLastWriteTimeUtc(stamp, DateTime.UtcNow.AddHours(-2));

      using PipeStream pipeStream = new(Lines(5));
      Text.TailOptions tailOptions = Options(directory, Text.TailMeasure.LastLines(1));
      Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [], pipeStream, CancellationToken.None);

      tailOutput.SavedPath.ShouldNotBeNull();
      File.Exists(stale).ShouldBeFalse();
      File.Exists(unrelated).ShouldBeTrue();
      if (!OperatingSystem.IsWindows())
      {
        File.GetUnixFileMode(directory).ShouldBe(directoryUnixFileMode);
      }

      File.Exists(tailOutput.SavedPath).ShouldBeTrue();
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task RecentStamp_Should_SkipCleanup()
  {
    string directory = NewDirectory();
    try
    {
      string stale = Path.Combine(directory, "tail-20250101T000000000Z-123-abcd1234");
      await File.WriteAllBytesAsync(stale, "old"u8.ToArray());
      File.SetLastWriteTimeUtc(stale, DateTime.UtcNow.AddHours(-25));
      string stamp = Path.Combine(directory, ".cleanup-stamp");
      await File.WriteAllBytesAsync(stamp, []);
      File.SetLastWriteTimeUtc(stamp, DateTime.UtcNow.AddMinutes(-10));

      using PipeStream pipeStream = new(Lines(5));
      Text.TailOptions tailOptions = Options(directory, Text.TailMeasure.LastLines(1));
      Text.Commands.Tail(tailOptions, [], pipeStream, CancellationToken.None);

      File.Exists(stale).ShouldBeTrue();
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task SeekableInput_Should_ReadFromTheEnd()
  {
    byte[] payload = Lines(30_000);
    using CountingStream inputCountingStream = new(payload);
    Text.TailOptions tailOptions = new()
    {
      Measure = Text.TailMeasure.LastLines(2),
      SaveStream = false
    };
    Text.TailOutput tailOutput = Text.Commands.Tail(tailOptions, [], inputCountingStream, CancellationToken.None);

    tailOutput.StdoutText.ShouldBe("29999\n30000\n");
    inputCountingStream.PrefixReads.ShouldBe(0);
    await Task.CompletedTask;
  }

  public static async Task HelpAndVersion_Should_PrintNothing()
  {
    Text.TailOutput helpTailOutput = Text.Commands.Tail(["--help", "-x"]);
    helpTailOutput.ExitCode.ShouldBe(0);
    helpTailOutput.Stdout.Length.ShouldBe(0);
    helpTailOutput.Stderr.Length.ShouldBe(0);

    Text.TailOutput versionTailOutput = Text.Commands.Tail(["--version"]);
    versionTailOutput.ExitCode.ShouldBe(0);
    versionTailOutput.Stdout.Length.ShouldBe(0);

    Text.TailOutput unknownTailOutput = Text.Commands.Tail(["-x"]);
    unknownTailOutput.ExitCode.ShouldBe(1);
    unknownTailOutput.StderrText.ShouldContain("Supported forms:");
    await Task.CompletedTask;
  }

  private static Text.TailOptions Options(string directory, Text.TailMeasure tailMeasure)
  {
    Text.TailOptions tailOptions = new() { Measure = tailMeasure, SaveStream = true };
    SetStreamDirectory(tailOptions, directory);
    return tailOptions;
  }

  private static byte[] Lines(int count)
  {
    using MemoryStream memoryStream = new();
    for (int line = 1; line <= count; line++)
    {
      memoryStream.Write(Encoding.UTF8.GetBytes(line.ToString(CultureInfo.InvariantCulture)));
      memoryStream.WriteByte((byte)'\n');
    }

    return memoryStream.ToArray();
  }

  private static string NewDirectory()
  {
    string path = Path.Combine(Path.GetTempPath(), "amuru-text-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(path);
    return path;
  }

  private static string DefaultStreamDirectory()
  {
    return Path.Combine(Path.GetTempPath(), "tw-agent-streams", Sanitize(Environment.UserName));
  }

  private static void HoldDefaultCleanup()
  {
    string directory = DefaultStreamDirectory();
    Directory.CreateDirectory(directory);
    string stamp = Path.Combine(directory, ".cleanup-stamp");
    File.WriteAllBytes(stamp, []);
    File.SetLastWriteTimeUtc(stamp, DateTime.UtcNow);
  }

  private static string Sanitize(string name)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      return "unknown";
    }

    char[] chars = name.ToCharArray();
    for (int index = 0; index < chars.Length; index++)
    {
      if (chars[index] is '/' or '\\' or ':' or '\0')
      {
        chars[index] = '_';
      }
    }

    return new string(chars);
  }

  private sealed class CountingStream : MemoryStream
  {
    public CountingStream(byte[] data)
      : base(data, writable: false)
    {
    }

    public int PrefixReads { get; private set; }

    public override int Read(byte[] buffer, int offset, int count)
    {
      Note();
      return base.Read(buffer, offset, count);
    }

    public override int Read(Span<byte> buffer)
    {
      Note();
      return base.Read(buffer);
    }

    private void Note()
    {
      if (Position < Length / 2)
      {
        PrefixReads++;
      }
    }
  }
}
}
