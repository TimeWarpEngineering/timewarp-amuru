#region Purpose
// Process-wide command path overrides: map a logical command name (e.g. "fzf") to a
// specific executable path so scripts and tests control which binary actually runs.
#endregion

#region Design
// - State is PROCESS-GLOBAL by design: a script sets overrides once at startup and they
//   apply everywhere. This is intentionally different from CommandMock's AsyncLocal scoping;
//   do not use SetCommandPath from parallel tests — use CommandMock for per-test isolation.
// - SetCommandPath: For Unix systems, we could check execute permission but File.GetAttributes doesn't
//   provide that. The actual execute check will happen when CliWrap tries to run it
#endregion

namespace TimeWarp.Amuru;

public static class CliConfiguration
{
  private static readonly Dictionary<string, string> CommandPaths = [];
  private static readonly Lock Lock = new();

  public static void SetCommandPath(string command, string path)
  {
    ArgumentNullException.ThrowIfNull(command);
    ArgumentNullException.ThrowIfNull(path);

    if (!File.Exists(path))
    {
      throw new FileNotFoundException($"The specified executable path does not exist: {path}", path);
    }

    if (!OperatingSystem.IsWindows())
    {
      try
      {
        FileAttributes fileAttributes = File.GetAttributes(path);

        if ((fileAttributes & FileAttributes.Directory) == FileAttributes.Directory)
        {
          throw new ArgumentException($"The specified path is a directory, not an executable file: {path}", nameof(path));
        }
      }
      catch (UnauthorizedAccessException)
      {
        throw new UnauthorizedAccessException($"Cannot access the specified executable: {path}");
      }
    }

    lock (Lock)
    {
      CommandPaths[command] = path;
    }
  }

  public static void ClearCommandPath(string command)
  {
    ArgumentNullException.ThrowIfNull(command);

    lock (Lock)
    {
      CommandPaths.Remove(command);
    }
  }

  public static void Reset()
  {
    lock (Lock)
    {
      CommandPaths.Clear();
    }
  }

  internal static string GetCommandPath(string command)
  {
    lock (Lock)
    {
      return CommandPaths.TryGetValue(command, out string? path) ? path : command;
    }
  }

  public static bool HasCustomPath(string command)
  {
    ArgumentNullException.ThrowIfNull(command);

    lock (Lock)
    {
      return CommandPaths.ContainsKey(command);
    }
  }

  public static IReadOnlyDictionary<string, string> AllCommandPaths
  {
    get
    {
      lock (Lock)
      {
        return new Dictionary<string, string>(CommandPaths);
      }
    }
  }
}