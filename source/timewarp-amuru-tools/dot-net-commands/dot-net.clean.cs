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
  private readonly DotNetArguments DotNetArguments = new();
  private string? Project;

  public DotNetCleanBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetCleanBuilder WithConfiguration(string configuration) => DotNetArguments.Set(this, "--configuration", configuration);

  public DotNetCleanBuilder WithFramework(string framework) => DotNetArguments.Set(this, "--framework", framework);

  public DotNetCleanBuilder WithRuntime(string runtime) => DotNetArguments.Set(this, "--runtime", runtime);

  public DotNetCleanBuilder WithOutput(string outputPath) => DotNetArguments.Set(this, "--output", outputPath);

  public DotNetCleanBuilder WithVerbosity(Verbosity verbosity) => DotNetArguments.SetMode(this, "--verbosity", verbosity);

  public DotNetCleanBuilder WithNoLogo() => DotNetArguments.Flag(this, "--nologo");

  public DotNetCleanBuilder WithProperty(string name, string value) => DotNetArguments.SetProperty(this, name, value);

  public DotNetCleanBuilder WithProperties(Dictionary<string, string> properties) => DotNetArguments.SetProperties(this, properties);

  public override CommandResult Build()
  {
    List<string> arguments = new() { "clean" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}
