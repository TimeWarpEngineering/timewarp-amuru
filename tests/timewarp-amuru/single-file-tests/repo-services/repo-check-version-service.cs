#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for RepoCheckVersionService - validates version checking operations
#endregion

using System.Xml.Linq;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Repo_Services
{
  [TestTag("Repo")]
  public class RepoCheckVersionService_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<RepoCheckVersionService_Given_>();

    public static async Task Constructor_WithValidDependencies_ShouldSucceed()
    {
      MockNuGetPackageService nuGetServiceMockNuGetPackageService = new();

      RepoCheckVersionService repoCheckVersionService = new(nuGetServiceMockNuGetPackageService);
      repoCheckVersionService.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task CheckGitTagVersionAsync_WhenNotInGitRepo_ShouldReturnFalse()
    {
      MockNuGetPackageService nuGetServiceMockNuGetPackageService = new();

      RepoCheckVersionService repoCheckVersionService = new(nuGetPackageService: nuGetServiceMockNuGetPackageService);

      string tempDir = Path.Combine(Path.GetTempPath(), $"not-a-repo-{Guid.NewGuid()}");
      Directory.CreateDirectory(tempDir);

      string originalDir = Directory.GetCurrentDirectory();
      try
      {
        Directory.SetCurrentDirectory(tempDir);
        GitTagCheckResult gitTagCheckResult = await repoCheckVersionService.CheckGitTagVersionAsync();

        gitTagCheckResult.IsNewVersion.ShouldBeFalse();
        gitTagCheckResult.Version.ShouldBeEmpty();
        gitTagCheckResult.LatestReleaseTag.ShouldBeNull();
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        Directory.Delete(tempDir, recursive: true);
      }
    }

    public static async Task CheckGitTagVersionAsync_ShouldCompareVersions()
    {
      MockNuGetPackageService nuGetServiceMockNuGetPackageService = new();

      RepoCheckVersionService repoCheckVersionService = new(nuGetPackageService: nuGetServiceMockNuGetPackageService);

      string? repoRoot = Git.FindRoot();
      repoRoot.ShouldNotBeNull();
      string version = ReadVersionFromBuildProps(repoRoot);

      using (CommandMock.Enable(MockBehavior.Loose))
      {
        CommandMock.Setup("git", "-c", "versionsort.suffix=-", "tag", "--sort=-v:refname")
          .Returns("v999.0.0\nv1.0.0");
        CommandMock.Setup("git", "tag", "-l", $"v{version}")
          .Returns("");

        GitTagCheckResult gitTagCheckResult = await repoCheckVersionService.CheckGitTagVersionAsync();

        gitTagCheckResult.Version.ShouldNotBeEmpty();
        gitTagCheckResult.LatestReleaseTag.ShouldBe("v999.0.0");
        gitTagCheckResult.IsNewVersion.ShouldBeTrue();
        CommandMock.VerifyCalled("git", "-c", "versionsort.suffix=-", "tag", "--sort=-v:refname");
        CommandMock.VerifyCalled("git", "tag", "-l", $"v{version}");
      }
    }

    public static async Task CheckGitTagVersionAsync_WhenGitTagExists_ShouldReturnIsNewVersionFalse()
    {
      string? repoRoot = Git.FindRoot();
      repoRoot.ShouldNotBeNull();

      string version = ReadVersionFromBuildProps(repoRoot);
      string expectedTag = $"v{version}";

      MockNuGetPackageService nuGetServiceMockNuGetPackageService = new();

      RepoCheckVersionService repoCheckVersionService = new(nuGetPackageService: nuGetServiceMockNuGetPackageService);

      using (CommandMock.Enable(MockBehavior.Loose))
      {
        CommandMock.Setup("git", "-c", "versionsort.suffix=-", "tag", "--sort=-v:refname")
          .Returns(expectedTag);
        CommandMock.Setup("git", "tag", "-l", expectedTag)
          .Returns(expectedTag);

        GitTagCheckResult gitTagCheckResult = await repoCheckVersionService.CheckGitTagVersionAsync();

        gitTagCheckResult.IsNewVersion.ShouldBeFalse();
        gitTagCheckResult.Version.ShouldBe(version);
        gitTagCheckResult.LatestReleaseTag.ShouldBe(expectedTag);
        CommandMock.VerifyCalled("git", "tag", "-l", expectedTag);
      }
    }

    public static async Task CheckGitTagVersionAsync_WhenGitTagDoesNotExist_ShouldReturnIsNewVersionTrue()
    {
      string? repoRoot = Git.FindRoot();
      repoRoot.ShouldNotBeNull();

      string version = ReadVersionFromBuildProps(repoRoot);
      MockNuGetPackageService nuGetServiceMockNuGetPackageService = new();

      RepoCheckVersionService repoCheckVersionService = new(nuGetPackageService: nuGetServiceMockNuGetPackageService);

      using (CommandMock.Enable(MockBehavior.Loose))
      {
        CommandMock.Setup("git", "-c", "versionsort.suffix=-", "tag", "--sort=-v:refname")
          .Returns("v0.0.1");
        CommandMock.Setup("git", "tag", "-l", $"v{version}")
          .Returns("");

        GitTagCheckResult gitTagCheckResult = await repoCheckVersionService.CheckGitTagVersionAsync();

        gitTagCheckResult.IsNewVersion.ShouldBeTrue();
        gitTagCheckResult.Version.ShouldBe(version);
        gitTagCheckResult.LatestReleaseTag.ShouldBe("v0.0.1");
        CommandMock.VerifyCalled("git", "tag", "-l", $"v{version}");
      }
    }

    public static async Task CheckGitTagVersionAsync_WhenOlderExactTagExists_ShouldReturnIsNewVersionFalse()
    {
      string tempRoot = CreateTempRepo
      (
        """
        <Project>
          <PropertyGroup>
            <Version>1.0.0</Version>
          </PropertyGroup>
        </Project>
        """
      );
      string originalDir = Directory.GetCurrentDirectory();
      try
      {
        Directory.SetCurrentDirectory(tempRoot);
        RepoCheckVersionService repoCheckVersionService = new(new MockNuGetPackageService());

        using (CommandMock.Enable(MockBehavior.Strict))
        {
          CommandMock.Setup("git", "-c", "versionsort.suffix=-", "tag", "--sort=-v:refname")
            .Returns("v1.1.0\nv1.0.0");
          CommandMock.Setup("git", "tag", "-l", "v1.0.0")
            .Returns("v1.0.0");

          GitTagCheckResult gitTagCheckResult = await repoCheckVersionService.CheckGitTagVersionAsync();

          gitTagCheckResult.IsNewVersion.ShouldBeFalse();
          gitTagCheckResult.Version.ShouldBe("1.0.0");
          gitTagCheckResult.LatestReleaseTag.ShouldBe("v1.1.0");
        }
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        Directory.Delete(tempRoot, recursive: true);
      }
    }

    public static async Task CheckGitTagVersionAsync_WhenExactTagLookupFails_ShouldNotReportNew()
    {
      string? repoRoot = Git.FindRoot();
      repoRoot.ShouldNotBeNull();
      string version = ReadVersionFromBuildProps(repoRoot);
      RepoCheckVersionService repoCheckVersionService = new(new MockNuGetPackageService());

      using (CommandMock.Enable(MockBehavior.Strict))
      {
        CommandMock.Setup("git", "-c", "versionsort.suffix=-", "tag", "--sort=-v:refname")
          .Returns("v0.0.1");
        CommandMock.Setup("git", "tag", "-l", $"v{version}")
          .ReturnsError("fatal: not a git repository");

        GitTagCheckResult gitTagCheckResult = await repoCheckVersionService.CheckGitTagVersionAsync();

        gitTagCheckResult.IsNewVersion.ShouldBeFalse();
        gitTagCheckResult.Version.ShouldBe(version);
        gitTagCheckResult.LatestReleaseTag.ShouldBe("v0.0.1");
      }
    }

    public static async Task CheckNuGetVersionAsync_WhenVersionIsNew_ShouldReturnTrue()
    {
      string? repoRoot = Git.FindRoot();
      repoRoot.ShouldNotBeNull();

      string version = ReadVersionFromBuildProps(repoRoot);
      version.ShouldNotBe("1.0.0-beta.1");

      ConfigurableMockNuGetPackageService nuGetServiceConfigurableMockNuGetPackageService = new
      (
        new Dictionary<string, NuGetSearchResult?>
        {
          ["TestPackage"] = new NuGetSearchResult
          (
            "TestPackage",
            new List<NuGetPackageVersion>
            {
              new NuGetPackageVersion("1.0.0-beta.1")
            }
          )
        }
      );

      RepoCheckVersionService repoCheckVersionService = new(nuGetPackageService: nuGetServiceConfigurableMockNuGetPackageService);

      NuGetCheckResult nuGetCheckResult = await repoCheckVersionService.CheckNuGetVersionAsync(["TestPackage"]);

      nuGetCheckResult.IsNewVersion.ShouldBeTrue();
      nuGetCheckResult.LatestNuGetVersion.ShouldBe("1.0.0-beta.1");
      nuGetCheckResult.CheckedPackages.ShouldNotBeNull();
      nuGetCheckResult.CheckedPackages.Count.ShouldBe(1);
      nuGetCheckResult.CheckedPackages[0].ShouldBe("TestPackage");
      nuGetCheckResult.AlreadyPublishedPackages.ShouldBeNull();
    }

    public static async Task CheckNuGetVersionAsync_WhenVersionExists_ShouldReturnFalse()
    {
      string? repoRoot = Git.FindRoot();
      repoRoot.ShouldNotBeNull();

      string version = ReadVersionFromBuildProps(repoRoot);

      ConfigurableMockNuGetPackageService nuGetServiceConfigurableMockNuGetPackageService = new
      (
        new Dictionary<string, NuGetSearchResult?>
        {
          ["TestPackage"] = new NuGetSearchResult
          (
            "TestPackage",
            new List<NuGetPackageVersion>
            {
              new NuGetPackageVersion(version)
            }
          )
        }
      );

      RepoCheckVersionService repoCheckVersionService = new(nuGetPackageService: nuGetServiceConfigurableMockNuGetPackageService);

      NuGetCheckResult nuGetCheckResult = await repoCheckVersionService.CheckNuGetVersionAsync(["TestPackage"]);

      nuGetCheckResult.IsNewVersion.ShouldBeFalse();
      nuGetCheckResult.LatestNuGetVersion.ShouldBe(version);
      nuGetCheckResult.AlreadyPublishedPackages.ShouldNotBeNull();
      nuGetCheckResult.AlreadyPublishedPackages.Count.ShouldBe(1);
      nuGetCheckResult.AlreadyPublishedPackages[0].ShouldBe("TestPackage");
    }

    public static async Task CheckNuGetVersionAsync_WhenVersionIsUnlisted_ShouldTreatItAsPublished()
    {
      string? repoRoot = Git.FindRoot();
      repoRoot.ShouldNotBeNull();
      string version = ReadVersionFromBuildProps(repoRoot);

      ConfigurableMockNuGetPackageService nuGetServiceConfigurableMockNuGetPackageService = new
      (
        new Dictionary<string, NuGetSearchResult?>
        {
          ["TestPackage"] = new NuGetSearchResult
          (
            "TestPackage",
            new List<NuGetPackageVersion>
            {
              new NuGetPackageVersion("9.9.9", Listed: false),
              new NuGetPackageVersion(version, Listed: false),
              new NuGetPackageVersion("0.1.0", Listed: true)
            }
          )
        }
      );

      RepoCheckVersionService repoCheckVersionService = new(nuGetServiceConfigurableMockNuGetPackageService);
      NuGetCheckResult nuGetCheckResult = await repoCheckVersionService.CheckNuGetVersionAsync(["TestPackage"]);

      nuGetCheckResult.IsNewVersion.ShouldBeFalse();
      nuGetCheckResult.LatestNuGetVersion.ShouldBe("0.1.0");
      nuGetCheckResult.AlreadyPublishedPackages.ShouldNotBeNull();
      nuGetCheckResult.AlreadyPublishedPackages.ShouldContain("TestPackage");
    }

    public static async Task CheckNuGetVersionAsync_WhenToolsCsprojOverridesVersion_ShouldCompareThatVersion()
    {
      string tempRoot = CreateTempRepo
      (
        """
        <Project>
          <PropertyGroup>
            <Version>1.0.0</Version>
          </PropertyGroup>
        </Project>
        """,
        """
        <Project>
          <PropertyGroup>
            <PackageId>Example.Tools</PackageId>
            <Version>1.0.0-beta.2</Version>
          </PropertyGroup>
        </Project>
        """
      );
      string originalDir = Directory.GetCurrentDirectory();
      try
      {
        Directory.SetCurrentDirectory(tempRoot);
        ConfigurableMockNuGetPackageService nuGetServiceConfigurableMockNuGetPackageService = new
        (
          new Dictionary<string, NuGetSearchResult?>
          {
            ["Example.Tools"] = new NuGetSearchResult
            (
              "Example.Tools",
              new List<NuGetPackageVersion>
              {
                new NuGetPackageVersion("1.0.0"),
                new NuGetPackageVersion("1.0.0-beta.2", Listed: false)
              }
            )
          }
        );

        RepoCheckVersionService repoCheckVersionService = new(nuGetServiceConfigurableMockNuGetPackageService);
        NuGetCheckResult nuGetCheckResult = await repoCheckVersionService.CheckNuGetVersionAsync(["Example.Tools"]);

        nuGetCheckResult.Version.ShouldBe("1.0.0-beta.2");
        nuGetCheckResult.IsNewVersion.ShouldBeFalse();
        nuGetCheckResult.LatestNuGetVersion.ShouldBe("1.0.0");
        nuGetCheckResult.AlreadyPublishedPackages.ShouldNotBeNull();
        nuGetCheckResult.AlreadyPublishedPackages.ShouldContain("Example.Tools");
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        Directory.Delete(tempRoot, recursive: true);
      }
    }

    public static async Task CheckNuGetVersionAsync_WhenToolsHasNoCsprojVersion_ShouldUsePropsVersion()
    {
      string? repoRoot = Git.FindRoot();
      repoRoot.ShouldNotBeNull();
      string propsVersion = ReadVersionFromBuildProps(repoRoot);
      string toolsProject = Path.Combine(repoRoot, "source", "timewarp-amuru-tools", "timewarp-amuru-tools.csproj");
#pragma warning disable IDE0007
      XDocument toolsDocXDocument = XDocument.Load(toolsProject);
#pragma warning restore IDE0007
      bool hasLiteralVersion = toolsDocXDocument.Descendants("Version").Any(static versionXElement =>
      {
        string value = versionXElement.Value.Trim();
        return value.Length > 0 && !value.Contains("$(", StringComparison.Ordinal);
      });
      hasLiteralVersion.ShouldBeFalse();

      ConfigurableMockNuGetPackageService nuGetServiceConfigurableMockNuGetPackageService = new
      (
        new Dictionary<string, NuGetSearchResult?>
        {
          ["TimeWarp.Amuru.Tools"] = new NuGetSearchResult
          (
            "TimeWarp.Amuru.Tools",
            new List<NuGetPackageVersion>
            {
              new NuGetPackageVersion("0.0.1")
            }
          )
        }
      );

      RepoCheckVersionService repoCheckVersionService = new(nuGetServiceConfigurableMockNuGetPackageService);
      NuGetCheckResult nuGetCheckResult = await repoCheckVersionService.CheckNuGetVersionAsync(["TimeWarp.Amuru.Tools"]);

      nuGetCheckResult.Version.ShouldBe(propsVersion);
      nuGetCheckResult.IsNewVersion.ShouldBeTrue();
    }

    public static async Task CheckNuGetVersionAsync_WithEmptyPackages_ShouldReturnFalse()
    {
      MockNuGetPackageService nuGetServiceMockNuGetPackageService = new();

      RepoCheckVersionService repoCheckVersionService = new(nuGetPackageService: nuGetServiceMockNuGetPackageService);

      NuGetCheckResult nuGetCheckResult = await repoCheckVersionService.CheckNuGetVersionAsync([]);

      nuGetCheckResult.IsNewVersion.ShouldBeFalse();
      nuGetCheckResult.Version.ShouldBeEmpty();
      nuGetCheckResult.CheckedPackages.Count.ShouldBe(0);
    }

    private static string CreateTempRepo(string propsXml, string? toolsCsprojXml = null)
    {
      string tempRoot = Path.Combine
      (
        AppContext.BaseDirectory,
        "temp-fixtures",
        Guid.NewGuid().ToString("N")
      );
      Directory.CreateDirectory(Path.Combine(tempRoot, ".git"));
      string sourceDir = Path.Combine(tempRoot, "source");
      Directory.CreateDirectory(sourceDir);
      File.WriteAllText(Path.Combine(sourceDir, "Directory.Build.props"), propsXml);
      if (toolsCsprojXml != null)
      {
        string projectDir = Path.Combine(sourceDir, "example-tools");
        Directory.CreateDirectory(projectDir);
        File.WriteAllText(Path.Combine(projectDir, "example-tools.csproj"), toolsCsprojXml);
      }

      return tempRoot;
    }

    private static string ReadVersionFromBuildProps(string repoRoot)
    {
      string propsPath = Path.Combine(repoRoot, "source", "Directory.Build.props");
#pragma warning disable IDE0007
      XDocument docXDocument = XDocument.Load(propsPath);
#pragma warning restore IDE0007
      XNamespace nsXNamespace = "http://schemas.microsoft.com/developer/msbuild/2003";

      XElement? versionElementXElement = docXDocument.Descendants(nsXNamespace + "Version").FirstOrDefault();
      if (versionElementXElement == null)
      {
        versionElementXElement = docXDocument.Descendants("Version").FirstOrDefault();
      }

      string? version = versionElementXElement?.Value;
      version.ShouldNotBeNull();
      version.ShouldNotBeEmpty();
      return version;
    }

    private sealed class ConfigurableMockNuGetPackageService : INuGetPackageService
    {
      private readonly IReadOnlyDictionary<string, NuGetSearchResult?> ResultsByPackageId;

      public ConfigurableMockNuGetPackageService(IReadOnlyDictionary<string, NuGetSearchResult?> resultsByPackageId)
      {
        ResultsByPackageId = resultsByPackageId;
      }

      public Task<NuGetSearchResult?> SearchAsync(string packageId, CancellationToken cancellationToken = default)
      {
        ResultsByPackageId.TryGetValue(packageId, out NuGetSearchResult? nuGetSearchResult);
        return Task.FromResult(nuGetSearchResult);
      }

      public Task<PackageVersionInfo?> GetLatestVersionsAsync(string packageId, CancellationToken cancellationToken = default)
      {
        return Task.FromResult<PackageVersionInfo?>(null);
      }

      public string? ParseVersion(string version) => version;

      public int CompareVersions(string version1, string version2)
      {
        return string.Compare(version1, version2, StringComparison.OrdinalIgnoreCase);
      }

      public string GetUpdateType(string currentVersion, string latestVersion) => "none";
    }

    private sealed class MockNuGetPackageService : INuGetPackageService
    {
      public Task<NuGetSearchResult?> SearchAsync(string packageId, CancellationToken cancellationToken = default)
      {
        return Task.FromResult<NuGetSearchResult?>(null);
      }

      public Task<PackageVersionInfo?> GetLatestVersionsAsync(string packageId, CancellationToken cancellationToken = default)
      {
        return Task.FromResult<PackageVersionInfo?>(null);
      }

      public string? ParseVersion(string version) => version;

      public int CompareVersions(string version1, string version2)
      {
        return string.Compare(version1, version2, StringComparison.OrdinalIgnoreCase);
      }

      public string GetUpdateType(string currentVersion, string latestVersion) => "none";
    }
  }
}
