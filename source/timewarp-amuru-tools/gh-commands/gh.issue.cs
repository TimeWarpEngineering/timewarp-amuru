#region Purpose
// Entry point for `gh issue` builders: list and create. Task 152.
#endregion

#region Design
// - Verb is an instance field because CA1822 flags builder methods that use only constants.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhIssueCommand Issue() => new();
}

public sealed class GhIssueCommand
{
  private readonly string Verb = "issue";

  internal GhIssueCommand()
  {
  }

  public GhIssueListBuilder List() => new($"{Verb} list");

  public GhIssueCreateBuilder Create() => new($"{Verb} create");
}
