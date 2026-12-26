#region Purpose
// Fluent builder for dotnet pack.
#endregion

#region Design
// dotnet pack has no --framework switch (MSB1001). Terminal logger is one argument, --tl:<mode>.
// --artifacts-path is the artifacts directory, distinct from --output.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetPackBuilder Pack()
  {
    return new DotNetPackBuilder();
  }

  public static DotNetPackBuilder Pack(string project)
  {
    return new DotNetPackBuilder().WithProject(project);
  }
}

public class DotNetPackBuilder : CommandBuilder<DotNetPackBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private string? Project;

  public DotNetPackBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetPackBuilder WithConfiguration(string configuration) => DotNetArguments.Set(this, "--configuration", configuration);

  public DotNetPackBuilder WithRuntime(string runtime) => DotNetArguments.Set(this, "--runtime", runtime);

  public DotNetPackBuilder WithOutput(string outputPath) => DotNetArguments.Set(this, "--output", outputPath);

  public DotNetPackBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    return DotNetArguments.Set(this, "--artifacts-path", artifactsPath);
  }

  public DotNetPackBuilder WithVerbosity(Verbosity verbosity) => DotNetArguments.SetMode(this, "--verbosity", verbosity);

  public DotNetPackBuilder WithTerminalLogger(TerminalLoggerMode terminalLoggerMode) => DotNetArguments.SetMode(this, "--tl:", terminalLoggerMode);

  public DotNetPackBuilder WithVersionSuffix(string suffix) => DotNetArguments.Set(this, "--version-suffix", suffix);

  public DotNetPackBuilder WithNoRestore() => DotNetArguments.Flag(this, "--no-restore");

  public DotNetPackBuilder WithNoBuild() => DotNetArguments.Flag(this, "--no-build");

  public DotNetPackBuilder WithNoDependencies() => DotNetArguments.Flag(this, "--no-dependencies");

  public DotNetPackBuilder WithNoLogo() => DotNetArguments.Flag(this, "--nologo");

  public DotNetPackBuilder IncludeSymbols() => DotNetArguments.Flag(this, "--include-symbols");

  public DotNetPackBuilder IncludeSource() => DotNetArguments.Flag(this, "--include-source");

  public DotNetPackBuilder WithForce() => DotNetArguments.Flag(this, "--force");

  public DotNetPackBuilder WithInteractive() => DotNetArguments.Flag(this, "--interactive");

  public DotNetPackBuilder WithServiceable() => DotNetArguments.Flag(this, "--serviceable");

  public DotNetPackBuilder WithSource(string source) => DotNetArguments.Add(this, "--source", source);

  public DotNetPackBuilder WithProperty(string name, string value) => DotNetArguments.SetProperty(this, name, value);

  public override CommandResult Build()
  {
    List<string> arguments = new() { "pack" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    DotNetBuildTelemetry.Tag("pack", DotNetArguments, Project, CommandOptions.WorkingDirectory);
    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}
