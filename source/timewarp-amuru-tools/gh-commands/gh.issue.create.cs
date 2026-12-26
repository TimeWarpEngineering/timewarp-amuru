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
  private string? Title;
  private string? Body;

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

  public GhIssueCreateBuilder WithLabel(string label)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(label);
    Labels.Add(label);
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    AddOption(arguments, "--title", Title);
    AddOption(arguments, "--body", Body);
    AddOptions(arguments, "--label", Labels);
  }
}
