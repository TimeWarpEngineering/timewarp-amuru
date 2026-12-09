#region Purpose
// Reports whether a local branch ref exists, separately from git failures.
#endregion

#region Design
// `git show-ref --verify --quiet` exits 0 when the ref exists and 1 when it does not.
// Without `--quiet`, git exits 128 ("not a valid ref") for a missing ref, so `--quiet` is required.
// Exit 1 is a completed check with Exists false, not an error.
// Any other non-zero exit (for example, not a repository) sets Success false and keeps the git message.
#endregion

namespace TimeWarp.Amuru;

public record GitBranchExistsResult(bool Success, bool Exists, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitBranchExistsResult> BranchExistsAsync(
    string repoPath,
    string branchName,
    CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(branchName);

    CommandOutput commandOutput = await GitBuilder(repoPath, "show-ref", "--verify", "--quiet", $"refs/heads/{branchName}")
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitBranchExistsResult(true, true, null);
    }

    if (commandOutput.ExitCode == 1)
    {
      return new GitBranchExistsResult(true, false, null);
    }

    return new GitBranchExistsResult(false, false, ErrorTextOr(commandOutput, "Failed to check branch"));
  }
}
