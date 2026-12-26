#region Purpose
// Clones a repository with `git clone --bare` and returns a result record.
#endregion

#region Design
// The URL stays a string. CA1054 is suppressed because git accepts scp-style SSH URLs that are not System.Uri.
// A non-zero exit is a GitCloneResult; validation is off so the failure is data, not a throw.
#endregion

namespace TimeWarp.Amuru;

public record GitCloneResult(bool Success, string? Path, string? ErrorMessage);

public static partial class Git
{
#pragma warning disable CA1054 // URI parameters should not be strings
  public static async Task<GitCloneResult> CloneBareAsync(string repositoryUrl, string targetPath, CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await GitBuilder(null, "clone", "--bare", repositoryUrl, targetPath)
      .CaptureAsync(cancellationToken).ConfigureAwait(false);

    if (commandOutput.Success)
    {
      return new GitCloneResult(true, targetPath, null);
    }

    return new GitCloneResult(false, null, ErrorTextOr(commandOutput, "Failed to clone bare repository"));
  }
#pragma warning restore CA1054 // URI parameters should not be strings
}
