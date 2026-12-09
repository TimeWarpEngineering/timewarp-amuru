#region Purpose
// Fluent builder for `dotnet remove package`.
#endregion

#region Design
// The project path is inserted before the `package` token, matching
// `dotnet remove <project> package <id>`.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetRemovePackageBuilder RemovePackage(string packageName)
  {
    return new DotNetRemovePackageBuilder(packageName);
  }
}

public class DotNetRemovePackageBuilder : ICommandBuilder<DotNetRemovePackageBuilder>
{
  private readonly string PackageName;
  private string? Project;
  private CommandOptions CommandOptions = new();

  public DotNetRemovePackageBuilder(string packageName)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
  }

  public DotNetRemovePackageBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetRemovePackageBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetRemovePackageBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetRemovePackageBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetRemovePackageBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "remove", "package", PackageName };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Insert(1, Project);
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
