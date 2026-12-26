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
  private readonly DotNetArguments DotNetArguments = new();
  private readonly string PackageName;
  private string? Project;

  public DotNetAddPackageBuilder(string packageName)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
  }

  public DotNetAddPackageBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetAddPackageBuilder WithFramework(string framework) => DotNetArguments.Set(this, "--framework", framework);

  public DotNetAddPackageBuilder WithVersion(string version) => DotNetArguments.Set(this, "--version", version);

  public DotNetAddPackageBuilder WithPackageDirectory(string directory) => DotNetArguments.Set(this, "--package-directory", directory);

  public DotNetAddPackageBuilder WithNoRestore() => DotNetArguments.Flag(this, "--no-restore");

  public DotNetAddPackageBuilder WithPrerelease() => DotNetArguments.Flag(this, "--prerelease");

  public DotNetAddPackageBuilder WithInteractive() => DotNetArguments.Flag(this, "--interactive");

  public DotNetAddPackageBuilder WithSource(string source) => DotNetArguments.Add(this, "--source", source);

  public DotNetAddPackageBuilder WithSources(params string[] sources) => DotNetArguments.Add(this, "--source", sources);

  public override CommandResult Build()
  {
    List<string> arguments = new() { "add", "package", PackageName };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Insert(1, Project);
    }

    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}
