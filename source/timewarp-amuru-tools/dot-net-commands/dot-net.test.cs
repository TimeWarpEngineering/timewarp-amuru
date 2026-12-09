#region Purpose
// Fluent builder for dotnet test.
#endregion

#region Design
// --collect requires a data collector name, so WithCollect takes that name.
// Terminal logger is one argument, --tl:<mode>. A separate mode token is parsed as the project path (MSB1009).
// WithArguments appends tokens verbatim for options with no typed method, including Microsoft.Testing.Platform extension options. It does not insert --.
// --artifacts-path is the artifacts directory, distinct from --output.
// WithTimeout and WithTimeoutGracePeriod set CommandOptions. They are not command-line tokens.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetTestBuilder Test()
  {
    return new DotNetTestBuilder();
  }
}

public partial class DotNetTestBuilder : ICommandBuilder<DotNetTestBuilder>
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
  private string? Filter;
  private string? TestAdapterPath;
  private string? ResultsDirectory;
  private string? SettingsFile;
  private bool NoRestore;
  private bool NoBuild;
  private bool NoLogo;
  private bool Blame;
  private string? Collect;
  private List<string> Loggers = new();
  private readonly List<string> ExtraArguments = [];
  private Dictionary<string, string> Properties = new();
  private CommandOptions CommandOptions = new();

  public DotNetTestBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetTestBuilder WithConfiguration(string configuration)
  {
    Configuration = configuration;
    return this;
  }

  public DotNetTestBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public DotNetTestBuilder WithRuntime(string runtime)
  {
    Runtime = runtime;
    return this;
  }

  public DotNetTestBuilder WithArchitecture(string architecture)
  {
    Architecture = architecture;
    return this;
  }

  public DotNetTestBuilder WithOperatingSystem(string operatingSystem)
  {
    OperatingSystem = operatingSystem;
    return this;
  }

  public DotNetTestBuilder WithOutput(string outputPath)
  {
    OutputPath = outputPath;
    return this;
  }

  public DotNetTestBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    ArtifactsPath = artifactsPath;
    return this;
  }

  public DotNetTestBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetTestBuilder WithTerminalLogger(string mode)
  {
    TerminalLogger = mode;
    return this;
  }

  public DotNetTestBuilder WithFilter(string filter)
  {
    Filter = filter;
    return this;
  }

  public DotNetTestBuilder WithTestAdapterPath(string path)
  {
    TestAdapterPath = path;
    return this;
  }

  public DotNetTestBuilder WithResultsDirectory(string directory)
  {
    ResultsDirectory = directory;
    return this;
  }

  public DotNetTestBuilder WithSettings(string settingsFile)
  {
    SettingsFile = settingsFile;
    return this;
  }

  public DotNetTestBuilder WithLogger(string logger)
  {
    Loggers.Add(logger);
    return this;
  }

  public DotNetTestBuilder WithNoRestore()
  {
    NoRestore = true;
    return this;
  }

  public DotNetTestBuilder WithNoBuild()
  {
    NoBuild = true;
    return this;
  }

  public DotNetTestBuilder WithNoLogo()
  {
    NoLogo = true;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "test" };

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

    if (!string.IsNullOrWhiteSpace(Filter))
    {
      arguments.Add("--filter");
      arguments.Add(Filter);
    }

    if (!string.IsNullOrWhiteSpace(TestAdapterPath))
    {
      arguments.Add("--test-adapter-path");
      arguments.Add(TestAdapterPath);
    }

    if (!string.IsNullOrWhiteSpace(ResultsDirectory))
    {
      arguments.Add("--results-directory");
      arguments.Add(ResultsDirectory);
    }

    if (!string.IsNullOrWhiteSpace(SettingsFile))
    {
      arguments.Add("--settings");
      arguments.Add(SettingsFile);
    }

    foreach (string logger in Loggers)
    {
      arguments.Add("--logger");
      arguments.Add(logger);
    }

    if (NoRestore)
    {
      arguments.Add("--no-restore");
    }

    if (NoBuild)
    {
      arguments.Add("--no-build");
    }

    if (NoLogo)
    {
      arguments.Add("--nologo");
    }

    if (Blame)
    {
      arguments.Add("--blame");
    }

    if (!string.IsNullOrWhiteSpace(Collect))
    {
      arguments.Add("--collect");
      arguments.Add(Collect);
    }

    foreach (KeyValuePair<string, string> propertyKeyValuePair in Properties)
    {
      arguments.Add($"--property:{propertyKeyValuePair.Key}={propertyKeyValuePair.Value}");
    }

    arguments.AddRange(ExtraArguments);

    DotNetBuildTelemetry.Tag("test", Configuration, Properties, Project, CommandOptions.WorkingDirectory);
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