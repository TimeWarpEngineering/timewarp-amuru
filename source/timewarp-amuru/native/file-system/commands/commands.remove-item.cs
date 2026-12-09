#region Purpose
// Commands API wrapper for RemoveItem that returns CommandOutput instead of throwing.
#endregion

#region Design
// Delegates to Direct.RemoveItem and maps exceptions to stderr + non-zero exit codes.
// Force on a missing path succeeds (exit 0) because Direct treats it like bash `rm -f`.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput RemoveItem(string path, bool recursive = false, bool force = false)
  {
    try
    {
      Direct.RemoveItem(path, recursive, force);
      return new CommandOutput(
        string.Empty,
        string.Empty,
        0
      );
    }
    catch (FileNotFoundException)
    {
      return new CommandOutput(
        string.Empty,
        $"RemoveItem: {path}: No such file or directory",
        1
      );
    }
    catch (DirectoryNotFoundException)
    {
      return new CommandOutput(
        string.Empty,
        $"RemoveItem: {path}: No such file or directory",
        1
      );
    }
    catch (UnauthorizedAccessException)
    {
      return new CommandOutput(
        string.Empty,
        $"RemoveItem: {path}: Permission denied",
        1
      );
    }
    catch (IOException ioException)
    {
      return new CommandOutput(
        string.Empty,
        $"RemoveItem: {path}: {ioException.Message}",
        1
      );
    }
    catch (Exception exception)
    {
      return new CommandOutput(
        string.Empty,
        $"RemoveItem: {path}: {exception.Message}",
        1
      );
    }
  }

  public static CommandOutput Rm(string path, bool recursive = false, bool force = false) =>
    RemoveItem(path, recursive, force);
}
