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

public class DotNetUserSecretsBuilder : CommandBuilderOptions<DotNetUserSecretsBuilder>
{
  private string? Project;
  private string? Id;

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
    return CopyStandardInput(new DotNetUserSecretsListBuilder(Project, Id, CommandOptions));
  }
}

public class DotNetUserSecretsListBuilder : CommandBuilder<DotNetUserSecretsListBuilder>
{
  private readonly string? Project;
  private readonly string? Id;

  public DotNetUserSecretsListBuilder(string? project, string? id, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Project = project;
    Id = id;
    CommandOptions = options;
  }

  public override CommandResult Build()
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

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}
