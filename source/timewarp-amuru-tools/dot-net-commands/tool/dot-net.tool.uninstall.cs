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
  private readonly string PackageId;
  private bool IsGlobal;
  private bool IsLocal;
  private string? ToolPath;
  private string? ToolManifest;

  public DotNetToolUninstallBuilder(string packageId, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageId = packageId ?? throw new ArgumentNullException(nameof(packageId));
    CommandOptions = options;
  }

  public DotNetToolUninstallBuilder Global()
  {
    IsGlobal = true;
    IsLocal = false;
    return this;
  }

  public DotNetToolUninstallBuilder Local()
  {
    IsLocal = true;
    IsGlobal = false;
    return this;
  }

  public DotNetToolUninstallBuilder WithToolPath(string toolPath)
  {
    ToolPath = toolPath;
    return this;
  }

  public DotNetToolUninstallBuilder WithToolManifest(string toolManifest)
  {
    ToolManifest = toolManifest;
    return this;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "tool", "uninstall", PackageId };

    if (IsGlobal)
    {
      arguments.Add("--global");
    }

    if (IsLocal)
    {
      arguments.Add("--local");
    }

    if (!string.IsNullOrWhiteSpace(ToolPath))
    {
      arguments.Add("--tool-path");
      arguments.Add(ToolPath);
    }

    if (!string.IsNullOrWhiteSpace(ToolManifest))
    {
      arguments.Add("--tool-manifest");
      arguments.Add(ToolManifest);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}
