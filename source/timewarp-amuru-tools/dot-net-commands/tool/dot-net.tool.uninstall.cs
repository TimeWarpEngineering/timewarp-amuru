#region Purpose
// Fluent builder for `dotnet tool uninstall`.
#endregion

#region Design
// The package id is positional. Location flags match install: global, local, or tool-path,
// plus an optional manifest path.
#endregion

namespace TimeWarp.Amuru;

public class DotNetToolUninstallBuilder : CommandBuilder<DotNetToolUninstallBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private readonly string PackageId;

  public DotNetToolUninstallBuilder(string packageId, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageId = packageId ?? throw new ArgumentNullException(nameof(packageId));
    CommandOptions = options;
  }

  public DotNetToolUninstallBuilder Global() => DotNetArguments.Flag(this, "--global", "scope");

  public DotNetToolUninstallBuilder Local() => DotNetArguments.Flag(this, "--local", "scope");

  public DotNetToolUninstallBuilder WithToolPath(string toolPath) => DotNetArguments.Set(this, "--tool-path", toolPath);

  public DotNetToolUninstallBuilder WithToolManifest(string toolManifest) => DotNetArguments.Set(this, "--tool-manifest", toolManifest);

  public override CommandResult Build()
  {
    return Shell.Run("dotnet", DotNetArguments.Build(["tool", "uninstall", PackageId]), CommandOptions, StandardInput);
  }
}
