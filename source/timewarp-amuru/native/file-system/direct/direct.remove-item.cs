#region Purpose
// Direct API for removing files and directories with optional recursive and force semantics.
#endregion

#region Design
// Force clears read-only attributes before delete so callers can remove protected trees.
// Attribute clearing walks one directory level at a time and skips reparse points so
// directory symlinks/junctions are not followed into foreign trees (and cyclic links
// cannot hang the walk). File symlinks are deleted as links without mutating the target.
// Force on a missing path matches bash `rm -f` and returns without throwing.
// Twin bool parameters are retained for 1.0 compatibility; a flags enum is deferred.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Direct
{
  public static void RemoveItem(string path, bool recursive = false, bool force = false)
  {
    if (File.Exists(path))
    {
      FileInfo fileInfo = new(path);
      if (force && !FileSystemWalk.IsReparsePoint(fileInfo) && fileInfo.IsReadOnly)
      {
        fileInfo.IsReadOnly = false;
      }

      File.Delete(path);
    }
    else if (Directory.Exists(path))
    {
      if (recursive)
      {
        DirectoryInfo directoryInfo = new(path);
        if (force)
        {
          RemoveReadOnlyAttribute(directoryInfo);
        }

        Directory.Delete(path, recursive: true);
      }
      else
      {
        Directory.Delete(path);
      }
    }
    else if (!force)
    {
      throw new FileNotFoundException($"Path not found: {path}", path);
    }
  }

  public static void Rm(string path, bool recursive = false, bool force = false) =>
    RemoveItem(path, recursive, force);

  private static void RemoveReadOnlyAttribute(DirectoryInfo directoryInfo)
  {
    if (FileSystemWalk.IsReparsePoint(directoryInfo))
    {
      return;
    }

    foreach (FileInfo fileInfo in directoryInfo.EnumerateFiles())
    {
      if (FileSystemWalk.IsReparsePoint(fileInfo))
      {
        continue;
      }

      if (fileInfo.IsReadOnly)
      {
        fileInfo.IsReadOnly = false;
      }
    }

    foreach (DirectoryInfo subDirDirectoryInfo in directoryInfo.EnumerateDirectories())
    {
      if (FileSystemWalk.IsReparsePoint(subDirDirectoryInfo))
      {
        continue;
      }

      RemoveReadOnlyAttribute(subDirDirectoryInfo);
    }

    directoryInfo.Refresh();
    if ((directoryInfo.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
    {
      directoryInfo.Attributes &= ~FileAttributes.ReadOnly;
    }
  }
}
