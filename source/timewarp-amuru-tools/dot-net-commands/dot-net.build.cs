#region Purpose
// Fluent builder for dotnet build.
#endregion

#region Design
// Terminal logger is one argument, --tl:<mode>. A separate mode token is parsed as the project path (MSB1009).
// --artifacts-path is the artifacts directory, distinct from --output.
// WithTimeout and WithTimeoutGracePeriod set CommandOptions. They are not command-line tokens.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetBuildBuilder Build()
  {
    return new DotNetBuildBuilder();
  }

  public static DotNetBuildBuilder Build(string project)
  {
    return new DotNetBuildBuilder().WithProject(project);
  }
}

public partial class DotNetBuildBuilder : ICommandBuilder<DotNetBuildBuilder>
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
  private bool NoRestore;
  private bool NoDependencies;
  private bool NoIncremental;
  private bool NoLogo;
  private bool Force;
  private bool Interactive;
  private Dictionary<string, string> Properties = new();
  private CommandOptions CommandOptions = new();

  public DotNetBuildBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetBuildBuilder WithConfiguration(string configuration)
  {
    Configuration = configuration;
    return this;
  }

  public DotNetBuildBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public DotNetBuildBuilder WithRuntime(string runtime)
  {
    Runtime = runtime;
    return this;
  }

  public DotNetBuildBuilder WithArchitecture(string architecture)
  {
    Architecture = architecture;
    return this;
  }

  public DotNetBuildBuilder WithOperatingSystem(string operatingSystem)
  {
    OperatingSystem = operatingSystem;
    return this;
  }

  public DotNetBuildBuilder WithOutput(string outputPath)
  {
    OutputPath = outputPath;
    return this;
  }

  public DotNetBuildBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    ArtifactsPath = artifactsPath;
    return this;
  }

  public DotNetBuildBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetBuildBuilder WithTerminalLogger(string mode)
  {
    TerminalLogger = mode;
    return this;
  }

  public DotNetBuildBuilder WithNoRestore()
  {
    NoRestore = true;
    return this;
  }

  public DotNetBuildBuilder WithNoDependencies()
  {
    NoDependencies = true;
    return this;
  }

  public DotNetBuildBuilder WithNoIncremental()
  {
    NoIncremental = true;
    return this;
  }

  public DotNetBuildBuilder WithNoLogo()
  {
    NoLogo = true;
    return this;
  }

  public DotNetBuildBuilder WithForce()
  {
    Force = true;
    return this;
  }

  public DotNetBuildBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetBuildBuilder WithProperty(string name, string value)
  {
    Properties[name] = value;
    return this;
  }

  public DotNetBuildBuilder WithProperties(Dictionary<string, string> properties)
  {
    ArgumentNullException.ThrowIfNull(properties);
    foreach (KeyValuePair<string, string> keyValuePair in properties)
    {
      Properties[keyValuePair.Key] = keyValuePair.Value;
    }

    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "build" };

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

    if (NoRestore)
    {
      arguments.Add("--no-restore");
    }

    if (NoDependencies)
    {
      arguments.Add("--no-dependencies");
    }

    if (NoIncremental)
    {
      arguments.Add("--no-incremental");
    }

    if (NoLogo)
    {
      arguments.Add("--nologo");
    }

    if (Force)
    {
      arguments.Add("--force");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    foreach (KeyValuePair<string, string> propertyKeyValuePair in Properties)
    {
      arguments.Add($"--property:{propertyKeyValuePair.Key}={propertyKeyValuePair.Value}");
    }

    DotNetBuildTelemetry.Tag("build", Configuration, Properties, Project, CommandOptions.WorkingDirectory);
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

  public async Task<CommandOutput> RunAndCaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAndCaptureAsync(cancellationToken).ConfigureAwait(false);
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