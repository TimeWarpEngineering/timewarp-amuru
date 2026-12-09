#region Purpose
// Sets upstream tracking for a branch, optionally fetching first.
#endregion

#region Design
// fetchFirst uses FetchAsync and keeps that call's error text when the fetch fails.
// The branch tracking command still runs only after a successful fetch.
#endregion

namespace TimeWarp.Amuru;

public record GitSetUpstreamResult(bool Success, string? ErrorMessage);

public static partial class Git
{
  public static async Task<GitSetUpstreamResult> SetUpstreamAsync(
    string worktreePath,
    string branchName,
    string remote = "origin",
    bool fetchFirst = false,
    CancellationToken cancellationToken = default)
  {
    if (fetchFirst)
    {
      GitFetchResult gitFetchResult = await FetchAsync(worktreePath, remote, cancellationToken).ConfigureAwait(false);
      if (!gitFetchResult.Success)
      {
        string message = string.IsNullOrWhiteSpace(gitFetchResult.ErrorMessage)
          ? $"Failed to fetch from {remote} before setting upstream"
          : $"Failed to fetch from {remote} before setting upstream: {gitFetchResult.ErrorMessage}";
        return new GitSetUpstreamResult(false, message);
      }
    }

    CommandOutput commandOutput = await Shell.Builder("git")
      .WithArguments("branch", "--set-upstream-to", $"{remote}/{branchName}", branchName)
      .WithWorkingDirectory(worktreePath)
      .WithNoValidation()
      .CaptureAsync(cancellationToken).ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitSetUpstreamResult(true, null);
    }

    string errorMessage = !string.IsNullOrWhiteSpace(commandOutput.Stderr)
      ? commandOutput.Stderr.Trim()
      : "Failed to set upstream";

    return new GitSetUpstreamResult(false, errorMessage);
  }
}
