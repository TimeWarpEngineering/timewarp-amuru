#region Purpose
// Fluent builder for `dotnet add package`.
#endregion

#region Design
// The project path is inserted before the `package` token
// (`dotnet add <project> package <id>`). Appending it would be parsed as another package id.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetAddPackageBuilder AddPackage(string packageName)
  {
    return new DotNetAddPackageBuilder(packageName);
  }

  public static DotNetAddPackageBuilder AddPackage(string packageName, string version)
  {
    return new DotNetAddPackageBuilder(packageName).WithVersion(version);
  }
}

public class DotNetAddPackageBuilder : ICommandBuilder<DotNetAddPackageBuilder>
{
  private readonly string PackageName;
  private string? Project;
  private string? Framework;
  private string? Version;
  private string? PackageDirectory;
  private bool NoRestore;
  private bool Prerelease;
  private bool Interactive;
  private List<string> Sources = new();
  private CommandOptions CommandOptions = new();

  public DotNetAddPackageBuilder(string packageName)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
  }

  public DotNetAddPackageBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetAddPackageBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public DotNetAddPackageBuilder WithVersion(string version)
  {
    Version = version;
    return this;
  }

  public DotNetAddPackageBuilder WithPackageDirectory(string directory)
  {
    PackageDirectory = directory;
    return this;
  }

  public DotNetAddPackageBuilder WithNoRestore()
  {
    NoRestore = true;
    return this;
  }

  public DotNetAddPackageBuilder WithPrerelease()
  {
    Prerelease = true;
    return this;
  }

  public DotNetAddPackageBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetAddPackageBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetAddPackageBuilder WithSources(params string[] sources)
  {
    Sources.AddRange(sources);
    return this;
  }

  public DotNetAddPackageBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetAddPackageBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetAddPackageBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetAddPackageBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "add", "package", PackageName };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Insert(1, Project);
    }

    if (!string.IsNullOrWhiteSpace(Framework))
    {
      arguments.Add("--framework");
      arguments.Add(Framework);
    }

    if (!string.IsNullOrWhiteSpace(Version))
    {
      arguments.Add("--version");
      arguments.Add(Version);
    }

    if (!string.IsNullOrWhiteSpace(PackageDirectory))
    {
      arguments.Add("--package-directory");
      arguments.Add(PackageDirectory);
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

    if (Prerelease)
    {
      arguments.Add("--prerelease");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}
