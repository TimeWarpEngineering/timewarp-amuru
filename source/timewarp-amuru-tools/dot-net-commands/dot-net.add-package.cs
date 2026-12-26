#region Purpose
// Fluent builder for `dotnet add package`.
#endregion

#region Design
// The project path is inserted before the `package` token
// (`dotnet add <project> package <id>`). Appending it would be parsed as another package id.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetAddPackageBuilder AddPackage(string packageName)
  {
    return new DotNetAddPackageBuilder(packageName);
  }

  public static DotNetAddPackageBuilder AddPackage(string packageName, string version)
  {
    return new DotNetAddPackageBuilder(packageName).WithVersion(version);
  }
}

public class DotNetAddPackageBuilder : CommandBuilder<DotNetAddPackageBuilder>
{
  private readonly string PackageName;
  private string? Project;
  private string? Framework;
  private string? Version;
  private string? PackageDirectory;
  private bool NoRestore;
  private bool Prerelease;
  private bool Interactive;
  private List<string> Sources = new();

  public DotNetAddPackageBuilder(string packageName)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
  }

  public DotNetAddPackageBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetAddPackageBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public DotNetAddPackageBuilder WithVersion(string version)
  {
    Version = version;
    return this;
  }

  public DotNetAddPackageBuilder WithPackageDirectory(string directory)
  {
    PackageDirectory = directory;
    return this;
  }

  public DotNetAddPackageBuilder WithNoRestore()
  {
    NoRestore = true;
    return this;
  }

  public DotNetAddPackageBuilder WithPrerelease()
  {
    Prerelease = true;
    return this;
  }

  public DotNetAddPackageBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetAddPackageBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetAddPackageBuilder WithSources(params string[] sources)
  {
    Sources.AddRange(sources);
    return this;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "add", "package", PackageName };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Insert(1, Project);
    }

    if (!string.IsNullOrWhiteSpace(Framework))
    {
      arguments.Add("--framework");
      arguments.Add(Framework);
    }

    if (!string.IsNullOrWhiteSpace(Version))
    {
      arguments.Add("--version");
      arguments.Add(Version);
    }

    if (!string.IsNullOrWhiteSpace(PackageDirectory))
    {
      arguments.Add("--package-directory");
      arguments.Add(PackageDirectory);
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
    }

    if (NoRestore)
    {
      arguments.Add("--no-restore");
    }

    if (Prerelease)
    {
      arguments.Add("--prerelease");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}
