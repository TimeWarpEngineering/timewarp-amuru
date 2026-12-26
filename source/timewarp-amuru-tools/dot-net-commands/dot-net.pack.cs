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
  private string? Project;
  private string? Configuration;
  private string? Runtime;
  private string? OutputPath;
  private string? ArtifactsPath;
  private string? Verbosity;
  private string? TerminalLogger;
  private string? VersionSuffix;
  private bool NoRestore;
  private bool NoBuild;
  private bool NoDependencies;
  private bool NoLogo;
  private bool IncludesSymbols;
  private bool IncludesSource;
  private bool Force;
  private bool Interactive;
  private bool Serviceable;
  private readonly List<string> Sources = [];
  private readonly Dictionary<string, string> Properties = [];

  public DotNetPackBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetPackBuilder WithConfiguration(string configuration)
  {
    Configuration = configuration;
    return this;
  }

  public DotNetPackBuilder WithRuntime(string runtime)
  {
    Runtime = runtime;
    return this;
  }

  public DotNetPackBuilder WithOutput(string outputPath)
  {
    OutputPath = outputPath;
    return this;
  }

  public DotNetPackBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    ArtifactsPath = artifactsPath;
    return this;
  }

  public DotNetPackBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetPackBuilder WithTerminalLogger(string mode)
  {
    TerminalLogger = mode;
    return this;
  }

  public DotNetPackBuilder WithVersionSuffix(string suffix)
  {
    VersionSuffix = suffix;
    return this;
  }

  public DotNetPackBuilder WithNoRestore()
  {
    NoRestore = true;
    return this;
  }

  public DotNetPackBuilder WithNoBuild()
  {
    NoBuild = true;
    return this;
  }

  public DotNetPackBuilder WithNoDependencies()
  {
    NoDependencies = true;
    return this;
  }

  public DotNetPackBuilder WithNoLogo()
  {
    NoLogo = true;
    return this;
  }

  public DotNetPackBuilder IncludeSymbols()
  {
    IncludesSymbols = true;
    return this;
  }

  public DotNetPackBuilder IncludeSource()
  {
    IncludesSource = true;
    return this;
  }

  public DotNetPackBuilder WithForce()
  {
    Force = true;
    return this;
  }

  public DotNetPackBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetPackBuilder WithServiceable()
  {
    Serviceable = true;
    return this;
  }

  public DotNetPackBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetPackBuilder WithProperty(string name, string value)
  {
    Properties[name] = value;
    return this;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "pack" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Configuration))
    {
      arguments.Add("--configuration");
      arguments.Add(Configuration);
    }

    if (!string.IsNullOrWhiteSpace(Runtime))
    {
      arguments.Add("--runtime");
      arguments.Add(Runtime);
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

    if (!string.IsNullOrWhiteSpace(VersionSuffix))
    {
      arguments.Add("--version-suffix");
      arguments.Add(VersionSuffix);
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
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

    if (NoLogo)
    {
      arguments.Add("--nologo");
    }

    if (IncludesSymbols)
    {
      arguments.Add("--include-symbols");
    }

    if (IncludesSource)
    {
      arguments.Add("--include-source");
    }

    if (Force)
    {
      arguments.Add("--force");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    if (Serviceable)
    {
      arguments.Add("--serviceable");
    }

    foreach (KeyValuePair<string, string> propertyKeyValuePair in Properties)
    {
      arguments.Add($"--property:{propertyKeyValuePair.Key}={propertyKeyValuePair.Value}");
    }

    DotNetBuildTelemetry.Tag("pack", Configuration, Properties, Project, CommandOptions.WorkingDirectory);
    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}
