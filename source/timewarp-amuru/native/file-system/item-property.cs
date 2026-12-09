#region Purpose
// Snapshot of file-system metadata returned by GetItemProperty (stat).
#endregion

#region Design
// A snapshot, not a live FileSystemInfo: callers can hold it without Refresh() races.
// LinkTarget is null when the path is not a reparse point / symbolic link.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public sealed class ItemProperty
{
  public required string FullName { get; init; }

  public required string Name { get; init; }

  public long Length { get; init; }

  public DateTimeOffset CreationTime { get; init; }

  public DateTimeOffset LastWriteTime { get; init; }

  public DateTimeOffset LastAccessTime { get; init; }

  [TypeStemIdentifier("Shipped public API name")]
  public FileAttributes Attributes { get; init; }

  public bool Exists { get; init; }

  public bool IsFile { get; init; }

  public bool IsDirectory { get; init; }

  public bool IsReparsePoint { get; init; }

  public string? LinkTarget { get; init; }
}
