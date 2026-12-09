#region Purpose
// Fluent builder for `dotnet tool install`.
#endregion

#region Design
// Global, local, and tool-path are separate flags. The builder emits each one that was set
// and leaves an illegal combination for the CLI to reject.
#endregion

namespace TimeWarp.Amuru;

public class DotNetToolInstallBuilder
{
  private readonly string PackageId;
  private CommandOptions CommandOptions;
  private bool IsGlobal;
  private bool IsLocal;
  private string? ToolPath;
  private string? Version;
  private string? ConfigFile;
  private string? ToolManifest;
  private bool IncludePrerelease;
  private bool IgnoreFailedSources;
  private bool IsInteractive;
  private List<string> PackageSources = new();
  private string? Framework;
  private string? Arch;

  public DotNetToolInstallBuilder(string packageId, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageId = packageId ?? throw new ArgumentNullException(nameof(packageId));
    CommandOptions = options;
  }

  public DotNetToolInstallBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetToolInstallBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetToolInstallBuilder Global()
  {
    IsGlobal = true;
    IsLocal = false;
    return this;
  }

  public DotNetToolInstallBuilder Local()
  {
    IsLocal = true;
    IsGlobal = false;
    return this;
  }

  public DotNetToolInstallBuilder WithToolPath(string toolPath)
  {
    ToolPath = toolPath;
    return this;
  }

  public DotNetToolInstallBuilder WithVersion(string version)
  {
    Version = version;
    return this;
  }

  public DotNetToolInstallBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public DotNetToolInstallBuilder WithToolManifest(string toolManifest)
  {
    ToolManifest = toolManifest;
    return this;
  }

  public DotNetToolInstallBuilder WithPrerelease()
  {
    IncludePrerelease = true;
    return this;
  }

  public DotNetToolInstallBuilder WithIgnoreFailedSources()
  {
    IgnoreFailedSources = true;
    return this;
  }

  public DotNetToolInstallBuilder WithInteractive()
  {
    IsInteractive = true;
    return this;
  }

  public DotNetToolInstallBuilder WithSource(string source)
  {
    PackageSources.Add(source);
    return this;
  }

  public DotNetToolInstallBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public DotNetToolInstallBuilder WithArchitecture(string arch)
  {
    Arch = arch;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "tool", "install", PackageId };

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

    if (!string.IsNullOrWhiteSpace(Version))
    {
      arguments.Add("--version");
      arguments.Add(Version);
    }

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
    }

    if (!string.IsNullOrWhiteSpace(ToolManifest))
    {
      arguments.Add("--tool-manifest");
      arguments.Add(ToolManifest);
    }

    if (!string.IsNullOrWhiteSpace(Framework))
    {
      arguments.Add("--framework");
      arguments.Add(Framework);
    }

    if (!string.IsNullOrWhiteSpace(Arch))
    {
      arguments.Add("--arch");
      arguments.Add(Arch);
    }

    foreach (string source in PackageSources)
    {
      arguments.Add("--add-source");
      arguments.Add(source);
    }

    if (IncludePrerelease)
    {
      arguments.Add("--prerelease");
    }

    if (IgnoreFailedSources)
    {
      arguments.Add("--ignore-failed-sources");
    }

    if (IsInteractive)
    {
      arguments.Add("--interactive");
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}
