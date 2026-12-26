#region Purpose
// Entry point for `gh release` builders: list and create. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhReleaseCommand Release() => GhReleaseCommand.SharedGhReleaseCommand;
}

public sealed class GhReleaseCommand
{
  internal static readonly GhReleaseCommand SharedGhReleaseCommand = new();

  private readonly string CreateCommand = "release create";
  private readonly string ListCommand = "release list";

  private GhReleaseCommand()
  {
  }

  public GhReleaseListBuilder List() => new(ListCommand);

  public GhReleaseCreateBuilder Create(string tag) => new(CreateCommand, tag);
}
