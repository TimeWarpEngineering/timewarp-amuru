#region Purpose
// Entry point for `gh release` builders: list and create. Task 152.
#endregion

#region Design
// - Verb is an instance field because CA1822 flags builder methods that use only constants.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhReleaseCommand Release() => new();
}

public sealed class GhReleaseCommand
{
  private readonly string Verb = "release";

  internal GhReleaseCommand()
  {
  }

  public GhReleaseListBuilder List() => new($"{Verb} list");

  public GhReleaseCreateBuilder Create(string tag) => new($"{Verb} create", tag);
}
