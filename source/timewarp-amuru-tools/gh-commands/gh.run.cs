#region Purpose
// Entry point for `gh run` builders: list and download. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhRunCommand Run() => GhRunCommand.SharedGhRunCommand;
}

public sealed class GhRunCommand
{
  internal static readonly GhRunCommand SharedGhRunCommand = new();

  private readonly string DownloadCommand = "run download";
  private readonly string ListCommand = "run list";

  private GhRunCommand()
  {
  }

  public GhRunListBuilder List() => new(ListCommand);

  public GhRunDownloadBuilder Download() => new(DownloadCommand, null);

  public GhRunDownloadBuilder Download(string runId) => new(DownloadCommand, runId);
}
