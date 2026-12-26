#region Purpose
// Adds a worktree and creates its branch with `git worktree add -b`.
#endregion

#region Design
// Argument order is `-b <name> <path>` and startPoint is appended only when it is non-null.
// Omitting startPoint makes git create the branch from HEAD.
#endregion

namespace TimeWarp.Amuru;

public static partial class Git
{
  public static async Task<GitWorktreeAddResult> WorktreeAddNewBranchAsync(string repositoryPath, string worktreePath, string newBranchName, string? startPoint = null, bool noTrack = false, CancellationToken cancellationToken = default)
  {
    List<string> arguments = ["worktree", "add"];
    if (noTrack)
    {
      arguments.Add("--no-track");
    }

    arguments.AddRange(["-b", newBranchName, worktreePath]);

    if (startPoint is not null)
    {
      arguments.Add(startPoint);
    }

    CommandOutput commandOutput = await GitBuilder(repositoryPath, arguments.ToArray())
      .CaptureAsync(cancellationToken).ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitWorktreeAddResult(true, worktreePath, null);
    }

    return new GitWorktreeAddResult(false, null, ErrorTextOr(commandOutput, "Failed to add worktree with new branch"));
  }
}
