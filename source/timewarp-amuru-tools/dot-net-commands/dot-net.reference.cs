#region Purpose
// Fluent builders for `dotnet reference add`, `list`, and `remove`.
#endregion

#region Design
// `--project` is emitted before the subcommand. Tokens after `add` or `remove` are the referenced projects,
// so the owning project cannot be appended.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetReferenceBuilder Reference()
  {
    return new DotNetReferenceBuilder();
  }

  public static DotNetReferenceBuilder Reference(string project)
  {
    return new DotNetReferenceBuilder().WithProject(project);
  }
}

public class DotNetReferenceBuilder
{
  private string? Project;
  private CommandOptions CommandOptions = new();

  public DotNetReferenceBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetReferenceBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetReferenceBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetReferenceBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetReferenceBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetReferenceAddBuilder Add(string projectPath)
  {
    return new DotNetReferenceAddBuilder(projectPath, Project, CommandOptions);
  }

  public DotNetReferenceAddBuilder Add(params string[] projectPaths)
  {
    return new DotNetReferenceAddBuilder(projectPaths, Project, CommandOptions);
  }

  public DotNetReferenceListBuilder List()
  {
    return new DotNetReferenceListBuilder(Project, CommandOptions);
  }

  public DotNetReferenceRemoveBuilder Remove(string projectPath)
  {
    return new DotNetReferenceRemoveBuilder(projectPath, Project, CommandOptions);
  }

  public DotNetReferenceRemoveBuilder Remove(params string[] projectPaths)
  {
    return new DotNetReferenceRemoveBuilder(projectPaths, Project, CommandOptions);
  }
}

public class DotNetReferenceAddBuilder
{
  private readonly string[] ProjectPaths;
  private readonly string? Project;
  private CommandOptions CommandOptions;

  public DotNetReferenceAddBuilder(string projectPath, string? project, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    ProjectPaths = [projectPath ?? throw new ArgumentNullException(nameof(projectPath))];
    Project = project;
    CommandOptions = options;
  }

  public DotNetReferenceAddBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetReferenceAddBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetReferenceAddBuilder(string[] projectPaths, string? project, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    ProjectPaths = projectPaths ?? throw new ArgumentNullException(nameof(projectPaths));
    Project = project;
    CommandOptions = options;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "reference" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    arguments.Add("add");
    arguments.AddRange(ProjectPaths);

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

public class DotNetReferenceListBuilder
{
  private readonly string? Project;
  private CommandOptions CommandOptions;

  public DotNetReferenceListBuilder(string? project, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Project = project;
    CommandOptions = options;
  }

  public DotNetReferenceListBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetReferenceListBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "reference" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    arguments.Add("list");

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

public class DotNetReferenceRemoveBuilder
{
  private readonly string[] ProjectPaths;
  private readonly string? Project;
  private CommandOptions CommandOptions;

  public DotNetReferenceRemoveBuilder(string projectPath, string? project, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    ProjectPaths = [projectPath ?? throw new ArgumentNullException(nameof(projectPath))];
    Project = project;
    CommandOptions = options;
  }

  public DotNetReferenceRemoveBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetReferenceRemoveBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetReferenceRemoveBuilder(string[] projectPaths, string? project, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    ProjectPaths = projectPaths ?? throw new ArgumentNullException(nameof(projectPaths));
    Project = project;
    CommandOptions = options;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "reference" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    arguments.Add("remove");
    arguments.AddRange(ProjectPaths);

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
