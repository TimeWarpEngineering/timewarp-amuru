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
  private string? Title;
  private string? Body;
  private string? Base;
  private string? Head;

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

  public GhPrCreateBuilder WithLabel(string label)
  {
    Labels.Add(label);
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    AddOption(arguments, "--title", Title);
    AddOption(arguments, "--body", Body);
    AddOption(arguments, "--base", Base);
    AddOption(arguments, "--head", Head);
    AddOptions(arguments, "--label", Labels);
  }
}
