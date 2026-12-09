#region Purpose
// Lists worktrees and keeps a failed git invocation distinct from an empty list.
#endregion

#region Design
// Success with an empty Porcelain string means git printed no worktrees.
// Failure sets Success false, Porcelain null, and ErrorMessage from git.
// Callers parse Porcelain only after Success is true.
#endregion

namespace TimeWarp.Amuru;

public record WorktreeEntry(string Path, string? HeadCommit, string? BranchRef, bool IsBare);

public record GitWorktreeListResult(bool Success, string? Porcelain, string? ErrorMessage);

public static partial class Git
{
  public static IReadOnlyList<WorktreeEntry> ParseWorktreeList(string porcelainOutput) =>
    WorktreePorcelainParser.ParseWorktreeList(porcelainOutput);

  public static async Task<GitWorktreeListResult> WorktreeListPorcelainAsync(
    string repositoryPath,
    CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await GitBuilder(repositoryPath, "worktree", "list", "--porcelain")
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (!commandOutput.Success)
    {
      return new GitWorktreeListResult(false, null, ErrorTextOr(commandOutput, "Failed to list worktrees"));
    }

    return new GitWorktreeListResult(true, commandOutput.Stdout, null);
  }
}
