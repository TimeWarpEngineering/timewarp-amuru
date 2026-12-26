#region Purpose
// Fluent builder for `dotnet tool restore`.
#endregion

#region Design
// Extra feeds use `--add-source`, the spelling `dotnet tool` uses, not the `--source`
// spelling used by `dotnet restore`.
#endregion

namespace TimeWarp.Amuru;

public class DotNetToolRestoreBuilder : CommandBuilder<DotNetToolRestoreBuilder>
{
  private string? ConfigFile;
  private string? ToolManifest;
  private bool IgnoreFailedSources;
  private bool Interactive;
  private List<string> Sources = new();

  public DotNetToolRestoreBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetToolRestoreBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public DotNetToolRestoreBuilder WithToolManifest(string toolManifest)
  {
    ToolManifest = toolManifest;
    return this;
  }

  public DotNetToolRestoreBuilder WithIgnoreFailedSources()
  {
    IgnoreFailedSources = true;
    return this;
  }

  public DotNetToolRestoreBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetToolRestoreBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "tool", "restore" };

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

    foreach (string source in Sources)
    {
      arguments.Add("--add-source");
      arguments.Add(source);
    }

    if (IgnoreFailedSources)
    {
      arguments.Add("--ignore-failed-sources");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}
