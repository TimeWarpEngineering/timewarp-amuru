#region Purpose
// Adds a worktree checked out at an existing branch.
#endregion

#region Design
// The command is `git worktree add <path> <branch>` with no `-b`. Creating the branch is
// WorktreeAddNewBranchAsync. Success carries the requested path.
// Failure carries trimmed stderr, or a fixed message when stderr is blank.
#endregion

namespace TimeWarp.Amuru;

public record GitWorktreeAddResult(bool Success, string? WorktreePath, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitWorktreeAddResult> WorktreeAddAsync(string repositoryPath, string worktreePath, string branchName, CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await Shell.Builder("git")
      .WithArguments("worktree", "add", worktreePath, branchName)
      .WithWorkingDirectory(repositoryPath)
      .WithNoValidation()
      .CaptureAsync(cancellationToken).ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitWorktreeAddResult(true, worktreePath, null);
    }

    string errorMessage = !string.IsNullOrWhiteSpace(commandOutput.Stderr)
      ? commandOutput.Stderr.Trim()
      : "Failed to add worktree";

    return new GitWorktreeAddResult(false, null, errorMessage);
  }
}
