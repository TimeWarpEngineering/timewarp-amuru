#region Purpose
// Commands API for FindItem: recursive search with optional criteria, paths on stdout.
#endregion

#region Design
// Sync walk (no sync-over-async). One full path per stdout line. Delegates filtering
// to FileSystemWalk so Direct and Commands share match rules.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  public static CommandOutput FindItem(string path, [TypeStemIdentifier("Shipped public API name")] FindCriteria? criteria = null)
  {
    return Invoke("FindItem", path, () =>
    {
      string root = FileSystemWalk.NormalizePath(path);
      List<string> matches = [];
      foreach (FileSystemInfo entryFileSystemInfo in FileSystemWalk.Enumerate(
        root,
        recursive: true,
        includeHidden: true,
        includePattern: null,
        excludePattern: null))
      {
        if (criteria is null || FileSystemWalk.MatchesCriteria(entryFileSystemInfo, root, criteria))
        {
          matches.Add(entryFileSystemInfo.FullName);
        }
      }

      return string.Join("\n", matches);
    });
  }

  public static CommandOutput Find(string path, [TypeStemIdentifier("Shipped public API name")] FindCriteria? criteria = null) =>
    FindItem(path, criteria);
}
