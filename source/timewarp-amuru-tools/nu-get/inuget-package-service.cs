#region Purpose
// Interface for NuGet package operations
#endregion

namespace TimeWarp.Amuru;

public interface INuGetPackageService
{
  Task<NuGetSearchResult?> SearchAsync(string packageId, CancellationToken cancellationToken = default);

  Task<PackageVersionInfo?> GetLatestVersionsAsync(string packageId, CancellationToken cancellationToken = default);

  string? ParseVersion(string version);

  int CompareVersions(string version1, string version2);

  string GetUpdateType(string currentVersion, string latestVersion);
}
