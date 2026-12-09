#region Purpose
// Walks parent directories to the git root without invoking git.
#endregion

#region Design
// Both a `.git` directory and a `.git` file count. A linked worktree's `.git` is a file,
// so a directory-only check would stop short of the root.
#endregion

namespace TimeWarp.Amuru;

public static partial class Git
{
  public static string? FindRoot(string? startPath = null)
  {
    string currentPath = startPath ?? Directory.GetCurrentDirectory();

    while (!string.IsNullOrEmpty(currentPath))
    {
      string gitPath = Path.Combine(currentPath, ".git");

      if (Directory.Exists(gitPath) || File.Exists(gitPath))
      {
        return currentPath;
      }

      DirectoryInfo? parentDirectoryInfo = Directory.GetParent(currentPath);
      if (parentDirectoryInfo == null)
      {
        break;
      }

      currentPath = parentDirectoryInfo.FullName;
    }

    return null;
  }
}
