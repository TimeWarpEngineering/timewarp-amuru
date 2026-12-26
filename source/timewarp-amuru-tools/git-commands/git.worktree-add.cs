#region Purpose
// Adds a worktree checked out at an existing branch.
#endregion

#region Design
// The command is `git worktree add <path> <branch>` with no `-b`. Creating the branch is
// WorktreeAddNewBranchAsync. Success carries the requested path.
#endregion

namespace TimeWarp.Amuru;

public record GitWorktreeAddResult(bool Success, string? WorktreePath, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitWorktreeAddResult> WorktreeAddAsync(string repositoryPath, string worktreePath, string branchName, CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await GitBuilder(repositoryPath, "worktree", "add", worktreePath, branchName)
      .CaptureAsync(cancellationToken).ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitWorktreeAddResult(true, worktreePath, null);
    }

    return new GitWorktreeAddResult(false, null, ErrorTextOr(commandOutput, "Failed to add worktree"));
  }
}
