#region Purpose
// Fluent builder for `dotnet list package`, including outdated, vulnerable, and deprecated reports.
#endregion

#region Design
// Outdated, vulnerable, deprecated, highest-minor, and highest-patch are independent flags
// on one builder. This file does not encode which combinations the CLI accepts.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetListPackagesBuilder ListPackages()
  {
    return new DotNetListPackagesBuilder();
  }

  public static DotNetListPackagesBuilder ListPackages(string project)
  {
    return new DotNetListPackagesBuilder().WithProject(project);
  }
}

public class DotNetListPackagesBuilder : ICommandBuilder<DotNetListPackagesBuilder>
{
  private string? Project;
  private string? Framework;
  private string? Verbosity;
  private string? Format;
  private string? OutputVersion;
  private string? Config;
  private bool ShowOutdated;
  private bool IncludesTransitive;
  private bool ShowVulnerable;
  private bool ShowDeprecated;
  private bool Interactive;
  private bool IncludesPrerelease;
  private bool UseHighestMinor;
  private bool UseHighestPatch;
  private List<string> Sources = new();
  private CommandOptions CommandOptions = new();

  public DotNetListPackagesBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetListPackagesBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public DotNetListPackagesBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetListPackagesBuilder WithFormat(string format)
  {
    Format = format;
    return this;
  }

  public DotNetListPackagesBuilder WithOutputVersion(string version)
  {
    OutputVersion = version;
    return this;
  }

  public DotNetListPackagesBuilder WithConfigFile(string config)
  {
    Config = config;
    return this;
  }

  public DotNetListPackagesBuilder Outdated()
  {
    ShowOutdated = true;
    return this;
  }

  public DotNetListPackagesBuilder IncludeTransitive()
  {
    IncludesTransitive = true;
    return this;
  }

  public DotNetListPackagesBuilder Vulnerable()
  {
    ShowVulnerable = true;
    return this;
  }

  public DotNetListPackagesBuilder Deprecated()
  {
    ShowDeprecated = true;
    return this;
  }

  public DotNetListPackagesBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetListPackagesBuilder IncludePrerelease()
  {
    IncludesPrerelease = true;
    return this;
  }

  public DotNetListPackagesBuilder HighestMinor()
  {
    UseHighestMinor = true;
    return this;
  }

  public DotNetListPackagesBuilder HighestPatch()
  {
    UseHighestPatch = true;
    return this;
  }

  public DotNetListPackagesBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetListPackagesBuilder WithSources(params string[] sources)
  {
    Sources.AddRange(sources);
    return this;
  }

  public DotNetListPackagesBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetListPackagesBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetListPackagesBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetListPackagesBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "list", "package" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Framework))
    {
      arguments.Add("--framework");
      arguments.Add(Framework);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    if (!string.IsNullOrWhiteSpace(Format))
    {
      arguments.Add("--format");
      arguments.Add(Format);
    }

    if (!string.IsNullOrWhiteSpace(OutputVersion))
    {
      arguments.Add("--output-version");
      arguments.Add(OutputVersion);
    }

    if (!string.IsNullOrWhiteSpace(Config))
    {
      arguments.Add("--config");
      arguments.Add(Config);
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
    }

    if (ShowOutdated)
    {
      arguments.Add("--outdated");
    }

    if (IncludesTransitive)
    {
      arguments.Add("--include-transitive");
    }

    if (ShowVulnerable)
    {
      arguments.Add("--vulnerable");
    }

    if (ShowDeprecated)
    {
      arguments.Add("--deprecated");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    if (IncludesPrerelease)
    {
      arguments.Add("--include-prerelease");
    }

    if (UseHighestMinor)
    {
      arguments.Add("--highest-minor");
    }

    if (UseHighestPatch)
    {
      arguments.Add("--highest-patch");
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

  public async Task<string[]> ToListAsync(CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await CaptureAsync(cancellationToken).ConfigureAwait(false);
    return commandOutput.Stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);
  }
}
