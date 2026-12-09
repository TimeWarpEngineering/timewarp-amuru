#region Purpose
// Fluent builder for `gh pr merge`. Task 152.
#endregion

#region Design
// The merge strategy is one of --merge, --squash, --rebase. The last strategy method called wins,
// so the builder never passes two.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhPrMergeBuilder : GhRepoCommandBuilder<GhPrMergeBuilder>
{
  private readonly string? Selector;
  private string? Strategy;
  private string? Subject;
  private string? Body;
  private string? MatchHeadCommit;
  private bool Auto;
  private bool DeleteBranch;
  private bool Admin;

  internal GhPrMergeBuilder(string command, string? selector) : base(command)
  {
    Selector = selector;
  }

  public GhPrMergeBuilder WithMergeCommit()
  {
    Strategy = "--merge";
    return this;
  }

  public GhPrMergeBuilder WithSquash()
  {
    Strategy = "--squash";
    return this;
  }

  public GhPrMergeBuilder WithRebase()
  {
    Strategy = "--rebase";
    return this;
  }

  public GhPrMergeBuilder WithAuto()
  {
    Auto = true;
    return this;
  }

  public GhPrMergeBuilder WithDeleteBranch()
  {
    DeleteBranch = true;
    return this;
  }

  public GhPrMergeBuilder WithAdmin()
  {
    Admin = true;
    return this;
  }

  public GhPrMergeBuilder WithSubject(string subject)
  {
    Subject = subject;
    return this;
  }

  public GhPrMergeBuilder WithBody(string body)
  {
    Body = body;
    return this;
  }

  public GhPrMergeBuilder WithMatchHeadCommit(string sha)
  {
    MatchHeadCommit = sha;
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    if (!string.IsNullOrWhiteSpace(Selector))
    {
      arguments.Add(Selector);
    }

    if (Strategy is not null)
    {
      arguments.Add(Strategy);
    }

    AddFlag(arguments, "--auto", Auto);
    AddFlag(arguments, "--delete-branch", DeleteBranch);
    AddFlag(arguments, "--admin", Admin);
    AddOption(arguments, "--subject", Subject);
    AddOption(arguments, "--body", Body);
    AddOption(arguments, "--match-head-commit", MatchHeadCommit);
  }
}
