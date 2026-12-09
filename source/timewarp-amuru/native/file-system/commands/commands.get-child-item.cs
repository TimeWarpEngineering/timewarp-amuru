#region Purpose
// Commands API for listing directory contents as ls-style CommandOutput text.
#endregion

#region Design
// Uses FileSystemWalk so globbing, recursion, include/exclude, and hidden filtering
// stay sync (no sync-over-async). Default listing is non-recursive and includes hidden
// entries, matching the shipped 1.0 output shape.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  public static CommandOutput GetChildItem(
    string path = ".",
    bool recursive = false,
    string? pattern = null,
    string? exclude = null,
    bool includeHidden = true)
  {
    return Invoke("GetChildItem", path, () =>
    {
      string root = FileSystemWalk.ResolveRoot(path, out string? pathPattern);
      string? includePattern = pattern ?? pathPattern;
      bool effectiveRecursive = recursive || GlobMatcher.PatternImpliesRecursive(includePattern);
      List<string> entries = [];

      foreach (FileSystemInfo entryFileSystemInfo in FileSystemWalk.Enumerate(
        root,
        effectiveRecursive,
        includeHidden,
        includePattern,
        exclude))
      {
        string displayName = effectiveRecursive
          ? FileSystemWalk.RelativePath(root, entryFileSystemInfo.FullName)
          : entryFileSystemInfo.Name;
        entries.Add(FormatChildItem(entryFileSystemInfo, displayName));
      }

      return string.Join("\n", entries);
    });
  }

  public static CommandOutput Ls(
    string path = ".",
    bool recursive = false,
    string? pattern = null,
    string? exclude = null,
    bool includeHidden = true) =>
    GetChildItem(path, recursive, pattern, exclude, includeHidden);

  public static CommandOutput Dir(
    string path = ".",
    bool recursive = false,
    string? pattern = null,
    string? exclude = null,
    bool includeHidden = true) =>
    GetChildItem(path, recursive, pattern, exclude, includeHidden);
}
