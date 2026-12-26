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

public class DotNetTestBuilder : CommandBuilder<DotNetTestBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private string? Project;

  public DotNetTestBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetTestBuilder WithConfiguration(string configuration) => DotNetArguments.Set(this, "--configuration", configuration);

  public DotNetTestBuilder WithFramework(string framework) => DotNetArguments.Set(this, "--framework", framework);

  public DotNetTestBuilder WithRuntime(string runtime) => DotNetArguments.Set(this, "--runtime", runtime);

  public DotNetTestBuilder WithArchitecture(string architecture) => DotNetArguments.Set(this, "--arch", architecture);

  public DotNetTestBuilder WithOperatingSystem(string operatingSystem) => DotNetArguments.Set(this, "--os", operatingSystem);

  public DotNetTestBuilder WithOutput(string outputPath) => DotNetArguments.Set(this, "--output", outputPath);

  public DotNetTestBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    return DotNetArguments.Set(this, "--artifacts-path", artifactsPath);
  }

  public DotNetTestBuilder WithVerbosity(Verbosity verbosity) => DotNetArguments.SetMode(this, "--verbosity", verbosity);

  public DotNetTestBuilder WithTerminalLogger(TerminalLoggerMode terminalLoggerMode) => DotNetArguments.SetMode(this, "--tl:", terminalLoggerMode);

  public DotNetTestBuilder WithFilter(string filter) => DotNetArguments.Set(this, "--filter", filter);

  public DotNetTestBuilder WithTestAdapterPath(string path) => DotNetArguments.Set(this, "--test-adapter-path", path);

  public DotNetTestBuilder WithResultsDirectory(string directory) => DotNetArguments.Set(this, "--results-directory", directory);

  public DotNetTestBuilder WithSettings(string settingsFile) => DotNetArguments.Set(this, "--settings", settingsFile);

  public DotNetTestBuilder WithLogger(string logger) => DotNetArguments.Add(this, "--logger", logger);

  public DotNetTestBuilder WithNoRestore() => DotNetArguments.Flag(this, "--no-restore");

  public DotNetTestBuilder WithNoBuild() => DotNetArguments.Flag(this, "--no-build");

  public DotNetTestBuilder WithNoLogo() => DotNetArguments.Flag(this, "--nologo");

  public DotNetTestBuilder WithBlame() => DotNetArguments.Flag(this, "--blame");

  public DotNetTestBuilder WithCollect(string dataCollector)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(dataCollector);
    return DotNetArguments.Set(this, "--collect", dataCollector);
  }

  public DotNetTestBuilder WithProperty(string name, string value) => DotNetArguments.SetProperty(this, name, value);

  public DotNetTestBuilder WithProperties(Dictionary<string, string> properties) => DotNetArguments.SetProperties(this, properties);

  public DotNetTestBuilder WithArguments(params string[] arguments) => DotNetArguments.Append(this, arguments);

  public override CommandResult Build()
  {
    List<string> arguments = new() { "test" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    DotNetBuildTelemetry.Tag("test", DotNetArguments, Project, CommandOptions.WorkingDirectory);
    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}
