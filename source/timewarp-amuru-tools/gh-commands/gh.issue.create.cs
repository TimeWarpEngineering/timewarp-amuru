#region Purpose
// Fluent builder for `gh issue create`. Task 152.
#endregion

#region Design
// Title and body are passed to gh only; they never reach a span tag.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhIssueCreateBuilder : GhRepoCommandBuilder<GhIssueCreateBuilder>
{
  private readonly List<string> Labels = [];
  private readonly List<string> Assignees = [];
  private string? Title;
  private string? Body;
  private string? BodyFile;
  private string? Milestone;

  internal GhIssueCreateBuilder(string command) : base(command)
  {
  }

  public GhIssueCreateBuilder WithTitle(string title)
  {
    Title = title;
    return this;
  }

  public GhIssueCreateBuilder WithBody(string body)
  {
    Body = body;
    return this;
  }

  public GhIssueCreateBuilder WithBodyFile(string path)
  {
    BodyFile = path;
    return this;
  }

  public GhIssueCreateBuilder WithLabel(string label)
  {
    Labels.Add(label);
    return this;
  }

  public GhIssueCreateBuilder WithAssignee(string assignee)
  {
    Assignees.Add(assignee);
    return this;
  }

  public GhIssueCreateBuilder WithMilestone(string milestone)
  {
    Milestone = milestone;
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    AddOption(arguments, "--title", Title);
    AddOption(arguments, "--body", Body);
    AddOption(arguments, "--body-file", BodyFile);
    AddOptions(arguments, "--label", Labels);
    AddOptions(arguments, "--assignee", Assignees);
    AddOption(arguments, "--milestone", Milestone);
  }
}
