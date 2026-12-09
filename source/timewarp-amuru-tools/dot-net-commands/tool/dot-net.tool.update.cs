#region Purpose
// Fluent builder for `dotnet tool update`.
#endregion

#region Design
// Update keeps the install location flags and adds feed, prerelease, and interactive options.
// There is no version pin; the CLI selects the newest match.
#endregion

namespace TimeWarp.Amuru;

public class DotNetToolUpdateBuilder
{
  private readonly string PackageId;
  private CommandOptions CommandOptions;
  private bool IsGlobal;
  private bool IsLocal;
  private string? ToolPath;
  private string? ConfigFile;
  private string? ToolManifest;
  private bool IncludePrerelease;
  private bool IgnoreFailedSources;
  private bool IsInteractive;
  private List<string> PackageSources = new();

  public DotNetToolUpdateBuilder(string packageId, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageId = packageId ?? throw new ArgumentNullException(nameof(packageId));
    CommandOptions = options;
  }

  public DotNetToolUpdateBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetToolUpdateBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetToolUpdateBuilder Global()
  {
    IsGlobal = true;
    IsLocal = false;
    return this;
  }

  public DotNetToolUpdateBuilder Local()
  {
    IsLocal = true;
    IsGlobal = false;
    return this;
  }

  public DotNetToolUpdateBuilder WithToolPath(string toolPath)
  {
    ToolPath = toolPath;
    return this;
  }

  public DotNetToolUpdateBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public DotNetToolUpdateBuilder WithToolManifest(string toolManifest)
  {
    ToolManifest = toolManifest;
    return this;
  }

  public DotNetToolUpdateBuilder WithPrerelease()
  {
    IncludePrerelease = true;
    return this;
  }

  public DotNetToolUpdateBuilder WithIgnoreFailedSources()
  {
    IgnoreFailedSources = true;
    return this;
  }

  public DotNetToolUpdateBuilder WithInteractive()
  {
    IsInteractive = true;
    return this;
  }

  public DotNetToolUpdateBuilder WithSource(string source)
  {
    PackageSources.Add(source);
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "tool", "update", PackageId };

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
