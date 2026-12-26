#region Purpose
// Copies the last N lines or bytes, or the tail of a file starting at a 1-based offset.
#endregion

#region Design
// The slice is bytes. A trailing partial line counts as a line. Newline and NUL are
// the only delimiters; CR is just a byte.
// A seekable stream is sliced over [Position, Length). A last-N request seeks from
// the end of that range so a large file is not loaded whole. A pipe is read once
// from the start and only the kept window is stored.
// Keep the block containing the delimiter before the first requested line. A line
// can start in the middle of that block and continue across any number of blocks.
// A pipe window that does not fit in memory spills to a 0600 file removed when the read ends.
// A saturated count (long.MaxValue) is the whole stream: a suffix such as 999Y overflows
// to that, and tail then prints every byte.
#endregion

namespace TimeWarp.Amuru.Native.Text;

internal static class TailSlice
{
  private const int BlockSize = 8192;
  private const long ByteWindowLimit = 8L * 1024 * 1024;
  private static bool UseSeek(Stream inputStream) => inputStream.CanSeek && inputStream.Length > BlockSize;

  public static long Copy(Stream inputStream, Stream outputStream, TailMeasure tailMeasure, byte delimiter)
  {
    ArgumentNullException.ThrowIfNull(inputStream);
    ArgumentNullException.ThrowIfNull(outputStream);
    if (tailMeasure.Count < 0)
    {
      throw new ArgumentOutOfRangeException(nameof(tailMeasure), "The tail count cannot be negative.");
    }

    if (tailMeasure.FromStart)
    {
      if (tailMeasure.Unit == TailUnit.Bytes)
      {
        CopyFromByte(inputStream, outputStream, tailMeasure.Count);
      }
      else
      {
        CopyFromLine(inputStream, outputStream, tailMeasure.Count, delimiter);
      }

      return 0;
    }

    if (tailMeasure.Unit == TailUnit.Bytes)
    {
      CopyLastBytes(inputStream, outputStream, tailMeasure.Count);
      return 0;
    }

    return CopyLastLines(inputStream, outputStream, tailMeasure.Count, delimiter);
  }

  private static void CopyFromByte(Stream inputStream, Stream outputStream, long count)
  {
    long skip = count == 0 ? 0 : count - 1;
    if (UseSeek(inputStream))
    {
      long start = inputStream.Position;
      long length = inputStream.Length;
      if (start >= length || skip >= length - start)
      {
        return;
      }

      inputStream.Position = start + skip;
      inputStream.CopyTo(outputStream);
      return;
    }

    byte[] buffer = new byte[BlockSize];
    while (skip > 0)
    {
      int asked = (int)Math.Min(buffer.Length, skip);
      int read = inputStream.Read(buffer, 0, asked);
      if (read == 0)
      {
        return;
      }

      skip -= read;
    }

    inputStream.CopyTo(outputStream);
  }

  private static void CopyFromLine(Stream inputStream, Stream outputStream, long count, byte delimiter)
  {
    long skip = count == 0 ? 0 : count - 1;
    if (skip == 0)
    {
      inputStream.CopyTo(outputStream);
      return;
    }

    byte[] buffer = new byte[BlockSize];
    long seen = 0;
    while (true)
    {
      int read = inputStream.Read(buffer, 0, buffer.Length);
      if (read == 0)
      {
        return;
      }

      for (int index = 0; index < read; index++)
      {
        if (buffer[index] != delimiter)
        {
          continue;
        }

        seen++;
        if (seen == skip)
        {
          int from = index + 1;
          if (from < read)
          {
            outputStream.Write(buffer, from, read - from);
          }

          inputStream.CopyTo(outputStream);
          return;
        }
      }
    }
  }

  private static void CopyLastBytes(Stream inputStream, Stream outputStream, long count)
  {
    if (count == 0)
    {
      if (!UseSeek(inputStream))
      {
        Drain(inputStream);
      }

      return;
    }

    if (count == long.MaxValue)
    {
      inputStream.CopyTo(outputStream);
      return;
    }

    if (UseSeek(inputStream))
    {
      long start = inputStream.Position;
      long length = inputStream.Length;
      if (start >= length)
      {
        return;
      }

      inputStream.Position = Math.Max(start, length - count);
      inputStream.CopyTo(outputStream);
      return;
    }

    if (count > ByteWindowLimit)
    {
      Spill(stream =>
      {
        inputStream.CopyTo(stream);
        stream.Position = Math.Max(0, stream.Length - count);
        stream.CopyTo(outputStream);
      });
      return;
    }

    int window = (int)count;
    byte[] ring = new byte[window];
    byte[] buffer = new byte[BlockSize];
    int filled = 0;
    int next = 0;
    while (true)
    {
      int read = inputStream.Read(buffer, 0, buffer.Length);
      if (read == 0)
      {
        break;
      }

      ReadOnlySpan<byte> incoming = buffer.AsSpan(Math.Max(0, read - window), Math.Min(read, window));
      int first = Math.Min(incoming.Length, window - next);
      incoming[..first].CopyTo(ring.AsSpan(next));
      incoming[first..].CopyTo(ring);
      next = (next + incoming.Length) % window;
      filled = Math.Min(filled + incoming.Length, window);
    }

    if (filled < window)
    {
      outputStream.Write(ring, 0, filled);
      return;
    }

    outputStream.Write(ring, next, window - next);
    if (next > 0)
    {
      outputStream.Write(ring, 0, next);
    }
  }

  private static long CopyLastLines(Stream inputStream, Stream outputStream, long count, byte delimiter)
  {
    if (count == long.MaxValue)
    {
      return CopyAllCounting(inputStream, outputStream, delimiter);
    }

    if (UseSeek(inputStream))
    {
      CopyLastLinesSeekable(inputStream, outputStream, count, delimiter);
      return 0;
    }

    if (count == 0)
    {
      return CopyAllCounting(inputStream, Stream.Null, delimiter);
    }

    return CopyLastLinesForward(inputStream, outputStream, count, delimiter);
  }

  private static void CopyLastLinesSeekable(Stream inputStream, Stream outputStream, long count, byte delimiter)
  {
    if (count == 0)
    {
      return;
    }

    long length = inputStream.Length;
    long start = inputStream.Position;
    if (length <= start)
    {
      return;
    }

    byte[] block = new byte[BlockSize];
    long position = length;
    bool skipTerminator = ReadByteAt(inputStream, length - 1) == delimiter;
    long found = 0;
    while (position > start)
    {
      int size = (int)Math.Min(block.Length, position - start);
      position -= size;
      inputStream.Position = position;
      ReadExactly(inputStream, block, size);
      for (int index = size - 1; index >= 0; index--)
      {
        if (block[index] != delimiter)
        {
          continue;
        }

        if (skipTerminator)
        {
          skipTerminator = false;
          continue;
        }

        found++;
        if (found == count)
        {
          inputStream.Position = position + index + 1;
          inputStream.CopyTo(outputStream);
          return;
        }
      }
    }

    inputStream.Position = start;
    inputStream.CopyTo(outputStream);
  }

  private static long CopyLastLinesForward(Stream inputStream, Stream outputStream, long count, byte delimiter)
  {
    Queue<(byte[] Buffer, int Size, int Delimiters)> kept = new();
    byte[] buffer = new byte[BlockSize];
    long total = 0;
    int retained = 0;
    bool partial = false;
    while (true)
    {
      int read = inputStream.ReadAtLeast(buffer, BlockSize, throwOnEndOfStream: false);
      if (read == 0)
      {
        break;
      }

      int delimiters = buffer.AsSpan(0, read).Count(delimiter);
      partial = buffer[read - 1] != delimiter;
      total += delimiters;
      retained += delimiters;
      kept.Enqueue((buffer, read, delimiters));
      byte[]? reusable = null;
      while (kept.TryPeek(out (byte[] Buffer, int Size, int Delimiters) oldest)
        && retained - oldest.Delimiters + (partial ? 1 : 0) > count)
      {
        reusable = kept.Dequeue().Buffer;
        retained -= oldest.Delimiters;
      }

      if (kept.Count * BlockSize > ByteWindowLimit)
      {
        Spill(stream =>
        {
          foreach ((byte[] bytes, int size, _) in kept)
          {
            stream.Write(bytes, 0, size);
          }

          total += CopyAllCounting(inputStream, stream, delimiter, partial);
          stream.Position = 0;
          CopyLastLinesSeekable(stream, outputStream, count, delimiter);
        });
        return total;
      }

      buffer = reusable ?? new byte[BlockSize];
    }

    long skip = retained + (partial ? 1 : 0) - count;
    foreach ((byte[] bytes, int size, int delimiters) in kept)
    {
      if (skip > delimiters)
      {
        skip -= delimiters;
        continue;
      }

      ReadOnlySpan<byte> remaining = bytes.AsSpan(0, size);
      while (skip > 0)
      {
        remaining = remaining[(remaining.IndexOf(delimiter) + 1)..];
        skip--;
      }

      outputStream.Write(remaining);
    }

    return total + (partial ? 1 : 0);
  }

  private static long CopyAllCounting(Stream inputStream, Stream outputStream, byte delimiter, bool partial = false)
  {
    byte[] buffer = new byte[BlockSize];
    long seen = 0;
    int read;
    while ((read = inputStream.Read(buffer, 0, buffer.Length)) > 0)
    {
      outputStream.Write(buffer, 0, read);
      seen += buffer.AsSpan(0, read).Count(delimiter);
      partial = buffer[read - 1] != delimiter;
    }

    return seen + (partial ? 1 : 0);
  }

  private static void Spill(Action<Stream> copy)
  {
    string path = Path.Combine(Path.GetTempPath(), "amuru-tail-spill-" + Guid.NewGuid().ToString("N"));
    try
    {
      FileStreamOptions fileStreamOptions = new()
      {
        Mode = FileMode.CreateNew,
        Access = FileAccess.ReadWrite,
        Share = FileShare.None,
        Options = FileOptions.DeleteOnClose
      };
      if (!OperatingSystem.IsWindows())
      {
        fileStreamOptions.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
      }

      using FileStream spillFileStream = new(path, fileStreamOptions);
      copy(spillFileStream);
    }
    finally
    {
      try
      {
        File.Delete(path);
      }
      catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
      {
      }
    }
  }

  private static void Drain(Stream inputStream)
  {
    byte[] buffer = new byte[BlockSize];
    while (inputStream.Read(buffer, 0, buffer.Length) > 0)
    {
    }
  }

  private static byte ReadByteAt(Stream stream, long position)
  {
    stream.Position = position;
    int value = stream.ReadByte();
    if (value < 0)
    {
      throw new EndOfStreamException("The file ended while tail was reading it.");
    }

    return (byte)value;
  }

  private static void ReadExactly(Stream stream, byte[] buffer, int count)
  {
    int offset = 0;
    while (offset < count)
    {
      int read = stream.Read(buffer, offset, count - offset);
      if (read == 0)
      {
        throw new EndOfStreamException("The file ended while tail was reading it.");
      }

      offset += read;
    }
  }
}
