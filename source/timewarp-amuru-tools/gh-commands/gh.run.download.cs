#region Purpose
// Fluent builder for `gh run download`. Task 152.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhRunDownloadBuilder : GhRepoCommandBuilder<GhRunDownloadBuilder>
{
  private readonly string? RunId;
  private readonly List<string> Names = [];
  private string? Directory;

  internal GhRunDownloadBuilder(string command, string? runId) : base(command)
  {
    RunId = runId;
  }

  public GhRunDownloadBuilder WithName(string name)
  {
    Names.Add(name);
    return this;
  }

  public GhRunDownloadBuilder WithDirectory(string directory)
  {
    Directory = directory;
    return this;
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    if (!string.IsNullOrWhiteSpace(RunId))
    {
      arguments.Add(RunId);
    }

    AddOptions(arguments, "--name", Names);
    AddOption(arguments, "--dir", Directory);
  }
}
