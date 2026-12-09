#region Purpose
// Fluent builders for `dotnet user-secrets` init, set, remove, list, and clear.
#endregion

#region Design
// The parent builder holds the optional project, the optional secrets id, and CommandOptions.
// Each subcommand builder receives those values and emits `--project` or `--id` only when set.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetUserSecretsBuilder UserSecrets()
  {
    return new DotNetUserSecretsBuilder();
  }
}

public class DotNetUserSecretsBuilder
{
  private CommandOptions CommandOptions = new();
  private string? Project;
  private string? Id;

  public DotNetUserSecretsBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetUserSecretsBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetUserSecretsBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetUserSecretsBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetUserSecretsBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetUserSecretsBuilder WithId(string id)
  {
    Id = id;
    return this;
  }

  public DotNetUserSecretsInitBuilder Init()
  {
    return new DotNetUserSecretsInitBuilder(Project, Id, CommandOptions);
  }

  public DotNetUserSecretsSetBuilder Set(string key, string value)
  {
    return new DotNetUserSecretsSetBuilder(key, value, Project, Id, CommandOptions);
  }

  public DotNetUserSecretsRemoveBuilder Remove(string key)
  {
    return new DotNetUserSecretsRemoveBuilder(key, Project, Id, CommandOptions);
  }

  public DotNetUserSecretsListBuilder List()
  {
    return new DotNetUserSecretsListBuilder(Project, Id, CommandOptions);
  }

  public DotNetUserSecretsClearBuilder Clear()
  {
    return new DotNetUserSecretsClearBuilder(Project, Id, CommandOptions);
  }
}

public class DotNetUserSecretsInitBuilder
{
  private readonly string? Project;
  private readonly string? Id;
  private CommandOptions CommandOptions;

  public DotNetUserSecretsInitBuilder(string? project, string? id, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Project = project;
    Id = id;
    CommandOptions = options;
  }

  public DotNetUserSecretsInitBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetUserSecretsInitBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "user-secrets", "init" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Id))
    {
      arguments.Add("--id");
      arguments.Add(Id);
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

public class DotNetUserSecretsSetBuilder
{
  private readonly string Key;
  private readonly string Value;
  private readonly string? Project;
  private readonly string? Id;
  private CommandOptions CommandOptions;

  public DotNetUserSecretsSetBuilder(string key, string value, string? project, string? id, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Key = key ?? throw new ArgumentNullException(nameof(key));
    Value = value ?? throw new ArgumentNullException(nameof(value));
    Project = project;
    Id = id;
    CommandOptions = options;
  }

  public DotNetUserSecretsSetBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetUserSecretsSetBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "user-secrets", "set", Key, Value };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Id))
    {
      arguments.Add("--id");
      arguments.Add(Id);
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

public class DotNetUserSecretsRemoveBuilder
{
  private readonly string Key;
  private readonly string? Project;
  private readonly string? Id;
  private CommandOptions CommandOptions;

  public DotNetUserSecretsRemoveBuilder(string key, string? project, string? id, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Key = key ?? throw new ArgumentNullException(nameof(key));
    Project = project;
    Id = id;
    CommandOptions = options;
  }

  public DotNetUserSecretsRemoveBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetUserSecretsRemoveBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "user-secrets", "remove", Key };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Id))
    {
      arguments.Add("--id");
      arguments.Add(Id);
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

public class DotNetUserSecretsListBuilder
{
  private readonly string? Project;
  private readonly string? Id;
  private CommandOptions CommandOptions;

  public DotNetUserSecretsListBuilder(string? project, string? id, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Project = project;
    Id = id;
    CommandOptions = options;
  }

  public DotNetUserSecretsListBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetUserSecretsListBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "user-secrets", "list" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Id))
    {
      arguments.Add("--id");
      arguments.Add(Id);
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

public class DotNetUserSecretsClearBuilder
{
  private readonly string? Project;
  private readonly string? Id;
  private CommandOptions CommandOptions;

  public DotNetUserSecretsClearBuilder(string? project, string? id, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Project = project;
    Id = id;
    CommandOptions = options;
  }

  public DotNetUserSecretsClearBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetUserSecretsClearBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "user-secrets", "clear" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Id))
    {
      arguments.Add("--id");
      arguments.Add(Id);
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
