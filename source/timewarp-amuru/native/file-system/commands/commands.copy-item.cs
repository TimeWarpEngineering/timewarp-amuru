#region Purpose
// Commands API wrapper for CopyItem that returns CommandOutput instead of throwing.
#endregion

#region Design
// Delegates to Direct.CopyItem and maps exceptions to stderr + non-zero exit codes.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  public static CommandOutput CopyItem(
    string source,
    string destination,
    bool recursive = false,
    bool overwrite = false,
    bool preserveAttributes = true)
  {
    return Invoke("CopyItem", source, () =>
      Direct.CopyItem(source, destination, recursive, overwrite, preserveAttributes));
  }

  public static CommandOutput Cp(
    string source,
    string destination,
    bool recursive = false,
    bool overwrite = false,
    bool preserveAttributes = true) =>
    CopyItem(source, destination, recursive, overwrite, preserveAttributes);
}
