#region Purpose
// Fluent builder for `gh pr merge`. Task 152.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhPrMergeBuilder : GhRepoCommandBuilder<GhPrMergeBuilder>
{
  private readonly string? Selector;
  private bool MergeCommit;
  private string? Body;
  private bool Auto;

  internal GhPrMergeBuilder(string command, string? selector) : base(command)
  {
    Selector = selector;
  }

  public GhPrMergeBuilder WithMergeCommit()
  {
    MergeCommit = true;
    return this;
  }

  public GhPrMergeBuilder WithAuto()
  {
    Auto = true;
    return this;
  }

  public GhPrMergeBuilder WithBody(string body)
  {
    Body = body;
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    if (!string.IsNullOrWhiteSpace(Selector))
    {
      arguments.Add(Selector);
    }

    AddFlag(arguments, "--merge", MergeCommit);
    AddFlag(arguments, "--auto", Auto);
    AddOption(arguments, "--body", Body);
  }
}
