#region Purpose
// Counts commits the checked-out branch is ahead of another branch.
#endregion

#region Design
// `git rev-list --count branch..HEAD` is the count. The branch argument still defaults to
// master on the working-directory overload; GetCommitsAheadOfDefaultBranchAsync is the
// entry point that compares with origin because the local branch may be stale or absent.
// repositoryPath selects the repository on the three-argument overload.
#endregion

namespace TimeWarp.Amuru;

public record GitCommitCountResult(bool Success, int Count, string? ErrorMessage);

public static partial class Git
{
  public static Task<GitCommitCountResult> GetCommitsAheadAsync(
    string branchName = "master",
    CancellationToken cancellationToken = default)
    => GetCommitsAheadAsync(branchName, repositoryPath: null, cancellationToken);

  public static async Task<GitCommitCountResult> GetCommitsAheadAsync(
    string branchName,
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(branchName);

    CommandOutput commandOutput = await GitBuilder(repositoryPath, "rev-list", "--count", $"{branchName}..HEAD")
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (!commandOutput.Success)
    {
      return new GitCommitCountResult(false, 0, ErrorTextOr(commandOutput, "Failed to count commits"));
    }

    string output = commandOutput.Stdout.Trim();
    if (int.TryParse(output, out int count))
    {
      return new GitCommitCountResult(true, count, null);
    }

    return new GitCommitCountResult(false, 0, $"Failed to parse commit count: '{output}'");
  }

  public static Task<GitCommitCountResult> GetCommitsAheadOfDefaultBranchAsync(
    CancellationToken cancellationToken = default)
    => GetCommitsAheadOfDefaultBranchAsync(repositoryPath: null, cancellationToken);

  public static async Task<GitCommitCountResult> GetCommitsAheadOfDefaultBranchAsync(
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    GitDefaultBranchResult gitDefaultBranchResult = await GetDefaultBranchAsync(repositoryPath, cancellationToken)
      .ConfigureAwait(false);
    if (!gitDefaultBranchResult.Success || gitDefaultBranchResult.BranchName is null)
    {
      return new GitCommitCountResult(false, 0, gitDefaultBranchResult.ErrorMessage ?? "Failed to detect default branch");
    }

    return await GetCommitsAheadAsync($"origin/{gitDefaultBranchResult.BranchName}", repositoryPath, cancellationToken)
      .ConfigureAwait(false);
  }
}
