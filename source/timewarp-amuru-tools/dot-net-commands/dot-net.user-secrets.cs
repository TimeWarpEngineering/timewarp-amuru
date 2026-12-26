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
  private readonly DotNetArguments DotNetArguments = new();

  public DotNetUserSecretsBuilder WithProject(string project) => DotNetArguments.Set(this, "--project", project);

  public DotNetUserSecretsBuilder WithId(string id) => DotNetArguments.Set(this, "--id", id);

  public DotNetUserSecretsListBuilder List()
  {
    return CopyStandardInput(new DotNetUserSecretsListBuilder(DotNetArguments, CommandOptions));
  }
}

public class DotNetUserSecretsListBuilder : CommandBuilder<DotNetUserSecretsListBuilder>
{
  private readonly string[] Arguments;

  internal DotNetUserSecretsListBuilder(DotNetArguments dotNetArguments, CommandOptions commandOptions)
  {
    Arguments = dotNetArguments.Build(["user-secrets", "list"]);
    CommandOptions = commandOptions;
  }

  public DotNetUserSecretsListBuilder(string? project, string? id, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    DotNetArguments dotNetArguments = new();
    dotNetArguments.Set(this, "--project", project);
    dotNetArguments.Set(this, "--id", id);
    Arguments = dotNetArguments.Build(["user-secrets", "list"]);
    CommandOptions = options;
  }

  public override CommandResult Build()
  {
    return Shell.Run("dotnet", Arguments, CommandOptions, StandardInput);
  }
}
