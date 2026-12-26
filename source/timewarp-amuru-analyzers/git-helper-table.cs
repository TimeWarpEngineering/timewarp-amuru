namespace TimeWarp.Amuru.Analyzers;

#region Purpose
// Maps a git command line to the typed Git helper that runs that exact command line.
#endregion

#region Design
// AMURU0003 names a helper, so it must only fire when the helper performs the same operation.
// Each row therefore lists the full argument shapes its helper runs (git.*.cs in
// TimeWarp.Amuru.Tools), and a call matches only when it has exactly that many arguments and each
// one fits its slot. An extra argument, a different flag, another remote, or another ref is a
// different operation and is not reported.
//
// The analyzer only knows the whole argument list when the chain cannot add more later (see
// ShellBuilderAnalyzer). Each argument is a ShellArgument: a constant, or a non-constant whose
// literal start and end are known from an interpolated string or a concatenation.
//
// Slots: Literal(text) needs that constant. Value() takes a constant or non-constant that does not
// start with '-' (a path, branch, URL or remote). Shaped(prefix, suffix) needs the literal start
// and end, for example {branch}..HEAD; an excluded suffix rejects a longer
// end that means something else ({branch}...HEAD is a symmetric range). A plain variable has no
// known start or end, so it never fills a Shaped slot.
//
// Rows left out on purpose (review round 1, M1):
// - `rev-parse --show-toplevel`: Git.FindRoot() walks the file system for .git and runs no git.
// - `remote get-url origin`: Git.GetRepositoryNameAsync() returns a repository name, not the URL.
// GetDefaultBranchAsync has one shape, `symbolic-ref refs/remotes/origin/HEAD --short` (review
// round 2, M2): without --short git prints the full ref, which the helper does not parse.
#endregion

public sealed class ShellArgument
{
  private ShellArgument(string? text, string prefix, string suffix)
  {
    Text = text;
    Prefix = prefix;
    Suffix = suffix;
  }

  public string? Text { get; }

  public string Prefix { get; }

  public string Suffix { get; }

  public static ShellArgument Constant(string text) => new(text, text, text);

  public static ShellArgument Computed(string prefix, string suffix) =>
    new(null, prefix, suffix);
}

public sealed class ArgumentSlot
{
  private readonly string? literal;
  private readonly string? prefix;
  private readonly string? suffix;
  private readonly string? excludedSuffix;

  private ArgumentSlot(string? literal, string? prefix, string? suffix, string? excludedSuffix)
  {
    this.literal = literal;
    this.prefix = prefix;
    this.suffix = suffix;
    this.excludedSuffix = excludedSuffix;
  }

  public static ArgumentSlot Literal(string text) => new(text, null, null, null);

  public static ArgumentSlot Value() => new(null, null, null, null);

  public static ArgumentSlot Shaped(string prefix, string suffix, string? excludedSuffix = null) =>
    new(null, prefix, suffix, excludedSuffix);

  public bool Matches(ShellArgument shellArgument)
  {
    if (shellArgument is null)
    {
      return false;
    }

    if (literal is not null)
    {
      return string.Equals(shellArgument.Text, literal, StringComparison.Ordinal);
    }

    if (shellArgument.Prefix.StartsWith("-", StringComparison.Ordinal))
    {
      return false;
    }

    if (prefix is null || suffix is null)
    {
      return shellArgument.Text is null || shellArgument.Text.Length > 0;
    }

    bool fits = shellArgument.Prefix.StartsWith(prefix, StringComparison.Ordinal) &&
      shellArgument.Suffix.EndsWith(suffix, StringComparison.Ordinal) &&
      (excludedSuffix is null || !shellArgument.Suffix.EndsWith(excludedSuffix, StringComparison.Ordinal));
    return fits && (shellArgument.Text is null || shellArgument.Text.Length > prefix.Length + suffix.Length);
  }
}

public sealed class GitHelperRow
{
  public GitHelperRow(string method, string label, params ArgumentSlot[][] shapes)
  {
    Method = method;
    Label = label;
    Shapes = [.. shapes.Select(shape => shape.ToImmutableArray())];
  }

  public string Method { get; }

  public string Replacement => $"Git.{Method}()";

  public string Label { get; }

  public ImmutableArray<ImmutableArray<ArgumentSlot>> Shapes { get; }

  public bool Matches(IReadOnlyList<ShellArgument> arguments)
  {
    if (arguments is null)
    {
      return false;
    }

    foreach (ImmutableArray<ArgumentSlot> shape in Shapes)
    {
      if (shape.Length != arguments.Count)
      {
        continue;
      }

      bool all = true;
      for (int index = 0; index < shape.Length && all; index++)
      {
        all = shape[index].Matches(arguments[index]);
      }

      if (all)
      {
        return true;
      }
    }

    return false;
  }
}

public static class GitHelperTable
{
  private static readonly ArgumentSlot AnyValueArgumentSlot = ArgumentSlot.Value();

  public static ImmutableArray<GitHelperRow> Rows { get; } =
  [
    new(
      "CloneBareAsync",
      "clone --bare <url> <path>",
      [L("clone"), L("--bare"), AnyValueArgumentSlot, AnyValueArgumentSlot]),
    new(
      "ConfigureFetchRefspecAsync",
      "config remote.origin.fetch +refs/heads/*:refs/remotes/origin/*",
      [L("config"), L("remote.origin.fetch"), L("+refs/heads/*:refs/remotes/origin/*")]),
    new(
      "FetchAsync",
      "fetch <remote>",
      [L("fetch"), AnyValueArgumentSlot]),
    new(
      "SetRemoteHeadAutoAsync",
      "remote set-head origin --auto",
      [L("remote"), L("set-head"), L("origin"), L("--auto")]),
    new(
      "GetCommitsAheadAsync",
      "rev-list --count <branch>..HEAD",
      [L("rev-list"), L("--count"), ArgumentSlot.Shaped(string.Empty, "..HEAD", "...HEAD")]),
    new(
      "GetDefaultBranchAsync",
      "symbolic-ref refs/remotes/origin/HEAD --short",
      [L("symbolic-ref"), L("refs/remotes/origin/HEAD"), L("--short")]),
    new(
      "WorktreeAddAsync",
      "worktree add <path> <branch>",
      [L("worktree"), L("add"), AnyValueArgumentSlot, AnyValueArgumentSlot]),
    new(
      "WorktreeAddNewBranchAsync",
      "worktree add [--no-track] -b <branch> <path> [<start>]",
      [L("worktree"), L("add"), L("-b"), AnyValueArgumentSlot, AnyValueArgumentSlot],
      [L("worktree"), L("add"), L("-b"), AnyValueArgumentSlot, AnyValueArgumentSlot, AnyValueArgumentSlot],
      [L("worktree"), L("add"), L("--no-track"), L("-b"), AnyValueArgumentSlot, AnyValueArgumentSlot],
      [L("worktree"), L("add"), L("--no-track"), L("-b"), AnyValueArgumentSlot, AnyValueArgumentSlot, AnyValueArgumentSlot]),
    new(
      "WorktreeListPorcelainAsync",
      "worktree list --porcelain",
      [L("worktree"), L("list"), L("--porcelain")]),
    new(
      "WorktreeRemoveAsync",
      "worktree remove <path>",
      [L("worktree"), L("remove"), AnyValueArgumentSlot],
      [L("worktree"), L("remove"), L("--force"), AnyValueArgumentSlot]),
  ];

  public static GitHelperRow? Find(IReadOnlyList<ShellArgument> arguments)
  {
    foreach (GitHelperRow gitHelperRow in Rows)
    {
      if (gitHelperRow.Matches(arguments))
      {
        return gitHelperRow;
      }
    }

    return null;
  }

  private static ArgumentSlot L(string text) => ArgumentSlot.Literal(text);
}
