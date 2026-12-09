#region Purpose
// Direct API for testing whether a path exists, and whether it is a file or directory.
#endregion

#region Design
// File.Exists / Directory.Exists after Path.GetFullPath. Null or whitespace returns
// false rather than throwing so callers can test untrusted strings. Invalid path
// characters also return false.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Direct
{
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "TestPath treats malformed paths as non-existent rather than throwing."
  )]
  public static bool TestPath(string path)
  {
    if (string.IsNullOrWhiteSpace(path))
    {
      return false;
    }

    try
    {
      string fullPath = Path.GetFullPath(path);
      return File.Exists(fullPath) || Directory.Exists(fullPath);
    }
    catch (Exception)
    {
      return false;
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "TestPath treats malformed paths as non-existent rather than throwing."
  )]
  public static bool TestPath(string path, ItemType itemType)
  {
    if (string.IsNullOrWhiteSpace(path))
    {
      return false;
    }

    if (itemType is not ItemType.File and not ItemType.Directory)
    {
      throw new ArgumentOutOfRangeException(nameof(itemType), itemType, "Unknown item type.");
    }

    try
    {
      string fullPath = Path.GetFullPath(path);
      return itemType == ItemType.File
        ? File.Exists(fullPath)
        : Directory.Exists(fullPath);
    }
    catch (Exception)
    {
      return false;
    }
  }

  public static bool Test(string path) => TestPath(path);

  public static bool Test(string path, ItemType itemType) => TestPath(path, itemType);
}
