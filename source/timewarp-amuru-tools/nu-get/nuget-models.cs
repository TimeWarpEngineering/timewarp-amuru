#region Purpose
// Data models for NuGet package operations
#endregion

namespace TimeWarp.Amuru;

public sealed record NuGetPackageVersion
(
  string Version,
  string? Description = null,
  bool Listed = true
);

public sealed record NuGetSearchResult
(
  string PackageId,
  IReadOnlyList<NuGetPackageVersion> Versions
);

public sealed record PackageVersionInfo
(
  string? StableVersion,
  string? PrereleaseVersion
);
