#region Purpose
// Entry point for `gh pr` builders: view, create, and merge. Task 152.
#endregion

#region Design
// - Verb is an instance field because CA1822 flags builder methods that use only constants.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhPrCommand Pr() => new();
}

public sealed class GhPrCommand
{
  private readonly string Verb = "pr";

  internal GhPrCommand()
  {
  }

  public GhPrViewBuilder View() => new($"{Verb} view", null);

  public GhPrViewBuilder View(int number) => View(number.ToString(System.Globalization.CultureInfo.InvariantCulture));

  public GhPrViewBuilder View(string selector) => new($"{Verb} view", selector);

  public GhPrCreateBuilder Create() => new($"{Verb} create");

  public GhPrMergeBuilder Merge() => new($"{Verb} merge", null);

  public GhPrMergeBuilder Merge(int number) => Merge(number.ToString(System.Globalization.CultureInfo.InvariantCulture));

  public GhPrMergeBuilder Merge(string selector) => new($"{Verb} merge", selector);
}
