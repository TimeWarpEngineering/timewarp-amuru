#region Purpose
// Commands API wrapper for MoveItem that returns CommandOutput instead of throwing.
#endregion

#region Design
// Delegates to Direct.MoveItem and maps exceptions to stderr + non-zero exit codes.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  public static CommandOutput MoveItem(string source, string destination, bool overwrite = false)
  {
    return Invoke("MoveItem", source, () => Direct.MoveItem(source, destination, overwrite));
  }

  public static CommandOutput Mv(string source, string destination, bool overwrite = false) =>
    MoveItem(source, destination, overwrite);
}
