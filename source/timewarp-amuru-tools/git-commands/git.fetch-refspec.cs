#region Purpose
// Configures origin's fetch refspec and returns the git failure text.
#endregion

#region Design
// Bare clones need `+refs/heads/*:refs/remotes/origin/*` before worktree operations can see every branch.
// The result record keeps git's message when `git config` fails.
#endregion

namespace TimeWarp.Amuru;

public record GitConfigureFetchRefspecResult(bool Success, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitConfigureFetchRefspecResult> ConfigureFetchRefspecAsync(
    string repositoryPath,
    CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await GitBuilder(
        repositoryPath,
        "config",
        "remote.origin.fetch",
        "+refs/heads/*:refs/remotes/origin/*")
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitConfigureFetchRefspecResult(true, null);
    }

    return new GitConfigureFetchRefspecResult(false, ErrorTextOr(commandOutput, "Failed to configure fetch refspec"));
  }
}
