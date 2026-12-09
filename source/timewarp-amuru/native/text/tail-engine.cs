#region Purpose
// Runs Tail over file operands and stdin: headers, the slice, the stream save, and follow.
#endregion

#region Design
// File errors use GNU tail's wording and exit code 1, and the walk continues.
// A header is printed for a file that opened, including an empty file. The blank line
// between headers is written before every header after the first.
// The save runs only for a non-seekable stdin last-N-lines read. Seekable stdin is a
// redirect of a file that already exists, so it is sliced from the end and not copied.
// The save is best effort. A failure to create the store or to write the copy leaves
// stdout and the exit code alone, and a partial file is removed. The copy stream
// swallows a close that flushes again after that failed write, so this finally still
// deletes the partial file and later operands are not skipped.
// Follow polls regular files. When headers are on and the next bytes come from a
// different file, that file's header is written first. A pipe is read until it closes.
// -F is not implemented, so a replaced path is not reopened.
// - ReadStandardInput: CopyStream swallows a failed flush on close so the delete below still runs.
#endregion

namespace TimeWarp.Amuru.Native.Text;

internal static class TailEngine
{
  private const string StandardInputName = "standard input";

  public static TailRunResult Run(
    TailOptions tailOptions,
    IReadOnlyList<string> paths,
    Stream standardInputStream,
    Stream standardOutputStream,
    Stream standardErrorStream,
    CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(tailOptions);
    ArgumentNullException.ThrowIfNull(paths);
    ArgumentNullException.ThrowIfNull(standardInputStream);
    ArgumentNullException.ThrowIfNull(standardOutputStream);
    ArgumentNullException.ThrowIfNull(standardErrorStream);
    if (tailOptions.Measure.Count < 0)
    {
      throw new ArgumentOutOfRangeException(nameof(tailOptions), "The tail count cannot be negative.");
    }

    if (tailOptions.Help || tailOptions.Version)
    {
      return new TailRunResult(0, null);
    }

    IReadOnlyList<string> operands = paths.Count == 0 ? ["-"] : paths;
    foreach (string operand in operands)
    {
      ArgumentNullException.ThrowIfNull(operand);
    }

    bool headers = tailOptions.Headers switch
    {
      TailHeaders.Always => true,
      TailHeaders.Never => false,
      _ => operands.Count > 1
    };
    byte delimiter = tailOptions.ZeroTerminated ? (byte)0 : (byte)'\n';
    bool fileOperand = false;
    foreach (string operand in operands)
    {
      if (operand != "-")
      {
        fileOperand = true;
        break;
      }
    }

    if (tailOptions.Follow && fileOperand && !cancellationToken.CanBeCanceled)
    {
      throw new ArgumentException("Follow requires a cancellation token.", nameof(cancellationToken));
    }

    if (tailOptions.FollowInterval < TimeSpan.Zero)
    {
      throw new ArgumentOutOfRangeException(nameof(tailOptions), "The follow interval cannot be negative.");
    }

    RunState runState = new(headers);
    if (!tailOptions.Follow)
    {
      foreach (string operand in operands)
      {
        if (operand == "-")
        {
          ReadStandardInput(tailOptions, standardInputStream, standardOutputStream, standardErrorStream, delimiter, runState);
        }
        else
        {
          ReadFile(operand, tailOptions, standardOutputStream, standardErrorStream, delimiter, runState, follow: null);
        }
      }

      return new TailRunResult(runState.Failed ? 1 : 0, runState.SavedPath);
    }

    List<FollowedFile> followed = [];
    FollowedFile? openedFollowedFile = null;
    try
    {
      foreach (string operand in operands)
      {
        if (operand == "-")
        {
          ReadStandardInput(tailOptions, standardInputStream, standardOutputStream, standardErrorStream, delimiter, runState);
          continue;
        }

        openedFollowedFile = ReadFile(operand, tailOptions, standardOutputStream, standardErrorStream, delimiter, runState, follow: followed);
        if (openedFollowedFile is not null)
        {
          followed.Add(openedFollowedFile);
          openedFollowedFile = null;
        }
      }

      if (fileOperand && followed.Count == 0)
      {
        WriteText(standardErrorStream, "tail: no files remaining\n");
        runState.Failed = true;
        return new TailRunResult(1, runState.SavedPath);
      }

      if (followed.Count == 0)
      {
        return new TailRunResult(runState.Failed ? 1 : 0, runState.SavedPath);
      }

      Poll(followed, standardOutputStream, standardErrorStream, runState, tailOptions.FollowInterval, cancellationToken);
      return new TailRunResult(runState.Failed ? 1 : 0, runState.SavedPath);
    }
    finally
    {
      openedFollowedFile?.Dispose();
      foreach (FollowedFile followedFile in followed)
      {
        followedFile.Dispose();
      }
    }
  }

  private static void ReadStandardInput(
    TailOptions tailOptions,
    Stream standardInputStream,
    Stream standardOutputStream,
    Stream standardErrorStream,
    byte delimiter,
    RunState runState)
  {
    bool save = tailOptions.SaveStream
      && !tailOptions.Follow
      && !tailOptions.Measure.FromStart
      && tailOptions.Measure.Unit == TailUnit.Lines
      && !standardInputStream.CanSeek;
    if (save && tailOptions.SaveLimit <= 0)
    {
      throw new ArgumentOutOfRangeException(nameof(tailOptions), "The save limit must be positive.");
    }

    FileStream? savedFileStream = null;
    TailCaptureStream? tailCaptureStream = null;
    string? path = null;
    bool keep = false;
    Stream sourceStream = standardInputStream;
    try
    {
      if (save
        && TailStore.TryCreate(tailOptions, out FileStream? createdFileStream, out string? createdPath)
        && createdFileStream is not null
        && createdPath is not null)
      {
        savedFileStream = createdFileStream;
        path = createdPath;
        tailCaptureStream = new TailCaptureStream(standardInputStream, savedFileStream, tailOptions.SaveLimit);
        sourceStream = tailCaptureStream;
      }
      else
      {
        save = false;
      }

      WriteHeader(standardOutputStream, StandardInputName, runState);
      long seen = TailSlice.Copy(sourceStream, standardOutputStream, tailOptions.Measure, delimiter);
      if (!save || path is null || savedFileStream is null || tailCaptureStream is null)
      {
        return;
      }

      if (tailCaptureStream.Failed || !TryFlush(savedFileStream))
      {
        return;
      }

      bool cut = seen > tailOptions.Measure.Count;
      if (!cut && !tailCaptureStream.Capped)
      {
        return;
      }

      string limitNote = tailCaptureStream.Capped ? LimitNote(tailOptions.SaveLimit) : string.Empty;
      string count = tailOptions.Measure.Count.ToString(CultureInfo.InvariantCulture);
      string total = seen.ToString(CultureInfo.InvariantCulture);
      WriteText(
        standardErrorStream,
        $"tail: showed last {count} of {total} lines; full output: {path}{limitNote}\n");
      keep = true;
      runState.SavedPath = path;
    }
    catch (IOException ioException)
    {
      runState.Failed = true;
      WriteText(standardErrorStream, $"tail: error reading '{StandardInputName}': {ioException.Message}\n");
    }
    finally
    {
      tailCaptureStream?.Dispose();
      savedFileStream?.Dispose();
      if (save && !keep && path is not null)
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
  }

  private static FollowedFile? ReadFile(
    string path,
    TailOptions tailOptions,
    Stream standardOutputStream,
    Stream standardErrorStream,
    byte delimiter,
    RunState runState,
    List<FollowedFile>? follow)
  {
    if (Directory.Exists(path))
    {
      runState.Failed = true;
      WriteText(standardErrorStream, $"tail: error reading '{path}': Is a directory\n");
      return null;
    }

    FileStream? fileStream = null;
    bool opened = false;
    try
    {
      fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
      opened = true;
      WriteHeader(standardOutputStream, path, runState);
      long marker = fileStream.Length;
      TailSlice.Copy(fileStream, standardOutputStream, tailOptions.Measure, delimiter);
      if (follow is null)
      {
        return null;
      }

      long position = fileStream.Position < marker ? marker : fileStream.Position;
      FollowedFile ownedFollowedFile = new(fileStream, path, position);
      fileStream = null;
      return ownedFollowedFile;
    }
    catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException or UnauthorizedAccessException or IOException)
    {
      runState.Failed = true;
      WriteText(
        standardErrorStream,
        opened
          ? $"tail: error reading '{path}': {exception.Message}\n"
          : OpenError(path, exception));
      return null;
    }
    finally
    {
      fileStream?.Dispose();
    }
  }

  private static void Poll(
    List<FollowedFile> followed,
    Stream standardOutputStream,
    Stream standardErrorStream,
    RunState runState,
    TimeSpan interval,
    CancellationToken cancellationToken)
  {
    while (!cancellationToken.IsCancellationRequested)
    {
      foreach (FollowedFile followedFile in followed)
      {
        try
        {
          long length = followedFile.FileStream.Length;
          if (length < followedFile.Position)
          {
            WriteText(standardErrorStream, $"tail: {followedFile.Path}: file truncated\n");
            followedFile.FileStream.Position = 0;
            WriteFollowHeader(standardOutputStream, followedFile.Path, runState);
            CopyAmount(followedFile.FileStream, standardOutputStream, length);
            followedFile.Position = followedFile.FileStream.Position;
          }
          else if (length > followedFile.Position)
          {
            followedFile.FileStream.Position = followedFile.Position;
            WriteFollowHeader(standardOutputStream, followedFile.Path, runState);
            CopyAmount(followedFile.FileStream, standardOutputStream, length - followedFile.Position);
            followedFile.Position = followedFile.FileStream.Position;
          }
        }
        catch (IOException)
        {
        }
      }

      if (Wait(interval, cancellationToken))
      {
        return;
      }
    }
  }

  private static void CopyAmount(Stream inputStream, Stream outputStream, long count)
  {
    byte[] buffer = new byte[8192];
    while (count > 0)
    {
      int asked = (int)Math.Min(buffer.Length, count);
      int read = inputStream.Read(buffer, 0, asked);
      if (read == 0)
      {
        return;
      }

      outputStream.Write(buffer, 0, read);
      count -= read;
    }
  }

  private static bool Wait(TimeSpan interval, CancellationToken cancellationToken)
  {
    if (interval <= TimeSpan.Zero)
    {
      return cancellationToken.IsCancellationRequested;
    }

    return cancellationToken.WaitHandle.WaitOne(interval);
  }

  private static void WriteFollowHeader(Stream outputStream, string name, RunState runState)
  {
    if (!runState.Headers || runState.LastName == name)
    {
      return;
    }

    WriteHeader(outputStream, name, runState);
  }

  private static bool TryFlush(FileStream fileStream)
  {
    try
    {
      fileStream.Flush();
      return true;
    }
    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
    {
      return false;
    }
  }

  private static void WriteHeader(Stream outputStream, string name, RunState runState)
  {
    if (!runState.Headers)
    {
      return;
    }

    if (runState.Started)
    {
      WriteText(outputStream, "\n");
    }

    runState.Started = true;
    runState.LastName = name;
    WriteText(outputStream, $"==> {name} <==\n");
  }

  private static string OpenError(string path, Exception exception)
  {
    if (exception is FileNotFoundException or DirectoryNotFoundException)
    {
      return $"tail: cannot open '{path}' for reading: No such file or directory\n";
    }

    if (exception is UnauthorizedAccessException)
    {
      return $"tail: cannot open '{path}' for reading: Permission denied\n";
    }

    if (exception.Message.Contains("denied", StringComparison.OrdinalIgnoreCase))
    {
      return $"tail: cannot open '{path}' for reading: Permission denied\n";
    }

    if (exception.Message.Contains("directory", StringComparison.OrdinalIgnoreCase))
    {
      return $"tail: error reading '{path}': Is a directory\n";
    }

    return $"tail: error reading '{path}': {exception.Message}\n";
  }

  private static string LimitNote(long limit)
  {
    if (limit == TailOptions.DefaultSaveLimit)
    {
      return " (stopped at 64 MiB)";
    }

    return " (stopped at " + limit.ToString(CultureInfo.InvariantCulture) + " bytes)";
  }

  private static void WriteText(Stream stream, string text)
  {
    byte[] bytes = Encoding.UTF8.GetBytes(text);
    stream.Write(bytes);
  }

  private sealed class RunState
  {
    public RunState(bool headers)
    {
      Headers = headers;
    }

    public bool Headers { get; }

    public bool Started { get; set; }

    public string? LastName { get; set; }

    public bool Failed { get; set; }

    public string? SavedPath { get; set; }
  }

  private sealed class FollowedFile : IDisposable
  {
    public FollowedFile(FileStream fileStream, string path, long position)
    {
      FileStream = fileStream;
      Path = path;
      Position = position;
    }

    public FileStream FileStream { get; }

    public string Path { get; }

    public long Position { get; set; }

    public void Dispose() => FileStream.Dispose();
  }
}
