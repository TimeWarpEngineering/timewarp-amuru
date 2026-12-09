#region Purpose
// Reports whether a checkout is a linked git worktree.
#endregion

#region Design
// FindRoot accepts both a `.git` file and a `.git` directory. This method returns true only when
// `.git` is a file, which is how a linked worktree points at the common git directory.
// - IsWorktree: In worktrees, .git is a file (not a directory) that points to the actual git metadata
#endregion

namespace TimeWarp.Amuru;

public static partial class Git
{
  public static bool IsWorktree(string? path = null)
  {
    string? gitRoot = FindRoot(path);
    if (gitRoot == null)
    {
      return false;
    }

    string gitPath = Path.Combine(gitRoot, ".git");

    return File.Exists(gitPath);
  }
}
