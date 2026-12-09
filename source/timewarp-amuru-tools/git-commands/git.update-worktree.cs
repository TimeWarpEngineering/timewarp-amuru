#region Purpose
// Pulls a branch inside the worktree where that branch is checked out.
#endregion

#region Design
// The branch name is required. UpdateDefaultWorktreeAsync resolves the default branch first,
// so no method hardcodes "master".
// repositoryPath selects which repository's worktree list is searched. The pull itself runs
// in the worktree directory (`git -C`), because that directory holds the checked-out branch.
// The pull is the shared fast-forward-only pull (PullFastForwardAsync) used by UpdateBranchAsync.
#endregion

namespace TimeWarp.Amuru;

public record GitWorktreeUpdateResult(bool Success, string? BranchPath, string? ErrorMessage);

public static partial class Git
{
  public static Task<GitWorktreeUpdateResult> UpdateWorktreeAsync(
    string branchName,
    CancellationToken cancellationToken = default)
    => UpdateWorktreeAsync(branchName, repositoryPath: null, cancellationToken);

  public static async Task<GitWorktreeUpdateResult> UpdateWorktreeAsync(
    string branchName,
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(branchName);

    string? branchPath = await GetWorktreePathAsync(branchName, repositoryPath, cancellationToken)
      .ConfigureAwait(false);

    if (branchPath == null)
    {
      return new GitWorktreeUpdateResult(
        false,
        null,
        $"{branchName} worktree not found. Ensure {branchName} branch is checked out in a worktree.");
    }

    CommandOutput commandOutput = await PullFastForwardAsync(branchPath, branchName, cancellationToken)
      .ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitWorktreeUpdateResult(true, branchPath, null);
    }

    return new GitWorktreeUpdateResult(false, branchPath, ErrorTextOr(commandOutput, "Failed to update worktree"));
  }

  public static Task<GitWorktreeUpdateResult> UpdateDefaultWorktreeAsync(CancellationToken cancellationToken = default)
    => UpdateDefaultWorktreeAsync(repositoryPath: null, cancellationToken);

  public static async Task<GitWorktreeUpdateResult> UpdateDefaultWorktreeAsync(
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    GitDefaultBranchResult gitDefaultBranchResult = await GetDefaultBranchAsync(repositoryPath, cancellationToken)
      .ConfigureAwait(false);
    if (!gitDefaultBranchResult.Success || gitDefaultBranchResult.BranchName is null)
    {
      return new GitWorktreeUpdateResult(false, null, gitDefaultBranchResult.ErrorMessage ?? "Failed to detect default branch");
    }

    return await UpdateWorktreeAsync(gitDefaultBranchResult.BranchName, repositoryPath, cancellationToken)
      .ConfigureAwait(false);
  }
}
