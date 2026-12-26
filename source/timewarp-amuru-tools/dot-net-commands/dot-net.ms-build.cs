#region Purpose
// Fluent builder for dotnet msbuild. Task 151.
#endregion

#region Design
// MSBuild switches use the -name:value form. Each target, property, and -get* query is its own
// argument, emitted in the order the caller added it, so -t:Clean -t:Build runs Clean first.
// Setting a property name twice replaces the value and keeps its first position (MSBuild's last
// -p: would win anyway; one entry keeps the argv short).
// WithNodeReuse emits -nodeReuse:true or -nodeReuse:false. Omitting it leaves the switch off
// the command line, so MSBuild keeps its own default.
// Property and item queries alone skip telemetry. Targets, target results and restore still execute work.
// Telemetry is the same call dotnet build makes, with command word "msbuild": the configuration
// comes from a Configuration property, and build.publish_aot is false.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetMsBuildBuilder MsBuild()
  {
    return new DotNetMsBuildBuilder();
  }

  public static DotNetMsBuildBuilder MsBuild(string project)
  {
    return new DotNetMsBuildBuilder().WithProject(project);
  }
}

public class DotNetMsBuildBuilder : ICommandBuilder<DotNetMsBuildBuilder>
{
  private readonly List<string> Targets = [];
  private readonly List<KeyValuePair<string, string>> Properties = [];
  private readonly List<string> GetProperties = [];
  private readonly List<string> GetItems = [];
  private readonly List<string> GetTargetResults = [];
  private string? Project;
  private string? Verbosity;
  private string? BinaryLogPath;
  private bool BinaryLog;
  private bool Restore;
  private bool NoLogo;
  private bool? NodeReuse;
  private CommandOptions CommandOptions = new();

  public DotNetMsBuildBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetMsBuildBuilder WithTarget(string target)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(target);
    Targets.Add(target);
    return this;
  }

  public DotNetMsBuildBuilder WithProperty(string name, string value)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    ArgumentNullException.ThrowIfNull(value);
    int index = Properties.FindIndex(propertyKeyValuePair => string.Equals(propertyKeyValuePair.Key, name, StringComparison.Ordinal));
    KeyValuePair<string, string> entryKeyValuePair = new(name, value);
    if (index >= 0)
    {
      Properties[index] = entryKeyValuePair;
    }
    else
    {
      Properties.Add(entryKeyValuePair);
    }

    return this;
  }

  public DotNetMsBuildBuilder WithGetProperty(string name)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    GetProperties.Add(name);
    return this;
  }

  public DotNetMsBuildBuilder WithGetItem(string itemType)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(itemType);
    GetItems.Add(itemType);
    return this;
  }

  public DotNetMsBuildBuilder WithGetTargetResult(string target)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(target);
    GetTargetResults.Add(target);
    return this;
  }

  public DotNetMsBuildBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetMsBuildBuilder WithRestore()
  {
    Restore = true;
    return this;
  }

  public DotNetMsBuildBuilder WithNoLogo()
  {
    NoLogo = true;
    return this;
  }

  public DotNetMsBuildBuilder WithNodeReuse(bool reuse)
  {
    NodeReuse = reuse;
    return this;
  }

  public DotNetMsBuildBuilder WithBinaryLog()
  {
    BinaryLog = true;
    BinaryLogPath = null;
    return this;
  }

  public DotNetMsBuildBuilder WithBinaryLog(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    BinaryLog = true;
    BinaryLogPath = path;
    return this;
  }

  public DotNetMsBuildBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetMsBuildBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetMsBuildBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetMsBuildBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = ["msbuild"];

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    foreach (string target in Targets)
    {
      arguments.Add($"-t:{target}");
    }

    foreach (KeyValuePair<string, string> propertyKeyValuePair in Properties)
    {
      arguments.Add($"-p:{propertyKeyValuePair.Key}={propertyKeyValuePair.Value}");
    }

    foreach (string name in GetProperties)
    {
      arguments.Add($"-getProperty:{name}");
    }

    foreach (string itemType in GetItems)
    {
      arguments.Add($"-getItem:{itemType}");
    }

    foreach (string target in GetTargetResults)
    {
      arguments.Add($"-getTargetResult:{target}");
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add($"-verbosity:{Verbosity}");
    }

    if (Restore)
    {
      arguments.Add("-restore");
    }

    if (NoLogo)
    {
      arguments.Add("-nologo");
    }

    if (NodeReuse is bool reuse)
    {
      arguments.Add(reuse ? "-nodeReuse:true" : "-nodeReuse:false");
    }

    if (BinaryLog)
    {
      arguments.Add(BinaryLogPath is null ? "-bl" : $"-bl:{BinaryLogPath}");
    }

    bool queryOnly = Targets.Count == 0 && GetTargetResults.Count == 0 && !Restore
      && (GetProperties.Count > 0 || GetItems.Count > 0);
    if (!queryOnly)
    {
      Dictionary<string, string> telemetryProperties = new(StringComparer.Ordinal);
      foreach (KeyValuePair<string, string> propertyKeyValuePair in Properties)
      {
        telemetryProperties[propertyKeyValuePair.Key] = propertyKeyValuePair.Value;
      }

      DotNetBuildTelemetry.Tag("msbuild", null, telemetryProperties, Project, CommandOptions.WorkingDirectory);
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
