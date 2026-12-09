#region Purpose
// Direct API for listing directory entries as an async enumerable of FileSystemInfo.
#endregion

#region Design
// Enumerates via FileSystemWalk so globbing, recursion, include/exclude, and hidden
// filtering share one walk with FindItem. Reparse points are yielded but not descended.
// Basic listing (path only) keeps shipped behavior: non-recursive, includes hidden.
// Async method suffix is deferred: the public name shipped in 1.0.0 stays GetChildItem.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Direct
{
  public static IAsyncEnumerable<FileSystemInfo> GetChildItem(
    string path = ".",
    CancellationToken cancellationToken = default) =>
    GetChildItem(path, recursive: false, pattern: null, exclude: null, includeHidden: true, cancellationToken);

  public static async IAsyncEnumerable<FileSystemInfo> GetChildItem(
    string path,
    bool recursive,
    string? pattern = null,
    string? exclude = null,
    bool includeHidden = true,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();
    string root = FileSystemWalk.ResolveRoot(path, out string? pathPattern);
    string? includePattern = pattern ?? pathPattern;
    bool effectiveRecursive = recursive || GlobMatcher.PatternImpliesRecursive(includePattern);

    foreach (FileSystemInfo entryFileSystemInfo in FileSystemWalk.Enumerate(
      root,
      effectiveRecursive,
      includeHidden,
      includePattern,
      exclude))
    {
      cancellationToken.ThrowIfCancellationRequested();
      yield return entryFileSystemInfo;
      await Task.Yield();
    }
  }

  public static IAsyncEnumerable<FileSystemInfo> Ls(string path = ".") => GetChildItem(path);

  public static IAsyncEnumerable<FileSystemInfo> Dir(string path = ".") => GetChildItem(path);
}
