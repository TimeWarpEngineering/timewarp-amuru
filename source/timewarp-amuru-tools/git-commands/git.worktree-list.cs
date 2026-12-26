#region Purpose
// Lists worktrees and keeps a failed git invocation distinct from an empty list.
#endregion

#region Design
// A successful list can be empty. A failed list carries git's error and no entries.
#endregion

namespace TimeWarp.Amuru;

public record WorktreeEntry(string Path, string? HeadCommit, string? BranchRef, bool IsBare);

public record GitWorktreeListResult(bool Success, IReadOnlyList<WorktreeEntry> Entries, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitWorktreeListResult> WorktreeListPorcelainAsync(
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await GitBuilder(repositoryPath, "worktree", "list", "--porcelain")
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (!commandOutput.Success)
    {
      return new GitWorktreeListResult(false, [], ErrorTextOr(commandOutput, "Failed to list worktrees"));
    }

    return new GitWorktreeListResult(true, WorktreePorcelainParser.Parse(commandOutput.Stdout), null);
  }
}
