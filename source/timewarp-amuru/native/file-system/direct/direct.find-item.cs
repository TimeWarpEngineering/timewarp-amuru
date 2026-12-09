#region Purpose
// Direct API for recursively finding file-system entries by name, size, date, or attributes.
#endregion

#region Design
// Always recursive (find default). Skips reparse points on the walk. Streaming name is
// FindItem without an Async suffix, matching shipped GetChildItem / GetContent.
// Hidden entries are included (find default); filter with FindCriteria.Attributes if needed.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Direct
{
  public static async IAsyncEnumerable<FileSystemInfo> FindItem(
    string path,
    [TypeStemIdentifier("Shipped public API name")] FindCriteria? criteria = null,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();
    string root = FileSystemWalk.NormalizePath(path);

    foreach (FileSystemInfo entryFileSystemInfo in FileSystemWalk.Enumerate(
      root,
      recursive: true,
      includeHidden: true,
      includePattern: null,
      excludePattern: null))
    {
      cancellationToken.ThrowIfCancellationRequested();
      if (criteria is null || FileSystemWalk.MatchesCriteria(entryFileSystemInfo, root, criteria))
      {
        yield return entryFileSystemInfo;
        await Task.Yield();
      }
    }
  }

  public static IAsyncEnumerable<FileSystemInfo> Find(
    string path,
    [TypeStemIdentifier("Shipped public API name")] FindCriteria? criteria = null) =>
    FindItem(path, criteria);
}
