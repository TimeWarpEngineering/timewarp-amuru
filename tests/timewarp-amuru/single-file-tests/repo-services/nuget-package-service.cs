#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for NuGetPackageService - validates NuGet Protocol API operations
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Repo_Services
{
  [TestTag("Repo")]
  public class NuGetPackageService_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<NuGetPackageService_Given_>();

    public static async Task SearchAsync_WithEmptyPackageId_ShouldThrow()
    {
      NuGetPackageService nuGetPackageService = new();

      Exception? exception = null;
      try
      {
        await nuGetPackageService.SearchAsync("");
      }
      catch (ArgumentException argumentException)
      {
        exception = argumentException;
      }

      exception.ShouldBeOfType<ArgumentException>();
    }

    public static async Task SearchAsync_WithNullPackageId_ShouldThrow()
    {
      NuGetPackageService nuGetPackageService = new();

      Exception? exception = null;
      try
      {
        await nuGetPackageService.SearchAsync(null!);
      }
      catch (ArgumentNullException argumentNullException)
      {
        exception = argumentNullException;
      }

      exception.ShouldBeOfType<ArgumentNullException>();
    }

    public static async Task SearchAsync_WithValidPackage_ShouldReturnResult()
    {
      NuGetPackageService nuGetPackageService = new();

      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("Newtonsoft.Json");

      nuGetSearchResult.ShouldNotBeNull();
      nuGetSearchResult.PackageId.ShouldBe("Newtonsoft.Json");
      nuGetSearchResult.Versions.Count.ShouldBeGreaterThan(0);
    }

    public static async Task SearchAsync_WithValidPackage_ShouldReturnMultipleVersions()
    {
      NuGetPackageService nuGetPackageService = new();

      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("Newtonsoft.Json");

      nuGetSearchResult.ShouldNotBeNull();
      nuGetSearchResult.Versions.Count.ShouldBeGreaterThan(1);
    }

    public static async Task SearchAsync_WithPrereleasePackage_ShouldIncludePrereleaseVersions()
    {
      NuGetPackageService nuGetPackageService = new();

      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("TimeWarp.Amuru");

      nuGetSearchResult.ShouldNotBeNull();
      nuGetSearchResult.Versions.Any(static nuGetPackageVersion => nuGetPackageVersion.Version.Contains('-', StringComparison.Ordinal)).ShouldBeTrue();
    }

    public static async Task SearchAsync_WithNonExistentPackage_ShouldReturnNull()
    {
      NuGetPackageService nuGetPackageService = new();

      string nonExistentPackage = $"non-existent-package-{Guid.NewGuid()}";
      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync(nonExistentPackage);

      nuGetSearchResult.ShouldBeNull();
    }

    public static async Task SearchAsync_WithHighVersionCountPackage_ShouldReturnVersions()
    {
      NuGetPackageService nuGetPackageService = new();

      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("NuGet.Versioning");

      nuGetSearchResult.ShouldNotBeNull();
      nuGetSearchResult.Versions.Count.ShouldBeGreaterThan(50);
    }

    public static async Task SearchAsync_Should_IncludeUnlistedVersionsMarkedUnlisted()
    {
      NuGetPackageService nuGetPackageService = new();

      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("Newtonsoft.Json");
      nuGetSearchResult.ShouldNotBeNull();

      NuGetPackageVersion? unlistedNuGetPackageVersion = nuGetSearchResult.Versions.FirstOrDefault
      (
        static nuGetPackageVersion => string.Equals(nuGetPackageVersion.Version, "6.0.1-beta1", StringComparison.OrdinalIgnoreCase)
      );
      unlistedNuGetPackageVersion.ShouldNotBeNull();
      unlistedNuGetPackageVersion.Listed.ShouldBeFalse();

      PackageVersionInfo? latestPackageVersionInfo = await nuGetPackageService.GetLatestVersionsAsync("Newtonsoft.Json");
      latestPackageVersionInfo.ShouldNotBeNull();
      latestPackageVersionInfo.StableVersion.ShouldNotBeNull();
      nuGetSearchResult.Versions.First(nuGetPackageVersion => nuGetPackageVersion.Version == latestPackageVersionInfo.StableVersion).Listed.ShouldBeTrue();
      if (latestPackageVersionInfo.PrereleaseVersion != null)
      {
        nuGetSearchResult.Versions.First(nuGetPackageVersion => nuGetPackageVersion.Version == latestPackageVersionInfo.PrereleaseVersion).Listed.ShouldBeTrue();
      }
    }
  }

  [TestTag("Repo")]
  public class NuGetPackageService_ParseVersion_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<NuGetPackageService_ParseVersion_Given_>();

    public static Task ParseVersion_WithStandardSemver_ShouldReturnNormalized()
    {
      NuGetPackageService nuGetPackageService = new();

      string? result = nuGetPackageService.ParseVersion("1.2.3");

      result.ShouldBe("1.2.3");
      return Task.CompletedTask;
    }

    public static Task ParseVersion_WithLeadingV_ShouldStripV()
    {
      NuGetPackageService nuGetPackageService = new();

      string? result = nuGetPackageService.ParseVersion("v1.2.3");

      result.ShouldBe("1.2.3");
      return Task.CompletedTask;
    }

    public static Task ParseVersion_WithPrerelease_ShouldReturnNormalized()
    {
      NuGetPackageService nuGetPackageService = new();

      string? result = nuGetPackageService.ParseVersion("1.2.3-beta.1");

      result.ShouldBe("1.2.3-beta.1");
      return Task.CompletedTask;
    }

    public static Task ParseVersion_WithInvalidVersion_ShouldReturnNull()
    {
      NuGetPackageService nuGetPackageService = new();

      string? result = nuGetPackageService.ParseVersion("not-a-version");

      result.ShouldBeNull();
      return Task.CompletedTask;
    }

    public static Task ParseVersion_WithTrailingZeros_ShouldNormalize()
    {
      NuGetPackageService nuGetPackageService = new();

      string? result = nuGetPackageService.ParseVersion("1.2.3.0");

      result.ShouldBe("1.2.3");
      return Task.CompletedTask;
    }

    public static Task ParseVersion_WithEmptyString_ShouldThrow()
    {
      NuGetPackageService nuGetPackageService = new();

      Exception? exception = null;
      try
      {
        nuGetPackageService.ParseVersion("");
      }
      catch (ArgumentException argumentException)
      {
        exception = argumentException;
      }

      exception.ShouldBeOfType<ArgumentException>();
      return Task.CompletedTask;
    }
  }

  [TestTag("Repo")]
  public class NuGetPackageService_CompareVersions_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<NuGetPackageService_CompareVersions_Given_>();

    public static Task CompareVersions_MajorDifference_ShouldReturnNegative()
    {
      NuGetPackageService nuGetPackageService = new();

      int result = nuGetPackageService.CompareVersions("1.0.0", "2.0.0");

      result.ShouldBe(-1);
      return Task.CompletedTask;
    }

    public static Task CompareVersions_MinorDifference_ShouldReturnNegative()
    {
      NuGetPackageService nuGetPackageService = new();

      int result = nuGetPackageService.CompareVersions("1.0.0", "1.1.0");

      result.ShouldBe(-1);
      return Task.CompletedTask;
    }

    public static Task CompareVersions_PatchDifference_ShouldReturnNegative()
    {
      NuGetPackageService nuGetPackageService = new();

      int result = nuGetPackageService.CompareVersions("1.0.0", "1.0.1");

      result.ShouldBe(-1);
      return Task.CompletedTask;
    }

    public static Task CompareVersions_EqualVersions_ShouldReturnZero()
    {
      NuGetPackageService nuGetPackageService = new();

      int result = nuGetPackageService.CompareVersions("1.0.0", "1.0.0");

      result.ShouldBe(0);
      return Task.CompletedTask;
    }

    public static Task CompareVersions_PrereleaseVsStable_ShouldReturnNegative()
    {
      NuGetPackageService nuGetPackageService = new();

      int result = nuGetPackageService.CompareVersions("1.0.0-beta", "1.0.0");

      result.ShouldBeLessThan(0);
      return Task.CompletedTask;
    }

    public static Task CompareVersions_InvalidVersion1_ShouldThrow()
    {
      NuGetPackageService nuGetPackageService = new();

      Exception? exception = null;
      try
      {
        nuGetPackageService.CompareVersions("not-a-version", "1.0.0");
      }
      catch (ArgumentException argumentException)
      {
        exception = argumentException;
      }

      exception.ShouldBeOfType<ArgumentException>();
      return Task.CompletedTask;
    }

    public static Task CompareVersions_InvalidVersion2_ShouldThrow()
    {
      NuGetPackageService nuGetPackageService = new();

      Exception? exception = null;
      try
      {
        nuGetPackageService.CompareVersions("1.0.0", "not-a-version");
      }
      catch (ArgumentException argumentException)
      {
        exception = argumentException;
      }

      exception.ShouldBeOfType<ArgumentException>();
      return Task.CompletedTask;
    }
  }

  [TestTag("Repo")]
  public class NuGetPackageService_GetUpdateType_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<NuGetPackageService_GetUpdateType_Given_>();

    public static Task GetUpdateType_MajorUpdate_ShouldReturnMajor()
    {
      NuGetPackageService nuGetPackageService = new();

      string result = nuGetPackageService.GetUpdateType("1.0.0", "2.0.0");

      result.ShouldBe("major");
      return Task.CompletedTask;
    }

    public static Task GetUpdateType_MinorUpdate_ShouldReturnMinor()
    {
      NuGetPackageService nuGetPackageService = new();

      string result = nuGetPackageService.GetUpdateType("1.0.0", "1.1.0");

      result.ShouldBe("minor");
      return Task.CompletedTask;
    }

    public static Task GetUpdateType_PatchUpdate_ShouldReturnPatch()
    {
      NuGetPackageService nuGetPackageService = new();

      string result = nuGetPackageService.GetUpdateType("1.0.0", "1.0.1");

      result.ShouldBe("patch");
      return Task.CompletedTask;
    }

    public static Task GetUpdateType_PrereleaseToStable_ShouldReturnStable()
    {
      NuGetPackageService nuGetPackageService = new();

      string result = nuGetPackageService.GetUpdateType("1.0.0-beta.1", "1.0.0");

      result.ShouldBe("stable");
      return Task.CompletedTask;
    }

    public static Task GetUpdateType_EqualVersions_ShouldReturnNone()
    {
      NuGetPackageService nuGetPackageService = new();

      string result = nuGetPackageService.GetUpdateType("1.0.0", "1.0.0");

      result.ShouldBe("none");
      return Task.CompletedTask;
    }

    public static Task GetUpdateType_CurrentNewer_ShouldReturnNone()
    {
      NuGetPackageService nuGetPackageService = new();

      string result = nuGetPackageService.GetUpdateType("2.0.0", "1.0.0");

      result.ShouldBe("none");
      return Task.CompletedTask;
    }

    public static Task GetUpdateType_InvalidCurrent_ShouldThrow()
    {
      NuGetPackageService nuGetPackageService = new();

      Exception? exception = null;
      try
      {
        nuGetPackageService.GetUpdateType("not-a-version", "1.0.0");
      }
      catch (ArgumentException argumentException)
      {
        exception = argumentException;
      }

      exception.ShouldBeOfType<ArgumentException>();
      return Task.CompletedTask;
    }
  }

  [TestTag("Repo")]
  public class NuGetPackageService_GetLatestVersionsAsync_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<NuGetPackageService_GetLatestVersionsAsync_Given_>();

    public static async Task GetLatestVersionsAsync_WithValidPackage_ShouldReturnVersions()
    {
      NuGetPackageService nuGetPackageService = new();

      PackageVersionInfo? packageVersionInfo = await nuGetPackageService.GetLatestVersionsAsync("Newtonsoft.Json");

      packageVersionInfo.ShouldNotBeNull();
      packageVersionInfo.StableVersion.ShouldNotBeNull();
    }

    public static async Task GetLatestVersionsAsync_WithNonExistentPackage_ShouldReturnNull()
    {
      NuGetPackageService nuGetPackageService = new();

      string nonExistentPackage = $"non-existent-package-{Guid.NewGuid()}";
      PackageVersionInfo? packageVersionInfo = await nuGetPackageService.GetLatestVersionsAsync(nonExistentPackage);

      packageVersionInfo.ShouldBeNull();
    }

    public static async Task GetLatestVersionsAsync_WithPrereleasePackage_ShouldReturnPrereleaseVersion()
    {
      NuGetPackageService nuGetPackageService = new();

      PackageVersionInfo? packageVersionInfo = await nuGetPackageService.GetLatestVersionsAsync("TimeWarp.Amuru");

      packageVersionInfo.ShouldNotBeNull();
      packageVersionInfo.PrereleaseVersion.ShouldNotBeNull();
    }
  }
}
