#region Purpose
// Fluent builder for dotnet publish.
#endregion

#region Design
// Terminal logger is one argument, --tl:<mode>. A separate mode token is parsed as the project path (MSB1009).
// --artifacts-path is the artifacts directory, distinct from --output.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetPublishBuilder Publish()
  {
    return new DotNetPublishBuilder();
  }

  public static DotNetPublishBuilder Publish(string project)
  {
    return new DotNetPublishBuilder().WithProject(project);
  }
}

public partial class DotNetPublishBuilder : ICommandBuilder<DotNetPublishBuilder>
{
  private string? Project;
  private string? Configuration;
  private string? Framework;
  private string? Runtime;
  private string? Architecture;
  private string? OperatingSystem;
  private string? OutputPath;
  private string? ArtifactsPath;
  private string? Verbosity;
  private string? TerminalLogger;
  private string? ManifestFile;
  private bool NoRestore;
  private bool NoBuild;
  private bool NoDependencies;
  private bool NoLogo;
  private bool SelfContained;
  private bool NoSelfContained;
  private bool Force;
  private bool Interactive;
  private bool PublishReadyToRun;
  private bool PublishSingleFile;
  private bool PublishTrimmed;
  private List<string> Sources = new();
  private Dictionary<string, string> Properties = new();
  private CommandOptions CommandOptions = new();

  public DotNetPublishBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetPublishBuilder WithConfiguration(string configuration)
  {
    Configuration = configuration;
    return this;
  }

  public DotNetPublishBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public DotNetPublishBuilder WithRuntime(string runtime)
  {
    Runtime = runtime;
    return this;
  }

  public DotNetPublishBuilder WithArchitecture(string architecture)
  {
    Architecture = architecture;
    return this;
  }

  public DotNetPublishBuilder WithOperatingSystem(string operatingSystem)
  {
    OperatingSystem = operatingSystem;
    return this;
  }

  public DotNetPublishBuilder WithOutput(string outputPath)
  {
    OutputPath = outputPath;
    return this;
  }

  public DotNetPublishBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    ArtifactsPath = artifactsPath;
    return this;
  }

  public DotNetPublishBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetPublishBuilder WithTerminalLogger(string mode)
  {
    TerminalLogger = mode;
    return this;
  }

  public DotNetPublishBuilder WithManifest(string manifestFile)
  {
    ManifestFile = manifestFile;
    return this;
  }

  public DotNetPublishBuilder WithNoRestore()
  {
    NoRestore = true;
    return this;
  }

  public DotNetPublishBuilder WithNoBuild()
  {
    NoBuild = true;
    return this;
  }

  public DotNetPublishBuilder WithNoDependencies()
  {
    NoDependencies = true;
    return this;
  }

  public DotNetPublishBuilder WithNoLogo()
  {
    NoLogo = true;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "publish" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Configuration))
    {
      arguments.Add("--configuration");
      arguments.Add(Configuration);
    }

    if (!string.IsNullOrWhiteSpace(Framework))
    {
      arguments.Add("--framework");
      arguments.Add(Framework);
    }

    if (!string.IsNullOrWhiteSpace(Runtime))
    {
      arguments.Add("--runtime");
      arguments.Add(Runtime);
    }

    if (!string.IsNullOrWhiteSpace(Architecture))
    {
      arguments.Add("--arch");
      arguments.Add(Architecture);
    }

    if (!string.IsNullOrWhiteSpace(OperatingSystem))
    {
      arguments.Add("--os");
      arguments.Add(OperatingSystem);
    }

    if (!string.IsNullOrWhiteSpace(OutputPath))
    {
      arguments.Add("--output");
      arguments.Add(OutputPath);
    }

    if (!string.IsNullOrWhiteSpace(ArtifactsPath))
    {
      arguments.Add("--artifacts-path");
      arguments.Add(ArtifactsPath);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    if (!string.IsNullOrWhiteSpace(TerminalLogger))
    {
      arguments.Add($"--tl:{TerminalLogger}");
    }

    if (!string.IsNullOrWhiteSpace(ManifestFile))
    {
      arguments.Add("--manifest");
      arguments.Add(ManifestFile);
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
    }

    if (NoRestore)
    {
      arguments.Add("--no-restore");
    }

    if (NoBuild)
    {
      arguments.Add("--no-build");
    }

    if (NoDependencies)
    {
      arguments.Add("--no-dependencies");
    }

    if (NoLogo)
    {
      arguments.Add("--nologo");
    }

    if (SelfContained)
    {
      arguments.Add("--self-contained");
    }

    if (NoSelfContained)
    {
      arguments.Add("--no-self-contained");
    }

    if (Force)
    {
      arguments.Add("--force");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    if (PublishReadyToRun)
    {
      Properties["PublishReadyToRun"] = "true";
    }

    if (PublishSingleFile)
    {
      Properties["PublishSingleFile"] = "true";
    }

    if (PublishTrimmed)
    {
      Properties["PublishTrimmed"] = "true";
    }

    foreach (KeyValuePair<string, string> propertyKeyValuePair in Properties)
    {
      arguments.Add($"--property:{propertyKeyValuePair.Key}={propertyKeyValuePair.Value}");
    }

    DotNetBuildTelemetry.Tag("publish", Configuration, Properties, Project, CommandOptions.WorkingDirectory);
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
