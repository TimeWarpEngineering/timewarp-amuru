#region Purpose
// Fluent builder for dotnet run.
#endregion

#region Design
// --project and --file are mutually exclusive. The builder throws before it emits both.
// Terminal logger is one argument, --tl:<mode>. A separate mode token is parsed as the project path (MSB1009).
// --artifacts-path is the artifacts directory. --no-cache skips up-to-date checks and always builds.
// WithTimeout and WithTimeoutGracePeriod set CommandOptions. They are not command-line tokens.
// WithStandardInput is passed to Shell.Run. It is not a command-line token.
// Null is rejected. An empty string is immediate EOF.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetRunBuilder Run()
  {
    return new DotNetRunBuilder();
  }
}

public class DotNetRunBuilder : CommandBuilder<DotNetRunBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private const string ProjectAndFileExclusiveMessage =
    "WithProject and WithFile cannot be used together. dotnet run rejects --project and --file on the same command.";

  public DotNetRunBuilder WithProject(string project)
  {
    if (DotNetArguments.Has("--file"))
    {
      throw new InvalidOperationException(ProjectAndFileExclusiveMessage);
    }

    return DotNetArguments.Set(this, "--project", project);
  }

  public DotNetRunBuilder WithFile(string filePath)
  {
    if (DotNetArguments.Has("--project"))
    {
      throw new InvalidOperationException(ProjectAndFileExclusiveMessage);
    }

    return DotNetArguments.Set(this, "--file", filePath);
  }

  public DotNetRunBuilder WithConfiguration(string configuration) => DotNetArguments.Set(this, "--configuration", configuration);

  public DotNetRunBuilder WithFramework(string framework) => DotNetArguments.Set(this, "--framework", framework);

  public DotNetRunBuilder WithRuntime(string runtime) => DotNetArguments.Set(this, "--runtime", runtime);

  public DotNetRunBuilder WithNoRestore() => DotNetArguments.Flag(this, "--no-restore");

  public DotNetRunBuilder WithNoBuild() => DotNetArguments.Flag(this, "--no-build");

  public DotNetRunBuilder WithNoCache() => DotNetArguments.Flag(this, "--no-cache");

  public DotNetRunBuilder WithVerbosity(string verbosity) => DotNetArguments.Set(this, "--verbosity", verbosity);

  public DotNetRunBuilder WithArguments(params string[] arguments) => DotNetArguments.Append(this, arguments);

  public DotNetRunBuilder WithProcessEnvironmentVariable(string key, string value) => DotNetArguments.SetEnvironment(this, key, value);

  public DotNetRunBuilder WithArchitecture(string architecture) => DotNetArguments.Set(this, "--arch", architecture);

  public DotNetRunBuilder WithOperatingSystem(string operatingSystem) => DotNetArguments.Set(this, "--os", operatingSystem);

  public DotNetRunBuilder WithLaunchProfile(string profileName) => DotNetArguments.Set(this, "--launch-profile", profileName);

  public DotNetRunBuilder WithNoLaunchProfile() => DotNetArguments.Flag(this, "--no-launch-profile");

  public DotNetRunBuilder WithInteractive() => DotNetArguments.Flag(this, "--interactive");

  public DotNetRunBuilder WithTerminalLogger(string mode) => DotNetArguments.Set(this, "--tl:", mode);

  public DotNetRunBuilder WithProperty(string name, string value) => DotNetArguments.SetProperty(this, name, value);

  public DotNetRunBuilder WithProperties(Dictionary<string, string> properties) => DotNetArguments.SetProperties(this, properties);

  public DotNetRunBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    return DotNetArguments.Set(this, "--artifacts-path", artifactsPath);
  }

  public override CommandResult Build()
  {
    return Shell.Run("dotnet", DotNetArguments.Build(["run"], separate: true), CommandOptions, StandardInput);
  }
}
