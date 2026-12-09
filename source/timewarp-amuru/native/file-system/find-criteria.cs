#region Purpose
// Optional filters for FindItem (name glob, size, date, attributes).
#endregion

#region Design
// All properties are optional; a null criteria matches every walked entry.
// Name is a glob against the file name, or against the relative path when it contains '/' or '**'.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public sealed class FindCriteria
{
  public string? Name { get; init; }

  public long? MinSize { get; init; }

  public long? MaxSize { get; init; }

  public DateTimeOffset? ModifiedAfter { get; init; }

  public DateTimeOffset? ModifiedBefore { get; init; }

  [TypeStemIdentifier("Shipped public API name")]
  public FileAttributes? Attributes { get; init; }
}
