#region Purpose
// Fluent builder for `gh release list`. Task 152.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhReleaseListBuilder : GhListCommandBuilder<GhReleaseListBuilder>
{
  private bool ExcludeDrafts;
  private bool ExcludePreReleases;

  internal GhReleaseListBuilder(string command) : base(command)
  {
  }

  public GhReleaseListBuilder WithExcludeDrafts()
  {
    ExcludeDrafts = true;
    return this;
  }

  public GhReleaseListBuilder WithExcludePreReleases()
  {
    ExcludePreReleases = true;
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    AddFlag(arguments, "--exclude-drafts", ExcludeDrafts);
    AddFlag(arguments, "--exclude-pre-releases", ExcludePreReleases);
  }
}
