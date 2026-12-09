#region Purpose
// Finds the worktree directory where a branch is checked out.
#endregion

#region Design
// The branch name is required. GetDefaultWorktreePathAsync resolves the default branch
// and then calls GetWorktreePathAsync, so no method hardcodes "master".
// repositoryPath selects which repository's worktree list is read. Null uses process CWD.
// A failed `git worktree list` returns null, the same as a branch that is not checked out.
#endregion

namespace TimeWarp.Amuru;

public static partial class Git
{
  public static Task<string?> GetWorktreePathAsync(
    string branchName,
    CancellationToken cancellationToken = default)
    => GetWorktreePathAsync(branchName, repositoryPath: null, cancellationToken);

  public static async Task<string?> GetWorktreePathAsync(
    string branchName,
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(branchName);

    CommandOutput commandOutput = await GitBuilder(repositoryPath, "worktree", "list", "--porcelain")
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (!commandOutput.Success)
    {
      return null;
    }

    string? currentWorktreePath = null;
    string targetBranch = $"branch refs/heads/{branchName}";

    foreach (string line in commandOutput.GetLines())
    {
      if (line.StartsWith("worktree ", StringComparison.Ordinal))
      {
        currentWorktreePath = line["worktree ".Length..];
      }
      else if (line == targetBranch && currentWorktreePath != null)
      {
        return currentWorktreePath;
      }
    }

    return null;
  }

  public static Task<string?> GetDefaultWorktreePathAsync(CancellationToken cancellationToken = default)
    => GetDefaultWorktreePathAsync(repositoryPath: null, cancellationToken);

  public static async Task<string?> GetDefaultWorktreePathAsync(
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    GitDefaultBranchResult gitDefaultBranchResult = await GetDefaultBranchAsync(repositoryPath, cancellationToken)
      .ConfigureAwait(false);
    if (!gitDefaultBranchResult.Success || gitDefaultBranchResult.BranchName is null)
    {
      return null;
    }

    return await GetWorktreePathAsync(gitDefaultBranchResult.BranchName, repositoryPath, cancellationToken)
      .ConfigureAwait(false);
  }
}
