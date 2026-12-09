#region Purpose
// Commands API for TestPath: exit 0 when the path exists, exit 1 otherwise.
#endregion

#region Design
// Matches bash `test -e` / `test -f` / `test -d`: empty stdout, Success is the boolean.
// Delegates to Direct.TestPath so malformed paths are non-existent, not errors.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  public static CommandOutput TestPath(string path)
  {
    bool exists = Direct.TestPath(path);
    return new CommandOutput(string.Empty, string.Empty, exists ? 0 : 1);
  }

  public static CommandOutput TestPath(string path, ItemType itemType)
  {
    bool exists = Direct.TestPath(path, itemType);
    return new CommandOutput(string.Empty, string.Empty, exists ? 0 : 1);
  }

  public static CommandOutput Test(string path) => TestPath(path);

  public static CommandOutput Test(string path, ItemType itemType) => TestPath(path, itemType);
}
