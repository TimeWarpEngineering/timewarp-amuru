#region Purpose
// Interface for repository version checking operations
#endregion

namespace TimeWarp.Amuru;

public sealed record GitTagCheckResult
(
  bool IsNewVersion,
  string Version,
  string? LatestReleaseTag
);

public sealed record NuGetCheckResult
(
  bool IsNewVersion,
  string Version,
  string? LatestNuGetVersion,
  IReadOnlyList<string> CheckedPackages,
  IReadOnlyList<string>? AlreadyPublishedPackages
);

public interface IRepoCheckVersionService
{
  Task<GitTagCheckResult> CheckGitTagVersionAsync(string? tag = null, CancellationToken cancellationToken = default);

  Task<NuGetCheckResult> CheckNuGetVersionAsync(IReadOnlyList<string> packages, CancellationToken cancellationToken = default);
}
