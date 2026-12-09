#region Purpose
// Sets origin/HEAD from the remote and returns the git failure text.
#endregion

#region Design
// `git remote set-head origin --auto` records which remote branch is the default.
// The result record keeps git's message when that command fails.
#endregion

namespace TimeWarp.Amuru;

public record GitSetRemoteHeadResult(bool Success, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitSetRemoteHeadResult> SetRemoteHeadAutoAsync(
    string repositoryPath,
    CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await GitBuilder(repositoryPath, "remote", "set-head", "origin", "--auto")
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitSetRemoteHeadResult(true, null);
    }

    return new GitSetRemoteHeadResult(false, ErrorTextOr(commandOutput, "Failed to set remote HEAD"));
  }
}
