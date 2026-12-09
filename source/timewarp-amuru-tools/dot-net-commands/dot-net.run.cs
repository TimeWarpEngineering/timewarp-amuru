#region Purpose
// Fluent builder for dotnet run.
#endregion

#region Design
// --project and --file are mutually exclusive. The builder throws before it emits both.
// Terminal logger is one argument, --tl:<mode>. A separate mode token is parsed as the project path (MSB1009).
// --artifacts-path is the artifacts directory. --no-cache skips up-to-date checks and always builds.
// --nologo is emitted before program arguments. dotnet run forwards that token to the program.
// WithTimeout and WithTimeoutGracePeriod set CommandOptions. They are not command-line tokens.
// WithStandardInput is passed to Shell.Run. It is not a command-line token.
// Null is rejected. An empty string is immediate EOF.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetRunBuilder Run()
  {
    return new DotNetRunBuilder();
  }
}

public partial class DotNetRunBuilder : ICommandBuilder<DotNetRunBuilder>
{
  private const string ProjectAndFileExclusiveMessage =
    "WithProject and WithFile cannot be used together. dotnet run rejects --project and --file on the same command.";

  private string? Project;
  private string? File;
  private string? Configuration;
  private string? Framework;
  private string? Runtime;
  private string? Architecture;
  private string? OperatingSystem;
  private string? LaunchProfile;
  private string? ArtifactsPath;
  private bool NoRestore;
  private bool NoBuild;
  private bool NoDependencies;
  private bool NoCache;
  private bool NoLogo;
  private bool NoLaunchProfile;
  private bool Force;
  private bool Interactive;
  private string? Verbosity;
  private string? TerminalLogger;
  private readonly Dictionary<string, string> Properties = [];
  private readonly Dictionary<string, string> EnvironmentVariables = [];
  private string[]? ProgramArguments;
  private string? StandardInput;
  private CommandOptions CommandOptions = new();

  public DotNetRunBuilder WithProject(string project)
  {
    if (!string.IsNullOrWhiteSpace(File))
    {
      throw new InvalidOperationException(ProjectAndFileExclusiveMessage);
    }

    Project = project;
    return this;
  }

  public DotNetRunBuilder WithFile(string filePath)
  {
    if (!string.IsNullOrWhiteSpace(Project))
    {
      throw new InvalidOperationException(ProjectAndFileExclusiveMessage);
    }

    File = filePath;
    return this;
  }

  public DotNetRunBuilder WithConfiguration(string configuration)
  {
    Configuration = configuration;
    return this;
  }

  public DotNetRunBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public DotNetRunBuilder WithRuntime(string runtime)
  {
    Runtime = runtime;
    return this;
  }

  public DotNetRunBuilder WithNoRestore()
  {
    NoRestore = true;
    return this;
  }

  public DotNetRunBuilder WithNoBuild()
  {
    NoBuild = true;
    return this;
  }

  public DotNetRunBuilder WithNoDependencies()
  {
    NoDependencies = true;
    return this;
  }

  public DotNetRunBuilder WithNoCache()
  {
    NoCache = true;
    return this;
  }

  public DotNetRunBuilder WithNoLogo()
  {
    NoLogo = true;
    return this;
  }

  public DotNetRunBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetRunBuilder WithArguments(params string[]? arguments)
  {
    ProgramArguments = arguments;
    return this;
  }

  public DotNetRunBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetRunBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetRunBuilder WithProcessEnvironmentVariable(string key, string value)
  {
    EnvironmentVariables[key] = value;
    return this;
  }

  public CommandResult Build()
  {
    if (!string.IsNullOrWhiteSpace(Project) && !string.IsNullOrWhiteSpace(File))
    {
      throw new InvalidOperationException(ProjectAndFileExclusiveMessage);
    }

    List<string> arguments = new() { "run" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(File))
    {
      arguments.Add("--file");
      arguments.Add(File);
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

    if (!string.IsNullOrWhiteSpace(LaunchProfile))
    {
      arguments.Add("--launch-profile");
      arguments.Add(LaunchProfile);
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

    if (NoBuild)
    {
      arguments.Add("--no-build");
    }

    if (NoDependencies)
    {
      arguments.Add("--no-dependencies");
    }

    if (NoCache)
    {
      arguments.Add("--no-cache");
    }

    if (NoLogo)
    {
      arguments.Add("--nologo");
    }

    if (!string.IsNullOrWhiteSpace(ArtifactsPath))
    {
      arguments.Add("--artifacts-path");
      arguments.Add(ArtifactsPath);
    }

    if (NoLaunchProfile)
    {
      arguments.Add("--no-launch-profile");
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

    foreach (KeyValuePair<string, string> envVarKeyValuePair in EnvironmentVariables)
    {
      arguments.Add("-e");
      arguments.Add($"{envVarKeyValuePair.Key}={envVarKeyValuePair.Value}");
    }

    if (ProgramArguments?.Length > 0)
    {
      arguments.Add("--");
      arguments.AddRange(ProgramArguments);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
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