#region Purpose
// Entry point for `gh release` builders: list and create. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhReleaseCommand Release() => new("release");
}

public sealed class GhReleaseCommand
{
  private readonly string Verb;

  internal GhReleaseCommand(string verb)
  {
    Verb = verb;
  }

  public GhReleaseListBuilder List() => new($"{Verb} list");

  public GhReleaseCreateBuilder Create(string tag) => new($"{Verb} create", tag);
}
