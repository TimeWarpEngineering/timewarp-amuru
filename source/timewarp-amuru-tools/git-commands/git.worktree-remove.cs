#region Purpose
// Removes a linked worktree by resolving the main repository from its gitdir file.
#endregion

#region Design
// A linked worktree's .git file contains `gitdir: <common-git-dir>/worktrees/<name>`.
// Git 2.48+ may store that path relative to the worktree directory, so a relative gitdir
// is combined with the worktree path, not the process working directory.
// The common git directory is two parents above that per-worktree directory.
// When the common directory is named `.git`, the repository path is its parent.
// A bare repository's common directory is the repository path itself.
#endregion

namespace TimeWarp.Amuru;

public record GitWorktreeRemoveResult(bool Success, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitWorktreeRemoveResult> WorktreeRemoveAsync(
    string worktreePath,
    bool force = false,
    CancellationToken cancellationToken = default)
  {
    worktreePath = Path.GetFullPath(worktreePath);
    string? mainRepoPath = FindMainRepositoryFromWorktree(worktreePath);

    if (string.IsNullOrWhiteSpace(mainRepoPath))
    {
      return new GitWorktreeRemoveResult(false, "Could not determine main repository path from worktree");
    }

    List<string> arguments = ["worktree", "remove"];

    if (force)
    {
      arguments.Add("--force");
    }

    arguments.Add(worktreePath);

    CommandOutput commandOutput = await GitBuilder(mainRepoPath, arguments.ToArray())
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitWorktreeRemoveResult(true, null);
    }

    return new GitWorktreeRemoveResult(false, ErrorTextOr(commandOutput, "Failed to remove worktree"));
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI utility: worktree discovery failures should return null, not throw."
  )]
  private static string? FindMainRepositoryFromWorktree(string worktreePath)
  {
    string gitFilePath = Path.Combine(worktreePath, ".git");

    if (!File.Exists(gitFilePath))
    {
      return null;
    }

    try
    {
      string[] lines = File.ReadAllLines(gitFilePath);
      foreach (string line in lines)
      {
        if (!line.StartsWith("gitdir: ", StringComparison.Ordinal))
        {
          continue;
        }

        string gitdir = line["gitdir: ".Length..].Trim();
        if (gitdir.Length == 0)
        {
          return null;
        }

        if (!Path.IsPathRooted(gitdir))
        {
          gitdir = Path.GetFullPath(Path.Combine(worktreePath, gitdir));
        }

        DirectoryInfo perWorktreeGitDirDirectoryInfo = new(gitdir);
        DirectoryInfo? commonGitDirDirectoryInfo = perWorktreeGitDirDirectoryInfo.Parent?.Parent;
        if (commonGitDirDirectoryInfo == null)
        {
          return null;
        }

        if (string.Equals(commonGitDirDirectoryInfo.Name, ".git", StringComparison.OrdinalIgnoreCase))
        {
          return commonGitDirDirectoryInfo.Parent?.FullName;
        }

        return commonGitDirDirectoryInfo.FullName;
      }
    }
    catch (Exception)
    {
      return null;
    }

    return null;
  }
}
