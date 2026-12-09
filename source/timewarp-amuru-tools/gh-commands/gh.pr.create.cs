#region Purpose
// Fluent builder for `gh pr create`. Task 152.
#endregion

#region Design
// Title and body are passed to gh only; they never reach a span tag.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhPrCreateBuilder : GhRepoCommandBuilder<GhPrCreateBuilder>
{
  private readonly List<string> Labels = [];
  private readonly List<string> Reviewers = [];
  private readonly List<string> Assignees = [];
  private string? Title;
  private string? Body;
  private string? BodyFile;
  private string? Base;
  private string? Head;
  private bool Draft;
  private bool Fill;

  internal GhPrCreateBuilder(string command) : base(command)
  {
  }

  public GhPrCreateBuilder WithTitle(string title)
  {
    Title = title;
    return this;
  }

  public GhPrCreateBuilder WithBody(string body)
  {
    Body = body;
    return this;
  }

  public GhPrCreateBuilder WithBodyFile(string path)
  {
    BodyFile = path;
    return this;
  }

  public GhPrCreateBuilder WithBase(string branch)
  {
    Base = branch;
    return this;
  }

  public GhPrCreateBuilder WithHead(string branch)
  {
    Head = branch;
    return this;
  }

  public GhPrCreateBuilder WithDraft()
  {
    Draft = true;
    return this;
  }

  public GhPrCreateBuilder WithFill()
  {
    Fill = true;
    return this;
  }

  public GhPrCreateBuilder WithLabel(string label)
  {
    Labels.Add(label);
    return this;
  }

  public GhPrCreateBuilder WithReviewer(string reviewer)
  {
    Reviewers.Add(reviewer);
    return this;
  }

  public GhPrCreateBuilder WithAssignee(string assignee)
  {
    Assignees.Add(assignee);
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    AddOption(arguments, "--title", Title);
    AddOption(arguments, "--body", Body);
    AddOption(arguments, "--body-file", BodyFile);
    AddOption(arguments, "--base", Base);
    AddOption(arguments, "--head", Head);
    AddFlag(arguments, "--draft", Draft);
    AddFlag(arguments, "--fill", Fill);
    AddOptions(arguments, "--label", Labels);
    AddOptions(arguments, "--reviewer", Reviewers);
    AddOptions(arguments, "--assignee", Assignees);
  }
}
