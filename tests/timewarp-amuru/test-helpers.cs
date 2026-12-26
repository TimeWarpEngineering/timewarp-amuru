#region Purpose
// Creates executable temporary files for tests that need a real binary path.
#endregion

#region Design
// On non-Windows the file is marked executable with chmod +x through Shell.Builder.
// Windows temp files are left as created because that host does not use the Unix execute bit.
#endregion

namespace TimeWarp.Amuru.Testing;

public static class TestHelpers
{
  public static async Task<string> CreateExecutableTempFile()
  {
    string tempFile = Path.GetTempFileName();

    if (!OperatingSystem.IsWindows())
    {
      await Shell.Builder("chmod").WithArguments("+x", tempFile).RunAsync();
    }

    return tempFile;
  }

  public static async Task<List<string>> CreateExecutableTempFiles(int count)
  {
    List<string> files = [];

    for (int i = 0; i < count; i++)
    {
      files.Add(await CreateExecutableTempFile());
    }

    return files;
  }

  public static void CleanupTempFiles(params string[] files)
  {
    ArgumentNullException.ThrowIfNull(files);
    foreach (string file in files)
    {
      if (File.Exists(file))
      {
        File.Delete(file);
      }
    }
  }

  public static async Task WithTempFiles(int count, Func<List<string>, Task> testAction)
  {
    ArgumentNullException.ThrowIfNull(testAction);
    List<string> tempFiles = await CreateExecutableTempFiles(count);

    try
    {
      await testAction(tempFiles);
    }
    finally
    {
      CleanupTempFiles([.. tempFiles]);
    }
  }

  internal static void SetStreamDirectory(Native.Text.TailOptions tailOptions, string directory)
  {
    typeof(Native.Text.TailOptions).GetProperty("StreamDirectory", BindingFlags.Instance | BindingFlags.NonPublic)!
      .SetValue(tailOptions, directory);
  }

  internal sealed class PipeStream : Stream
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

    public int EndOfInputReads { get; private set; }

    public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

    public override int Read(Span<byte> buffer)
    {
      int read = InnerMemoryStream.Read(buffer);
      if (read == 0 && !buffer.IsEmpty)
      {
        EndOfInputReads++;
      }

      return read;
    }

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
}
