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

  public DotNetToolUninstallBuilder WithLocation(ToolLocation toolLocation)
  {
    ArgumentNullException.ThrowIfNull(toolLocation);
    return DotNetArguments.Choice(this, "scope", toolLocation.Flag, toolLocation.Value);
  }

  public DotNetToolUninstallBuilder WithToolManifest(string toolManifest) => DotNetArguments.Set(this, "--tool-manifest", toolManifest);

  public override CommandResult Build()
  {
    return Shell.Run("dotnet", DotNetArguments.Build(["tool", "uninstall", PackageId]), CommandOptions, StandardInput);
  }
}
