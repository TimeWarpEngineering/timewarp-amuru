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

public class DotNetMsBuildBuilder : CommandBuilder<DotNetMsBuildBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private string? Project;

  public DotNetMsBuildBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetMsBuildBuilder WithTarget(string target)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(target);
    return DotNetArguments.Add(this, "-t:", target);
  }

  public DotNetMsBuildBuilder WithProperty(string name, string value)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    ArgumentNullException.ThrowIfNull(value);
    return DotNetArguments.SetProperty(this, name, value, "-p:");
  }

  public DotNetMsBuildBuilder WithGetProperty(string name)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    return DotNetArguments.Add(this, "-getProperty:", name);
  }

  public DotNetMsBuildBuilder WithGetItem(string itemType)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(itemType);
    return DotNetArguments.Add(this, "-getItem:", itemType);
  }

  public DotNetMsBuildBuilder WithGetTargetResult(string target)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(target);
    return DotNetArguments.Add(this, "-getTargetResult:", target);
  }

  public DotNetMsBuildBuilder WithVerbosity(Verbosity verbosity) => DotNetArguments.SetMode(this, "-verbosity:", verbosity);

  public DotNetMsBuildBuilder WithRestore() => DotNetArguments.Flag(this, "-restore");

  public DotNetMsBuildBuilder WithNoLogo() => DotNetArguments.Flag(this, "-nologo");

  public DotNetMsBuildBuilder WithNodeReuse(bool reuse) => DotNetArguments.Flag(this, reuse ? "-nodeReuse:true" : "-nodeReuse:false", "-nodeReuse");

  public DotNetMsBuildBuilder WithBinaryLog() => DotNetArguments.Flag(this, "-bl");

  public DotNetMsBuildBuilder WithBinaryLog(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    return DotNetArguments.Flag(this, $"-bl:{path}", "-bl");
  }

  public override CommandResult Build()
  {
    List<string> arguments = ["msbuild"];

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    bool queryOnly = !DotNetArguments.Has("-t:") && !DotNetArguments.Has("-getTargetResult:") && !DotNetArguments.Has("-restore")
      && (DotNetArguments.Has("-getProperty:") || DotNetArguments.Has("-getItem:"));
    if (!queryOnly)
    {
      DotNetBuildTelemetry.Tag("msbuild", DotNetArguments, Project, CommandOptions.WorkingDirectory);
    }

    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}
