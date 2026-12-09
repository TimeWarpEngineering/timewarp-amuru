#region Purpose
// Detects the repository default branch from origin/HEAD or common branch names.
#endregion

#region Design
// symbolic-ref prints `origin/<branch>`. Only a leading `origin/` is removed, so a branch
// whose name contains `origin/` later (for example `feature/origin/topic`) stays intact.
// repositoryPath selects the repository. The CancellationToken overload uses process CWD.
#endregion

namespace TimeWarp.Amuru;

public record GitDefaultBranchResult(bool Success, string? BranchName, string? ErrorMessage);

public static partial class Git
{
  public static Task<GitDefaultBranchResult> GetDefaultBranchAsync(CancellationToken cancellationToken = default)
    => GetDefaultBranchAsync(repositoryPath: null, cancellationToken);

  public static async Task<GitDefaultBranchResult> GetDefaultBranchAsync(
    string? repositoryPath,
    CancellationToken cancellationToken = default)
  {
    CommandOutput symbolicRefResultCommandOutput = await GitBuilder(
        repositoryPath,
        "symbolic-ref",
        "refs/remotes/origin/HEAD",
        "--short")
      .CaptureAsync(cancellationToken)
      .ConfigureAwait(false);

    if (symbolicRefResultCommandOutput.Success)
    {
      string? branchName = BranchFromOriginHead(symbolicRefResultCommandOutput.Stdout);
      if (branchName is not null)
      {
        return new GitDefaultBranchResult(true, branchName, null);
      }
    }

    string[] commonBranches = ["main", "master", "dev"];
    foreach (string branch in commonBranches)
    {
      CommandOutput existsResultCommandOutput = await GitBuilder(
          repositoryPath,
          "show-ref",
          "--verify",
          "--quiet",
          $"refs/remotes/origin/{branch}")
        .CaptureAsync(cancellationToken)
        .ConfigureAwait(false);

      if (existsResultCommandOutput.Success)
      {
        return new GitDefaultBranchResult(true, branch, null);
      }
    }

    return new GitDefaultBranchResult(
      false,
      null,
      "Could not detect default branch. No origin/HEAD and no common branch names (main, master, dev) found.");
  }

  private static string? BranchFromOriginHead(string symbolicRefOutput)
  {
    string trimmed = symbolicRefOutput.Trim();
    const string prefix = "origin/";
    if (trimmed.StartsWith(prefix, StringComparison.Ordinal))
    {
      trimmed = trimmed[prefix.Length..];
    }

    return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
  }
}
