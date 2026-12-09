#region Purpose
// Copies the last N lines or bytes, or the tail of a file starting at a 1-based offset.
#endregion

#region Design
// The slice is bytes. A trailing partial line counts as a line. Newline and NUL are
// the only delimiters; CR is just a byte.
// A seekable stream is sliced over [Position, Length). A last-N request seeks from
// the end of that range so a large file is not loaded whole. A pipe is read once
// from the start and only the kept window is stored.
// A pipe window that does not fit in memory spills to a 0600 file removed when the read ends.
// A saturated count (long.MaxValue) is the whole stream: a suffix such as 999Y overflows
// to that, and tail then prints every byte.
#endregion

namespace TimeWarp.Amuru.Native.Text;

internal static class TailSlice
{
  private const int BlockSize = 8192;
  private const long ByteWindowLimit = 8L * 1024 * 1024;
  private const long LineWindowLimit = 1_000_000;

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
    if (inputStream.CanSeek)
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
      if (!inputStream.CanSeek)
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

    if (inputStream.CanSeek)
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
      Spill(inputStream, stream => CopyLastBytes(stream, outputStream, count));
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

      for (int index = 0; index < read; index++)
      {
        ring[next] = buffer[index];
        next++;
        if (next == window)
        {
          next = 0;
        }

        if (filled < window)
        {
          filled++;
        }
      }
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

    if (inputStream.CanSeek)
    {
      CopyLastLinesSeekable(inputStream, outputStream, count, delimiter);
      return 0;
    }

    if (count > LineWindowLimit)
    {
      long seen = 0;
      Spill(inputStream, stream =>
      {
        seen = CountLines(stream, delimiter);
        stream.Position = 0;
        CopyLastLinesSeekable(stream, outputStream, count, delimiter);
      });
      return seen;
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
    Queue<byte[]> kept = new();
    using MemoryStream currentMemoryStream = new();
    byte[] buffer = new byte[BlockSize];
    long seen = 0;
    while (true)
    {
      int read = inputStream.Read(buffer, 0, buffer.Length);
      if (read == 0)
      {
        break;
      }

      for (int index = 0; index < read; index++)
      {
        currentMemoryStream.WriteByte(buffer[index]);
        if (buffer[index] != delimiter)
        {
          continue;
        }

        seen++;
        Keep(kept, currentMemoryStream.ToArray(), count);
        currentMemoryStream.SetLength(0);
      }
    }

    if (currentMemoryStream.Length > 0)
    {
      seen++;
      Keep(kept, currentMemoryStream.ToArray(), count);
    }

    foreach (byte[] line in kept)
    {
      outputStream.Write(line);
    }

    return seen;
  }

  private static void Keep(Queue<byte[]> kept, byte[] line, long count)
  {
    if (count == 0)
    {
      return;
    }

    kept.Enqueue(line);
    while (kept.Count > count)
    {
      kept.Dequeue();
    }
  }

  private static long CopyAllCounting(Stream inputStream, Stream outputStream, byte delimiter)
  {
    byte[] buffer = new byte[BlockSize];
    long seen = 0;
    bool any = false;
    bool endedOnDelimiter = false;
    while (true)
    {
      int read = inputStream.Read(buffer, 0, buffer.Length);
      if (read == 0)
      {
        break;
      }

      outputStream.Write(buffer, 0, read);
      for (int index = 0; index < read; index++)
      {
        any = true;
        if (buffer[index] == delimiter)
        {
          seen++;
          endedOnDelimiter = true;
        }
        else
        {
          endedOnDelimiter = false;
        }
      }
    }

    if (any && !endedOnDelimiter)
    {
      seen++;
    }

    return seen;
  }

  private static long CountLines(Stream inputStream, byte delimiter)
  {
    byte[] buffer = new byte[BlockSize];
    long seen = 0;
    bool any = false;
    bool endedOnDelimiter = false;
    while (true)
    {
      int read = inputStream.Read(buffer, 0, buffer.Length);
      if (read == 0)
      {
        break;
      }

      for (int index = 0; index < read; index++)
      {
        any = true;
        if (buffer[index] == delimiter)
        {
          seen++;
          endedOnDelimiter = true;
        }
        else
        {
          endedOnDelimiter = false;
        }
      }
    }

    if (any && !endedOnDelimiter)
    {
      seen++;
    }

    return seen;
  }

  private static void Spill(Stream inputStream, Action<Stream> copy)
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
      inputStream.CopyTo(spillFileStream);
      spillFileStream.Position = 0;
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
