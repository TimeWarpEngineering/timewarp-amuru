#region Purpose
// Adds a worktree and creates its branch with `git worktree add -b`.
#endregion

#region Design
// Argument order is `-b <name> <path>` and startPoint is appended only when it is non-null.
// The original overload preserves the shipped signature and Git’s default tracking behavior.
// Omitting startPoint makes git create the branch from HEAD.
#endregion

namespace TimeWarp.Amuru;

public static partial class Git
{
  public static Task<GitWorktreeAddResult> WorktreeAddNewBranchAsync(string repositoryPath, string worktreePath, string newBranchName, string? startPoint, CancellationToken cancellationToken)
    => WorktreeAddNewBranchAsync(repositoryPath, worktreePath, newBranchName, startPoint, noTrack: false, cancellationToken);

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

    CommandOutput commandOutput = await Shell.Builder("git")
      .WithArguments(arguments.ToArray())
      .WithWorkingDirectory(repositoryPath)
      .WithNoValidation()
      .CaptureAsync(cancellationToken).ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitWorktreeAddResult(true, worktreePath, null);
    }

    string errorMessage = !string.IsNullOrWhiteSpace(commandOutput.Stderr)
      ? commandOutput.Stderr.Trim()
      : "Failed to add worktree with new branch";

    return new GitWorktreeAddResult(false, null, errorMessage);
  }
}
