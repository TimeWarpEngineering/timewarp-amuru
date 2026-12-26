#region Purpose
// Fluent builder for `dotnet tool install`.
#endregion

#region Design
// Global, local, and tool-path are separate flags. The builder emits each one that was set
// and leaves an illegal combination for the CLI to reject.
#endregion

namespace TimeWarp.Amuru;

public class DotNetToolInstallBuilder : CommandBuilder<DotNetToolInstallBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private readonly string PackageId;

  public DotNetToolInstallBuilder(string packageId, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageId = packageId ?? throw new ArgumentNullException(nameof(packageId));
    CommandOptions = options;
  }

  public DotNetToolInstallBuilder Global() => DotNetArguments.Flag(this, "--global", "scope");

  public DotNetToolInstallBuilder Local() => DotNetArguments.Flag(this, "--local", "scope");

  public DotNetToolInstallBuilder WithToolPath(string toolPath) => DotNetArguments.Set(this, "--tool-path", toolPath);

  public DotNetToolInstallBuilder WithVersion(string version) => DotNetArguments.Set(this, "--version", version);

  public DotNetToolInstallBuilder WithConfigFile(string configFile) => DotNetArguments.Set(this, "--configfile", configFile);

  public DotNetToolInstallBuilder WithToolManifest(string toolManifest) => DotNetArguments.Set(this, "--tool-manifest", toolManifest);

  public DotNetToolInstallBuilder WithPrerelease() => DotNetArguments.Flag(this, "--prerelease");

  public DotNetToolInstallBuilder WithIgnoreFailedSources() => DotNetArguments.Flag(this, "--ignore-failed-sources");

  public DotNetToolInstallBuilder WithInteractive() => DotNetArguments.Flag(this, "--interactive");

  public DotNetToolInstallBuilder WithSource(string source) => DotNetArguments.Add(this, "--add-source", source);

  public DotNetToolInstallBuilder WithFramework(string framework) => DotNetArguments.Set(this, "--framework", framework);

  public DotNetToolInstallBuilder WithArchitecture(string arch) => DotNetArguments.Set(this, "--arch", arch);

  public override CommandResult Build()
  {
    return Shell.Run("dotnet", DotNetArguments.Build(["tool", "install", PackageId]), CommandOptions, StandardInput);
  }
}
