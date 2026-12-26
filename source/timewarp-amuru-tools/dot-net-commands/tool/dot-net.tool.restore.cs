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
  private readonly DotNetArguments DotNetArguments = new();

  public DotNetToolRestoreBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetToolRestoreBuilder WithConfigFile(string configFile) => DotNetArguments.Set(this, "--configfile", configFile);

  public DotNetToolRestoreBuilder WithToolManifest(string toolManifest) => DotNetArguments.Set(this, "--tool-manifest", toolManifest);

  public DotNetToolRestoreBuilder WithIgnoreFailedSources() => DotNetArguments.Flag(this, "--ignore-failed-sources");

  public DotNetToolRestoreBuilder WithInteractive() => DotNetArguments.Flag(this, "--interactive");

  public DotNetToolRestoreBuilder WithSource(string source) => DotNetArguments.Add(this, "--add-source", source);

  public override CommandResult Build()
  {
    return Shell.Run("dotnet", DotNetArguments.Build(["tool", "restore"]), CommandOptions, StandardInput);
  }
}
