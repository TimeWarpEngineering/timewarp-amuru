#region Purpose
// Entry point for `gh pr` builders: view, checks, create, and merge. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhPrCommand Pr() => GhPrCommand.SharedGhPrCommand;
}

public sealed class GhPrCommand
{
  internal static readonly GhPrCommand SharedGhPrCommand = new();

  private readonly string ChecksCommand = "pr checks";
  private readonly string CreateCommand = "pr create";
  private readonly string MergeCommand = "pr merge";
  private readonly string ViewCommand = "pr view";

  private GhPrCommand()
  {
  }

  public GhPrViewBuilder View() => new(ViewCommand, null);

  public GhPrViewBuilder View(string selector) => new(ViewCommand, selector);

  public GhPrChecksBuilder Checks() => new(ChecksCommand, null);

  public GhPrChecksBuilder Checks(string selector) => new(ChecksCommand, selector);

  public GhPrCreateBuilder Create() => new(CreateCommand);

  public GhPrMergeBuilder Merge() => new(MergeCommand, null);

  public GhPrMergeBuilder Merge(string selector) => new(MergeCommand, selector);
}
