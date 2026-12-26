#region Purpose
// Creates the per-user folder that holds a saved stdin stream and drops old files.
#endregion

#region Design
// On Unix, Tail creates <temp>/tw-agent-streams/<user> with mode 0700 and leaves
// an existing folder's permissions unchanged. Each file name includes a UTC stamp,
// the process id, and a random suffix so two walks do not collide.
// When this process creates the shared parent, that directory is mode 01777 so other
// users can add their own folder. An existing parent is left as it is.
// Cleanup runs at most once an hour and deletes matching saved streams last written more than 24 hours ago.
// The stamp is touched before the scan so overlapping processes do not both sweep.
// A failure to create the folder, stamp, or open the file returns no stream. The caller slices without a copy.
// The copy is a FileStream whose close swallows a failed flush. A full disk flushes again
// on close, and that throw would skip deleting the partial file.
#endregion

namespace TimeWarp.Amuru.Native.Text;

internal static partial class TailStore
{
  private const UnixFileMode SharedParentModeUnixFileMode =
    UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
    | UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute
    | UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute
    | UnixFileMode.StickyBit;

  private static readonly TimeSpan CleanupInterval = TimeSpan.FromHours(1);
  private static readonly TimeSpan MaxAge = TimeSpan.FromHours(24);

  public static bool TryCreate(TailOptions tailOptions, out FileStream? fileStream, out string? path)
  {
    ArgumentNullException.ThrowIfNull(tailOptions);
    fileStream = null;
    path = null;
    string directory;
    if (string.IsNullOrWhiteSpace(tailOptions.StreamDirectory))
    {
      directory = DefaultDirectory();
      EnsureSharedParent();
    }
    else
    {
      directory = tailOptions.StreamDirectory;
    }

    try
    {
      if (OperatingSystem.IsWindows())
      {
        Directory.CreateDirectory(directory);
      }
      else
      {
        Directory.CreateDirectory(directory, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
      }

      Cleanup(directory);
      string stamp = DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmssfff'Z'", CultureInfo.InvariantCulture);
      string name = $"tail-{stamp}-{Environment.ProcessId}-{Guid.NewGuid().ToString("N")[..8]}";
      path = Path.Combine(directory, name);
      FileStreamOptions fileStreamOptions = new()
      {
        Mode = FileMode.CreateNew,
        Access = FileAccess.Write,
        Share = FileShare.Read
      };
      if (!OperatingSystem.IsWindows())
      {
        fileStreamOptions.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
      }

      fileStream = new CopyStream(path, fileStreamOptions);
      return true;
    }
    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
    {
      fileStream?.Dispose();
      fileStream = null;
      path = null;
      return false;
    }
  }

  public static string DefaultDirectory()
  {
    return Path.Combine(Path.GetTempPath(), "tw-agent-streams", Sanitize(Environment.UserName));
  }

  private static void EnsureSharedParent()
  {
    if (OperatingSystem.IsWindows())
    {
      return;
    }

    string parent = Path.Combine(Path.GetTempPath(), "tw-agent-streams");
    try
    {
      if (Directory.Exists(parent))
      {
        return;
      }

      Directory.CreateDirectory(parent);
      File.SetUnixFileMode(parent, SharedParentModeUnixFileMode);
    }
    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
    {
    }
  }

  private static void Cleanup(string directory)
  {
    string stampPath = Path.Combine(directory, ".cleanup-stamp");
    DateTime now = DateTime.UtcNow;
    try
    {
      if (File.Exists(stampPath) && now - File.GetLastWriteTimeUtc(stampPath) < CleanupInterval)
      {
        return;
      }

      File.WriteAllBytes(stampPath, []);
      File.SetLastWriteTimeUtc(stampPath, now);
      TightenFile(stampPath);
    }
    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
    {
      return;
    }

    foreach (string file in Directory.EnumerateFiles(directory, "tail-*"))
    {
      try
      {
        if (SavedName().IsMatch(Path.GetFileName(file)) && now - File.GetLastWriteTimeUtc(file) > MaxAge)
        {
          File.Delete(file);
        }
      }
      catch (IOException)
      {
      }
      catch (UnauthorizedAccessException)
      {
      }
    }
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

  [GeneratedRegex(@"\Atail-[0-9]{8}T[0-9]{9}Z-[1-9][0-9]*-[0-9a-f]{8}\z")]
  private static partial Regex SavedName();

  private sealed class CopyStream : FileStream
  {
    public CopyStream(string path, FileStreamOptions fileStreamOptions)
      : base(path, fileStreamOptions)
    {
    }

    protected override void Dispose(bool disposing)
    {
      try
      {
        base.Dispose(disposing);
      }
      catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
      {
      }
    }
  }

  private static void TightenFile(string path)
  {
    if (OperatingSystem.IsWindows())
    {
      return;
    }

    File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite);
  }
}
