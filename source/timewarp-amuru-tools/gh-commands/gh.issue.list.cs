#region Purpose
// Fluent builder for `gh issue list`. Task 152.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhIssueListBuilder : GhListCommandBuilder<GhIssueListBuilder>
{
  private readonly List<string> Labels = [];
  private string? State;
  private string? Assignee;
  private string? Author;
  private string? Search;

  internal GhIssueListBuilder(string command) : base(command)
  {
  }

  public GhIssueListBuilder WithState(string state)
  {
    State = state;
    return this;
  }

  public GhIssueListBuilder WithLabel(string label)
  {
    Labels.Add(label);
    return this;
  }

  public GhIssueListBuilder WithAssignee(string assignee)
  {
    Assignee = assignee;
    return this;
  }

  public GhIssueListBuilder WithAuthor(string author)
  {
    Author = author;
    return this;
  }

  public GhIssueListBuilder WithSearch(string query)
  {
    Search = query;
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    AddOption(arguments, "--state", State);
    AddOptions(arguments, "--label", Labels);
    AddOption(arguments, "--assignee", Assignee);
    AddOption(arguments, "--author", Author);
    AddOption(arguments, "--search", Search);
  }
}
