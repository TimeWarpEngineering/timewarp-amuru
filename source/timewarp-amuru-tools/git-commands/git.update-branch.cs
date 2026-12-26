#region Purpose
// Updates a local branch from origin, including the branch that is checked out.
#endregion

#region Design
// `git fetch origin <branch>:<branch>` refuses to update a branch that is checked out in any work tree.
// GetWorktreePathAsync (porcelain worktree list) finds the work tree holding the branch, whether it is the
// main work tree of repositoryPath, a different linked worktree, or none.
// A bare repository is listed as `bare` with no branch line, so its HEAD branch is not treated as checked out.
// Checked out: `git -C <worktreePath> -c pull.rebase=false pull --ff-only origin <branch>` (PullFastForwardAsync),
// so the ref and the work tree move together. pull.rebase is forced off so a machine-level rebase setting
// cannot rewrite commits; a non-fast-forward still fails, matching the refspec update.
// Not checked out: the refspec fetch in repositoryPath, which updates the ref without touching any work tree.
// repositoryPath selects the repository; null uses the process working directory.
#endregion

namespace TimeWarp.Amuru;

public record GitBranchUpdateResult(bool Success, string? BranchPath, string? ErrorMessage);

public static partial class Git
{
  public static Task<GitBranchUpdateResult> UpdateBranchAsync(
    string branchName,
    CancellationToken cancellationToken = default)
    => UpdateBranchAsync(branchName, repositoryPath: null, cancellationToken);

  public static async Task<GitBranchUpdateResult> UpdateBranchAsync(
    string branchName,
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(branchName);

    GitWorktreePathResult gitWorktreePathResult = await GetWorktreePathAsync(branchName, repositoryPath, cancellationToken)
      .ConfigureAwait(false);

    if (!gitWorktreePathResult.Success)
    {
      return new GitBranchUpdateResult(false, null, gitWorktreePathResult.ErrorMessage);
    }

    if (gitWorktreePathResult.Path is string worktreePath)
    {
      CommandOutput pullResultCommandOutput = await PullFastForwardAsync(worktreePath, branchName, cancellationToken)
        .ConfigureAwait(false);

      return pullResultCommandOutput.Success
        ? new GitBranchUpdateResult(true, worktreePath, null)
        : new GitBranchUpdateResult(false, worktreePath, ErrorTextOr(pullResultCommandOutput, "Failed to update branch"));
    }

    CommandOutput fetchResultCommandOutput = await GitBuilder(
        repositoryPath,
        "fetch",
        "origin",
        $"{branchName}:{branchName}")
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    return FromBranchCommand(fetchResultCommandOutput);
  }

  public static Task<GitBranchUpdateResult> UpdateDefaultBranchAsync(CancellationToken cancellationToken = default)
    => UpdateDefaultBranchAsync(repositoryPath: null, cancellationToken);

  public static async Task<GitBranchUpdateResult> UpdateDefaultBranchAsync(
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    GitDefaultBranchResult gitDefaultBranchResult = await GetDefaultBranchAsync(repositoryPath, cancellationToken)
      .ConfigureAwait(false);
    if (!gitDefaultBranchResult.Success || gitDefaultBranchResult.BranchName is null)
    {
      return new GitBranchUpdateResult(false, null, gitDefaultBranchResult.ErrorMessage ?? "Failed to detect default branch");
    }

    return await UpdateBranchAsync(gitDefaultBranchResult.BranchName, repositoryPath, cancellationToken)
      .ConfigureAwait(false);
  }

  private static GitBranchUpdateResult FromBranchCommand(CommandOutput commandOutput)
  {
    if (commandOutput.Success)
    {
      return new GitBranchUpdateResult(true, null, null);
    }

    return new GitBranchUpdateResult(false, null, ErrorTextOr(commandOutput, "Failed to update branch"));
  }

  private static Task<CommandOutput> PullFastForwardAsync(
    string worktreePath,
    string branchName,
    CancellationToken cancellationToken)
    => GitBuilder(
        null,
        "-C",
        worktreePath,
        "-c",
        "pull.rebase=false",
        "pull",
        "--ff-only",
        "origin",
        branchName)
      .CaptureAsync(cancellationToken);
}
