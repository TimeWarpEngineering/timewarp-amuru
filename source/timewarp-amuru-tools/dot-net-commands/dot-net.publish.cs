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

public class DotNetPublishBuilder : CommandBuilder<DotNetPublishBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private string? Project;

  public DotNetPublishBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetPublishBuilder WithConfiguration(string configuration) => DotNetArguments.Set(this, "--configuration", configuration);

  public DotNetPublishBuilder WithFramework(string framework) => DotNetArguments.Set(this, "--framework", framework);

  public DotNetPublishBuilder WithRuntime(string runtime) => DotNetArguments.Set(this, "--runtime", runtime);

  public DotNetPublishBuilder WithArchitecture(string architecture) => DotNetArguments.Set(this, "--arch", architecture);

  public DotNetPublishBuilder WithOperatingSystem(string operatingSystem) => DotNetArguments.Set(this, "--os", operatingSystem);

  public DotNetPublishBuilder WithOutput(string outputPath) => DotNetArguments.Set(this, "--output", outputPath);

  public DotNetPublishBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    return DotNetArguments.Set(this, "--artifacts-path", artifactsPath);
  }

  public DotNetPublishBuilder WithVerbosity(Verbosity verbosity) => DotNetArguments.SetMode(this, "--verbosity", verbosity);

  public DotNetPublishBuilder WithTerminalLogger(TerminalLoggerMode terminalLoggerMode) => DotNetArguments.SetMode(this, "--tl:", terminalLoggerMode);

  public DotNetPublishBuilder WithManifest(string manifestFile) => DotNetArguments.Set(this, "--manifest", manifestFile);

  public DotNetPublishBuilder WithNoRestore() => DotNetArguments.Flag(this, "--no-restore");

  public DotNetPublishBuilder WithNoBuild() => DotNetArguments.Flag(this, "--no-build");

  public DotNetPublishBuilder WithNoDependencies() => DotNetArguments.Flag(this, "--no-dependencies");

  public DotNetPublishBuilder WithNoLogo() => DotNetArguments.Flag(this, "--nologo");

  public DotNetPublishBuilder WithSelfContained() => DotNetArguments.Flag(this, "--self-contained", "containment");

  public DotNetPublishBuilder WithNoSelfContained() => DotNetArguments.Flag(this, "--no-self-contained", "containment");

  public DotNetPublishBuilder WithForce() => DotNetArguments.Flag(this, "--force");

  public DotNetPublishBuilder WithInteractive() => DotNetArguments.Flag(this, "--interactive");

  public DotNetPublishBuilder WithReadyToRun() => DotNetArguments.SetProperty(this, "PublishReadyToRun", "true");

  public DotNetPublishBuilder WithSingleFile() => DotNetArguments.SetProperty(this, "PublishSingleFile", "true");

  public DotNetPublishBuilder WithTrimmed() => DotNetArguments.SetProperty(this, "PublishTrimmed", "true");

  public DotNetPublishBuilder WithSource(string source) => DotNetArguments.Add(this, "--source", source);

  public DotNetPublishBuilder WithSources(params string[] sources) => DotNetArguments.Add(this, "--source", sources);

  public DotNetPublishBuilder WithProperty(string name, string value) => DotNetArguments.SetProperty(this, name, value);

  public DotNetPublishBuilder WithProperties(Dictionary<string, string> properties) => DotNetArguments.SetProperties(this, properties);

  public override CommandResult Build()
  {
    List<string> arguments = new() { "publish" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    DotNetBuildTelemetry.Tag("publish", DotNetArguments, Project, CommandOptions.WorkingDirectory);
    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}
