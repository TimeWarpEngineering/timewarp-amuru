#region Purpose
// Fluent builders for `dotnet user-secrets list`.
#endregion

#region Design
// The parent builder holds the optional project, the optional secrets id, and CommandOptions.
// The list builder receives those values and emits `--project` or `--id` only when set.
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

  public DotNetUserSecretsListBuilder List()
  {
    return new DotNetUserSecretsListBuilder(Project, Id, CommandOptions);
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
