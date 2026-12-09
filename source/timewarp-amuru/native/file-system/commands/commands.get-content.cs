#region Purpose
// Commands API for reading file content into a CommandOutput stdout payload.
#endregion

#region Design
// Uses synchronous File.ReadAllLines so the Commands surface stays sync and avoids
// sync-over-async. Stdout shape is lines joined with '\n', matching prior behavior.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput GetContent(string path)
  {
    try
    {
      string[] lines = File.ReadAllLines(path);

      return new CommandOutput(
        string.Join("\n", lines),
        string.Empty,
        0
      );
    }
    catch (FileNotFoundException)
    {
      return new CommandOutput(
        string.Empty,
        $"GetContent: {path}: No such file or directory",
        1
      );
    }
    catch (UnauthorizedAccessException)
    {
      return new CommandOutput(
        string.Empty,
        $"GetContent: {path}: Permission denied",
        1
      );
    }
    catch (Exception exception)
    {
      return new CommandOutput(
        string.Empty,
        $"GetContent: {path}: {exception.Message}",
        1
      );
    }
  }

  public static CommandOutput Cat(string path) => GetContent(path);
}
