#region Purpose
// Entry point for `gh issue` builders: list and create. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhIssueCommand Issue() => new("issue");
}

public sealed class GhIssueCommand
{
  private readonly string Verb;

  internal GhIssueCommand(string verb)
  {
    Verb = verb;
  }

  public GhIssueListBuilder List() => new($"{Verb} list");

  public GhIssueCreateBuilder Create() => new($"{Verb} create");
}
