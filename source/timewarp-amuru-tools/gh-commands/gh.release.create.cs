#region Purpose
// Fluent builder for `gh release create`. Task 152.
#endregion

#region Design
// Asset files are positional arguments after the tag. Notes are passed to gh only; they never
// reach a span tag.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhReleaseCreateBuilder : GhRepoCommandBuilder<GhReleaseCreateBuilder>
{
  private readonly string Tag;
  private readonly List<string> Assets = [];
  private string? Title;
  private string? Notes;
  private string? NotesFile;
  private string? Target;
  private bool GenerateNotes;
  private bool Draft;
  private bool Prerelease;
  private bool VerifyTag;
  private bool? Latest;

  internal GhReleaseCreateBuilder(string command, string tag) : base(command)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(tag);
    Tag = tag;
  }

  public GhReleaseCreateBuilder WithAsset(string path)
  {
    Assets.Add(path);
    return this;
  }

  public GhReleaseCreateBuilder WithTitle(string title)
  {
    Title = title;
    return this;
  }

  public GhReleaseCreateBuilder WithNotes(string notes)
  {
    Notes = notes;
    return this;
  }

  public GhReleaseCreateBuilder WithNotesFile(string path)
  {
    NotesFile = path;
    return this;
  }

  public GhReleaseCreateBuilder WithGenerateNotes()
  {
    GenerateNotes = true;
    return this;
  }

  public GhReleaseCreateBuilder WithTarget(string target)
  {
    Target = target;
    return this;
  }

  public GhReleaseCreateBuilder WithDraft()
  {
    Draft = true;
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

  public GhReleaseCreateBuilder WithLatest(bool latest)
  {
    Latest = latest;
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    arguments.Add(Tag);
    arguments.AddRange(Assets);
    AddOption(arguments, "--title", Title);
    AddOption(arguments, "--notes", Notes);
    AddOption(arguments, "--notes-file", NotesFile);
    AddFlag(arguments, "--generate-notes", GenerateNotes);
    AddOption(arguments, "--target", Target);
    AddFlag(arguments, "--draft", Draft);
    AddFlag(arguments, "--prerelease", Prerelease);
    AddFlag(arguments, "--verify-tag", VerifyTag);
    if (Latest is bool latest)
    {
      arguments.Add(latest ? "--latest" : "--latest=false");
    }
  }
}
