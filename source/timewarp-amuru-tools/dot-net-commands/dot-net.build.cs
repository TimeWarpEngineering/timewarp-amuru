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

public class DotNetBuildBuilder : CommandBuilder<DotNetBuildBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private string? Project;

  public DotNetBuildBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetBuildBuilder WithConfiguration(string configuration) => DotNetArguments.Set(this, "--configuration", configuration);

  public DotNetBuildBuilder WithFramework(string framework) => DotNetArguments.Set(this, "--framework", framework);

  public DotNetBuildBuilder WithRuntime(string runtime) => DotNetArguments.Set(this, "--runtime", runtime);

  public DotNetBuildBuilder WithArchitecture(string architecture) => DotNetArguments.Set(this, "--arch", architecture);

  public DotNetBuildBuilder WithOperatingSystem(string operatingSystem) => DotNetArguments.Set(this, "--os", operatingSystem);

  public DotNetBuildBuilder WithOutput(string outputPath) => DotNetArguments.Set(this, "--output", outputPath);

  public DotNetBuildBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    return DotNetArguments.Set(this, "--artifacts-path", artifactsPath);
  }

  public DotNetBuildBuilder WithVerbosity(Verbosity verbosity) => DotNetArguments.SetMode(this, "--verbosity", verbosity);

  public DotNetBuildBuilder WithTerminalLogger(TerminalLoggerMode terminalLoggerMode) => DotNetArguments.SetMode(this, "--tl:", terminalLoggerMode);

  public DotNetBuildBuilder WithNoRestore() => DotNetArguments.Flag(this, "--no-restore");

  public DotNetBuildBuilder WithNoDependencies() => DotNetArguments.Flag(this, "--no-dependencies");

  public DotNetBuildBuilder WithNoIncremental() => DotNetArguments.Flag(this, "--no-incremental");

  public DotNetBuildBuilder WithNoLogo() => DotNetArguments.Flag(this, "--nologo");

  public DotNetBuildBuilder WithForce() => DotNetArguments.Flag(this, "--force");

  public DotNetBuildBuilder WithInteractive() => DotNetArguments.Flag(this, "--interactive");

  public DotNetBuildBuilder WithProperty(string name, string value) => DotNetArguments.SetProperty(this, name, value);

  public DotNetBuildBuilder WithProperties(Dictionary<string, string> properties) => DotNetArguments.SetProperties(this, properties);

  public override CommandResult Build()
  {
    List<string> arguments = new() { "build" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    DotNetBuildTelemetry.Tag("build", DotNetArguments, Project, CommandOptions.WorkingDirectory);
    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}
