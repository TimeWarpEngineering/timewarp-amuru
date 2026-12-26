#region Purpose
// Fluent builder for dotnet restore.
#endregion

#region Design
// Terminal logger is one argument, --tl:<mode>. A separate mode token is parsed as the project path (MSB1009).
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetRestoreBuilder Restore()
  {
    return new DotNetRestoreBuilder();
  }

  public static DotNetRestoreBuilder Restore(string project)
  {
    return new DotNetRestoreBuilder().WithProject(project);
  }
}

public class DotNetRestoreBuilder : CommandBuilder<DotNetRestoreBuilder>
{
  private string? Project;
  private string? Runtime;
  private string? Verbosity;
  private string? PackagesDirectory;
  private string? LockFilePath;
  private string? TerminalLogger;
  private bool NoCache;
  private bool NoDependencies;
  private bool Interactive;
  private bool LockedMode;
  private bool Force;
  private List<string> Sources = new();
  private Dictionary<string, string> Properties = new();

  public DotNetRestoreBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetRestoreBuilder WithRuntime(string runtime)
  {
    Runtime = runtime;
    return this;
  }

  public DotNetRestoreBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetRestoreBuilder WithPackagesDirectory(string directory)
  {
    PackagesDirectory = directory;
    return this;
  }

  public DotNetRestoreBuilder WithLockFilePath(string lockFilePath)
  {
    LockFilePath = lockFilePath;
    return this;
  }

  public DotNetRestoreBuilder WithTerminalLogger(string mode)
  {
    TerminalLogger = mode;
    return this;
  }

  public DotNetRestoreBuilder WithNoCache()
  {
    NoCache = true;
    return this;
  }

  public DotNetRestoreBuilder WithNoDependencies()
  {
    NoDependencies = true;
    return this;
  }

  public DotNetRestoreBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetRestoreBuilder WithLockedMode()
  {
    LockedMode = true;
    return this;
  }

  public DotNetRestoreBuilder WithForce()
  {
    Force = true;
    return this;
  }

  public DotNetRestoreBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetRestoreBuilder WithSources(params string[] sources)
  {
    Sources.AddRange(sources);
    return this;
  }

  public DotNetRestoreBuilder WithProperty(string name, string value)
  {
    Properties[name] = value;
    return this;
  }

  public DotNetRestoreBuilder WithProperties(Dictionary<string, string> properties)
  {
    ArgumentNullException.ThrowIfNull(properties);
    foreach (KeyValuePair<string, string> keyValuePair in properties)
    {
      Properties[keyValuePair.Key] = keyValuePair.Value;
    }

    return this;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "restore" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Runtime))
    {
      arguments.Add("--runtime");
      arguments.Add(Runtime);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    if (!string.IsNullOrWhiteSpace(PackagesDirectory))
    {
      arguments.Add("--packages");
      arguments.Add(PackagesDirectory);
    }

    if (!string.IsNullOrWhiteSpace(LockFilePath))
    {
      arguments.Add("--lock-file-path");
      arguments.Add(LockFilePath);
    }

    if (!string.IsNullOrWhiteSpace(TerminalLogger))
    {
      arguments.Add($"--tl:{TerminalLogger}");
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
    }

    if (NoCache)
    {
      arguments.Add("--no-cache");
    }

    if (NoDependencies)
    {
      arguments.Add("--no-dependencies");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    if (LockedMode)
    {
      arguments.Add("--locked-mode");
    }

    if (Force)
    {
      arguments.Add("--force");
    }

    foreach (KeyValuePair<string, string> propertyKeyValuePair in Properties)
    {
      arguments.Add($"--property:{propertyKeyValuePair.Key}={propertyKeyValuePair.Value}");
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}