#region Purpose
// Resolve a single file for Direct.SelectString and Direct.ReplaceInFiles.
#endregion

#region Design
// Reject directories before opening a file so neither operation visits children.
#endregion

namespace TimeWarp.Amuru.Native.Text;

internal static class TextFiles
{
  public static string RequireExisting(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    string full = Path.GetFullPath(path);
    if (File.Exists(full))
    {
      return full;
    }

    throw new FileNotFoundException($"Path not found: {full}", full);
  }
}
