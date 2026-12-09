#region Purpose
// Commands API wrapper for NewItem (mkdir / touch) that returns CommandOutput.
#endregion

#region Design
// Delegates to Direct.NewItem. Stdout is the created path. Existing directory (mkdir)
// and existing file (touch) succeed, matching Direct.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  public static CommandOutput NewItem(string path, ItemType itemType)
  {
    return Invoke("NewItem", path, () => Direct.NewItem(path, itemType).FullName);
  }

  public static CommandOutput Mkdir(string path) => NewItem(path, ItemType.Directory);

  public static CommandOutput Touch(string path) => NewItem(path, ItemType.File);
}
