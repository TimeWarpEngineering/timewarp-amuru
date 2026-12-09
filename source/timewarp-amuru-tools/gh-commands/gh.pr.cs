#region Purpose
// Entry point for `gh pr` builders: view, checks, create, and merge. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhPrCommand Pr() => new("pr");
}

public sealed class GhPrCommand
{
  private readonly string Verb;

  internal GhPrCommand(string verb)
  {
    Verb = verb;
  }

  public GhPrViewBuilder View() => new($"{Verb} view", null);

  public GhPrViewBuilder View(string selector) => new($"{Verb} view", selector);

  public GhPrChecksBuilder Checks() => new($"{Verb} checks", null);

  public GhPrChecksBuilder Checks(string selector) => new($"{Verb} checks", selector);

  public GhPrCreateBuilder Create() => new($"{Verb} create");

  public GhPrMergeBuilder Merge() => new($"{Verb} merge", null);

  public GhPrMergeBuilder Merge(string selector) => new($"{Verb} merge", selector);
}
