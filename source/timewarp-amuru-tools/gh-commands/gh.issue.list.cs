#region Purpose
// Fluent builder for `gh issue list`. Task 152.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhIssueListBuilder : GhListCommandBuilder<GhIssueListBuilder>
{
  private readonly List<string> Labels = [];

  internal GhIssueListBuilder(string command) : base(command)
  {
  }

  public GhIssueListBuilder WithLabel(string label)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(label);
    Labels.Add(label);
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    AddOptions(arguments, "--label", Labels);
  }
}
