#region Purpose
// Resolves the repository name from origin, then from the directory name.
#endregion

#region Design
// An SSH URL is detected by `@` plus `:` and no `://`; the name is the last segment after the colon.
// Other URLs use the last path segment. A trailing `.git` is stripped. A missing or unparsable origin
// falls back to the directory name.
#endregion

namespace TimeWarp.Amuru;

public static partial class Git
{
  public static async Task<string?> GetRepositoryNameAsync(string? gitRoot = null, CancellationToken cancellationToken = default)
  {
    gitRoot ??= FindRoot();
    if (gitRoot == null)
    {
      return null;
    }

    CommandOutput commandOutput = await Shell.Builder("git")
      .WithArguments("remote", "get-url", "origin")
      .WithWorkingDirectory(gitRoot)
      .WithNoValidation()
      .CaptureAsync(cancellationToken).ConfigureAwait(false);

    if (commandOutput.Success && !string.IsNullOrWhiteSpace(commandOutput.Stdout))
    {
      string remoteUrl = commandOutput.Stdout.Trim();
      string? repoName = ParseRepositoryNameFromUrl(remoteUrl);
      if (repoName != null)
      {
        return repoName;
      }
    }

    return new DirectoryInfo(gitRoot).Name;
  }

  private static string? ParseRepositoryNameFromUrl(string remoteUrl)
  {
    if (string.IsNullOrWhiteSpace(remoteUrl))
    {
      return null;
    }

    string repoName;

    if (remoteUrl.Contains('@', StringComparison.Ordinal) && remoteUrl.Contains(':', StringComparison.Ordinal) && !remoteUrl.Contains("://", StringComparison.Ordinal))
    {
      int colonIndex = remoteUrl.IndexOf(':', StringComparison.Ordinal);
      string path = remoteUrl[(colonIndex + 1)..];
      repoName = path.Split('/').Last();
    }
    else if (remoteUrl.Contains("://", StringComparison.Ordinal))
    {
      repoName = remoteUrl.Split('/').Last();
    }
    else
    {
      repoName = remoteUrl.Split('/', '\\').Last();
    }

    if (repoName.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
    {
      repoName = repoName[..^4];
    }

    return string.IsNullOrWhiteSpace(repoName) ? null : repoName;
  }
}
