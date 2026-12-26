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
  private readonly DotNetArguments DotNetArguments = new();
  private string? Project;

  public DotNetRestoreBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetRestoreBuilder WithRuntime(string runtime) => DotNetArguments.Set(this, "--runtime", runtime);

  public DotNetRestoreBuilder WithVerbosity(Verbosity verbosity) => DotNetArguments.SetMode(this, "--verbosity", verbosity);

  public DotNetRestoreBuilder WithPackagesDirectory(string directory) => DotNetArguments.Set(this, "--packages", directory);

  public DotNetRestoreBuilder WithLockFilePath(string lockFilePath) => DotNetArguments.Set(this, "--lock-file-path", lockFilePath);

  public DotNetRestoreBuilder WithTerminalLogger(TerminalLoggerMode terminalLoggerMode) => DotNetArguments.SetMode(this, "--tl:", terminalLoggerMode);

  public DotNetRestoreBuilder WithNoCache() => DotNetArguments.Flag(this, "--no-cache");

  public DotNetRestoreBuilder WithNoDependencies() => DotNetArguments.Flag(this, "--no-dependencies");

  public DotNetRestoreBuilder WithInteractive() => DotNetArguments.Flag(this, "--interactive");

  public DotNetRestoreBuilder WithLockedMode() => DotNetArguments.Flag(this, "--locked-mode");

  public DotNetRestoreBuilder WithForce() => DotNetArguments.Flag(this, "--force");

  public DotNetRestoreBuilder WithSource(string source) => DotNetArguments.Add(this, "--source", source);

  public DotNetRestoreBuilder WithSources(params string[] sources) => DotNetArguments.Add(this, "--source", sources);

  public DotNetRestoreBuilder WithProperty(string name, string value) => DotNetArguments.SetProperty(this, name, value);

  public DotNetRestoreBuilder WithProperties(Dictionary<string, string> properties) => DotNetArguments.SetProperties(this, properties);

  public override CommandResult Build()
  {
    List<string> arguments = new() { "restore" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}
