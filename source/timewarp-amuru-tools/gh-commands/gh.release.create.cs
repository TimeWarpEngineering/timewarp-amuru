#region Purpose
// Fluent builder for `gh release create`. Task 152.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhReleaseCreateBuilder : GhRepoCommandBuilder<GhReleaseCreateBuilder>
{
  private readonly string Tag;
  private string? Title;
  private bool GenerateNotes;
  private bool Prerelease;
  private bool VerifyTag;

  internal GhReleaseCreateBuilder(string command, string tag) : base(command)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(tag);
    Tag = tag;
  }

  public GhReleaseCreateBuilder WithTitle(string title)
  {
    Title = title;
    return this;
  }

  public GhReleaseCreateBuilder WithGenerateNotes()
  {
    GenerateNotes = true;
    return this;
  }

  public GhReleaseCreateBuilder WithPrerelease()
  {
    Prerelease = true;
    return this;
  }

  public GhReleaseCreateBuilder WithVerifyTag()
  {
    VerifyTag = true;
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    arguments.Add(Tag);
    AddOption(arguments, "--title", Title);
    AddFlag(arguments, "--generate-notes", GenerateNotes);
    AddFlag(arguments, "--prerelease", Prerelease);
    AddFlag(arguments, "--verify-tag", VerifyTag);
  }
}
