#region Purpose
// Commands API wrapper for SetLocation that returns CommandOutput instead of throwing.
#endregion

#region Design
// Delegates to Direct.SetLocation. That call mutates process-global
// Environment.CurrentDirectory; concurrent relative-path work races on it.
// - SetLocation: Mutates process-global Environment.CurrentDirectory. Concurrent callers that resolve
//   relative paths race on this process-wide value.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput SetLocation(string path)
  {
    try
    {
      Direct.SetLocation(path);
      return new CommandOutput(
        string.Empty,
        string.Empty,
        0
      );
    }
    catch (DirectoryNotFoundException)
    {
      return new CommandOutput(
        string.Empty,
        $"SetLocation: {path}: No such file or directory",
        1
      );
    }
    catch (UnauthorizedAccessException)
    {
      return new CommandOutput(
        string.Empty,
        $"SetLocation: {path}: Permission denied",
        1
      );
    }
    catch (Exception exception)
    {
      return new CommandOutput(
        string.Empty,
        $"SetLocation: {path}: {exception.Message}",
        1
      );
    }
  }

  public static CommandOutput Cd(string path) => SetLocation(path);
}
