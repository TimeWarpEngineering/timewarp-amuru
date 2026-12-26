#region Purpose
// Finds the worktree directory where a branch is checked out.
#endregion

#region Design
// A successful lookup with a null path means the branch is not checked out.
// A failed list preserves git's error so callers can stop before updating a ref.
#endregion

namespace TimeWarp.Amuru;

public record GitWorktreePathResult(bool Success, string? Path, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitWorktreePathResult> GetWorktreePathAsync(
    string branchName,
    string? repositoryPath = null,
    CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(branchName);

    GitWorktreeListResult gitWorktreeListResult = await WorktreeListPorcelainAsync(repositoryPath, cancellationToken)
      .ConfigureAwait(false);
    if (!gitWorktreeListResult.Success)
    {
      return new GitWorktreePathResult(false, null, gitWorktreeListResult.ErrorMessage);
    }

    string branchRef = $"refs/heads/{branchName}";
    WorktreeEntry? worktreeEntry = gitWorktreeListResult.Entries.FirstOrDefault(candidateWorktreeEntry => candidateWorktreeEntry.BranchRef == branchRef);
    return new GitWorktreePathResult(true, worktreeEntry?.Path, null);
  }
}
