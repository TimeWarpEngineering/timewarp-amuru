#region Purpose
// Fluent builder for `gh pr merge`. Task 152.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhPrMergeBuilder : GhRepoCommandBuilder<GhPrMergeBuilder>
{
  private readonly string? Selector;
  private bool MergeCommit;
  private bool Auto;

  internal GhPrMergeBuilder(string command, string? selector) : base(command)
  {
    Selector = ValidateSelector(selector);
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

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    if (Selector is not null)
    {
      arguments.Add(Selector);
    }

    AddFlag(arguments, "--merge", MergeCommit);
    AddFlag(arguments, "--auto", Auto);
  }
}
