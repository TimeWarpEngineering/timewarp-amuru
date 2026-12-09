#region Purpose
// Fluent builders for `dotnet sln` add, list, remove, and migrate.
#endregion

#region Design
// When a solution file is set, it is the token immediately after `sln` and before the subcommand.
// Projects passed to add or remove are positional after that subcommand.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetSlnBuilder Sln()
  {
    return new DotNetSlnBuilder();
  }

  public static DotNetSlnBuilder Sln(string slnFile)
  {
    return new DotNetSlnBuilder().WithSolutionFile(slnFile);
  }
}

public class DotNetSlnBuilder
{
  private string? SlnFile;
  private CommandOptions CommandOptions = new();

  public DotNetSlnBuilder WithSolutionFile(string slnFile)
  {
    SlnFile = slnFile;
    return this;
  }

  public DotNetSlnBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetSlnBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetSlnBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetSlnBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetSlnAddBuilder Add(string projectPath)
  {
    return new DotNetSlnAddBuilder(projectPath, SlnFile, CommandOptions);
  }

  public DotNetSlnAddBuilder Add(params string[] projectPaths)
  {
    return new DotNetSlnAddBuilder(projectPaths, SlnFile, CommandOptions);
  }

  public DotNetSlnListBuilder List()
  {
    return new DotNetSlnListBuilder(SlnFile, CommandOptions);
  }

  public DotNetSlnRemoveBuilder Remove(string projectPath)
  {
    return new DotNetSlnRemoveBuilder(projectPath, SlnFile, CommandOptions);
  }

  public DotNetSlnRemoveBuilder Remove(params string[] projectPaths)
  {
    return new DotNetSlnRemoveBuilder(projectPaths, SlnFile, CommandOptions);
  }

  public DotNetSlnMigrateBuilder Migrate()
  {
    return new DotNetSlnMigrateBuilder(SlnFile, CommandOptions);
  }
}

public class DotNetSlnAddBuilder
{
  private readonly string[] ProjectPaths;
  private readonly string? SlnFile;
  private CommandOptions CommandOptions;

  public DotNetSlnAddBuilder(string projectPath, string? slnFile, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    ProjectPaths = [projectPath ?? throw new ArgumentNullException(nameof(projectPath))];
    SlnFile = slnFile;
    CommandOptions = options;
  }

  public DotNetSlnAddBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetSlnAddBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetSlnAddBuilder(string[] projectPaths, string? slnFile, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    ProjectPaths = projectPaths ?? throw new ArgumentNullException(nameof(projectPaths));
    SlnFile = slnFile;
    CommandOptions = options;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "sln" };

    if (!string.IsNullOrWhiteSpace(SlnFile))
    {
      arguments.Add(SlnFile);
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

public class DotNetSlnListBuilder
{
  private readonly string? SlnFile;
  private CommandOptions CommandOptions;

  public DotNetSlnListBuilder(string? slnFile, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    SlnFile = slnFile;
    CommandOptions = options;
  }

  public DotNetSlnListBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetSlnListBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "sln" };

    if (!string.IsNullOrWhiteSpace(SlnFile))
    {
      arguments.Add(SlnFile);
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

public class DotNetSlnRemoveBuilder
{
  private readonly string[] ProjectPaths;
  private readonly string? SlnFile;
  private CommandOptions CommandOptions;

  public DotNetSlnRemoveBuilder(string projectPath, string? slnFile, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    ProjectPaths = [projectPath ?? throw new ArgumentNullException(nameof(projectPath))];
    SlnFile = slnFile;
    CommandOptions = options;
  }

  public DotNetSlnRemoveBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetSlnRemoveBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetSlnRemoveBuilder(string[] projectPaths, string? slnFile, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    ProjectPaths = projectPaths ?? throw new ArgumentNullException(nameof(projectPaths));
    SlnFile = slnFile;
    CommandOptions = options;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "sln" };

    if (!string.IsNullOrWhiteSpace(SlnFile))
    {
      arguments.Add(SlnFile);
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

public class DotNetSlnMigrateBuilder
{
  private readonly string? SlnFile;
  private CommandOptions CommandOptions;

  public DotNetSlnMigrateBuilder(string? slnFile, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    SlnFile = slnFile;
    CommandOptions = options;
  }

  public DotNetSlnMigrateBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetSlnMigrateBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "sln" };

    if (!string.IsNullOrWhiteSpace(SlnFile))
    {
      arguments.Add(SlnFile);
    }

    arguments.Add("migrate");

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
