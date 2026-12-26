#region Purpose
// Interface for NuGet package operations
#endregion

namespace TimeWarp.Amuru;

public interface INuGetPackageService
{
  Task<NuGetSearchResult?> SearchAsync(string packageId, CancellationToken cancellationToken = default);

  Task<PackageVersionInfo?> GetLatestVersionsAsync(string packageId, CancellationToken cancellationToken = default);
}
