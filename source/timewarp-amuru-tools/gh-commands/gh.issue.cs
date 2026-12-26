#region Purpose
// Entry point for `gh issue` builders: list and create. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhIssueCommand Issue() => GhIssueCommand.SharedGhIssueCommand;
}

public sealed class GhIssueCommand
{
  internal static readonly GhIssueCommand SharedGhIssueCommand = new();

  private readonly string CreateCommand = "issue create";
  private readonly string ListCommand = "issue list";

  private GhIssueCommand()
  {
  }

  public GhIssueListBuilder List() => new(ListCommand);

  public GhIssueCreateBuilder Create() => new(CreateCommand);
}
