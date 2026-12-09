#region Purpose
// Cross-platform PATH lookup for executables.
#endregion

#region Design
// Unix matches require an execute bit (user, group, or other). That rejects non-executable
// names the way `which` does, without an access(2) check of the caller's credentials.
// Windows matches PATHEXT (then a bare name) and does not consult Unix mode.
// A name that already contains a separator is a direct path, not a PATH search.
#endregion

namespace TimeWarp.Amuru;

public static class PathResolver
{
  private static readonly char PathSeparator = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? ';' : ':';
  private static readonly bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

  public static string? ResolveExecutable(string name)
  {
    ValidateName(name);

    if (ContainsPathSeparator(name))
    {
      return IsExecutableFile(name) ? Path.GetFullPath(name) : null;
    }

    string? pathEnv = Environment.GetEnvironmentVariable("PATH");
    if (string.IsNullOrEmpty(pathEnv))
    {
      return null;
    }

    string[] pathDirs = pathEnv.Split(PathSeparator);
    string[] extensions = GetExecutableExtensions();

    foreach (string dir in pathDirs)
    {
      string? result = SearchDirectory(dir, name, extensions);
      if (result != null)
      {
        return result;
      }
    }

    return null;
  }

  public static IReadOnlyList<string> ResolveAllExecutables(string name)
  {
    ValidateName(name);

    List<string> results = new();

    if (ContainsPathSeparator(name))
    {
      if (IsExecutableFile(name))
      {
        results.Add(Path.GetFullPath(name));
      }

      return results;
    }

    string? pathEnv = Environment.GetEnvironmentVariable("PATH");
    if (string.IsNullOrEmpty(pathEnv))
    {
      return results;
    }

    string[] pathDirs = pathEnv.Split(PathSeparator);
    string[] extensions = GetExecutableExtensions();

    foreach (string dir in pathDirs)
    {
      string? result = SearchDirectory(dir, name, extensions);
      if (result != null)
      {
        results.Add(result);
      }
    }

    return results;
  }

  private static void ValidateName(string name)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      throw new ArgumentException("Executable name cannot be null or whitespace.", nameof(name));
    }
  }

  private static bool ContainsPathSeparator(string name)
  {
    return name.Contains('/', StringComparison.Ordinal) || name.Contains('\\', StringComparison.Ordinal);
  }

  private static string[] GetExecutableExtensions()
  {
    if (!IsWindows)
    {
      return Array.Empty<string>();
    }

    string? pathExt = Environment.GetEnvironmentVariable("PATHEXT");
    if (string.IsNullOrEmpty(pathExt))
    {
      return new[] { ".exe", ".cmd", ".bat", ".com" };
    }

    return pathExt.Split(';')
      .Where(static ext => !string.IsNullOrEmpty(ext))
      .ToArray();
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "PATH probing should be resilient; malformed or inaccessible path entries are intentionally skipped during executable resolution."
  )]
  private static string? SearchDirectory(string directory, string name, string[] extensions)
  {
    string fullPath;
    try
    {
      fullPath = Path.GetFullPath(directory);
    }
    catch
    {
      return null;
    }

    if (!Directory.Exists(fullPath))
    {
      return null;
    }

    if (!IsWindows)
    {
      string filePath = Path.Combine(fullPath, name);
      if (IsExecutableFile(filePath))
      {
        return filePath;
      }

      return null;
    }

    foreach (string ext in extensions)
    {
      string filePath = Path.Combine(fullPath, name + ext);
      if (File.Exists(filePath))
      {
        return filePath;
      }
    }

    string barePath = Path.Combine(fullPath, name);
    if (File.Exists(barePath))
    {
      return barePath;
    }

    return null;
  }

  private static bool IsExecutableFile(string filePath)
  {
    if (!File.Exists(filePath))
    {
      return false;
    }

    if (OperatingSystem.IsWindows())
    {
      return true;
    }

    try
    {
      UnixFileMode unixFileMode = File.GetUnixFileMode(filePath);
      const UnixFileMode executeBitsUnixFileMode =
        UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;
      return (unixFileMode & executeBitsUnixFileMode) != 0;
    }
    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or PlatformNotSupportedException)
    {
      return false;
    }
  }
}
