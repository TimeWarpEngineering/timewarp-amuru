#region Purpose
// Fetches a remote and returns the git failure text when the fetch does not succeed.
#endregion

#region Design
// FetchAsync returns GitFetchResult instead of bool so a failed fetch keeps stderr.
// The remote defaults to origin. The repository path is required, matching the other
// repository-scoped git operations.
#endregion

namespace TimeWarp.Amuru;

public record GitFetchResult(bool Success, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitFetchResult> FetchAsync(
    string repositoryPath,
    string remote = "origin",
    CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await GitBuilder(repositoryPath, "fetch", remote)
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitFetchResult(true, null);
    }

    return new GitFetchResult(false, ErrorTextOr(commandOutput, "git fetch failed"));
  }
}
