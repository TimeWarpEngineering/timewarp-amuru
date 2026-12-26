#region Purpose
// Fluent builder for `dotnet clean`.
#endregion

#region Design
// An MSBuild property is one `--property:Name=Value` token. A separate value token
// would be parsed as the project path.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetCleanBuilder Clean()
  {
    return new DotNetCleanBuilder();
  }

  public static DotNetCleanBuilder Clean(string project)
  {
    return new DotNetCleanBuilder().WithProject(project);
  }
}

public class DotNetCleanBuilder : CommandBuilder<DotNetCleanBuilder>
{
  private string? Project;
  private string? Configuration;
  private string? Framework;
  private string? Runtime;
  private string? OutputPath;
  private string? Verbosity;
  private bool NoLogo;
  private Dictionary<string, string> Properties = new();

  public DotNetCleanBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetCleanBuilder WithConfiguration(string configuration)
  {
    Configuration = configuration;
    return this;
  }

  public DotNetCleanBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public DotNetCleanBuilder WithRuntime(string runtime)
  {
    Runtime = runtime;
    return this;
  }

  public DotNetCleanBuilder WithOutput(string outputPath)
  {
    OutputPath = outputPath;
    return this;
  }

  public DotNetCleanBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetCleanBuilder WithNoLogo()
  {
    NoLogo = true;
    return this;
  }

  public DotNetCleanBuilder WithProperty(string name, string value)
  {
    Properties[name] = value;
    return this;
  }

  public DotNetCleanBuilder WithProperties(Dictionary<string, string> properties)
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
    List<string> arguments = new() { "clean" };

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

    if (!string.IsNullOrWhiteSpace(OutputPath))
    {
      arguments.Add("--output");
      arguments.Add(OutputPath);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    if (NoLogo)
    {
      arguments.Add("--nologo");
    }

    foreach (KeyValuePair<string, string> propertyKeyValuePair in Properties)
    {
      arguments.Add($"--property:{propertyKeyValuePair.Key}={propertyKeyValuePair.Value}");
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}