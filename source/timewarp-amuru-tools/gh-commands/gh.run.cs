#region Purpose
// Entry point for `gh run` builders: list and download. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhRunCommand Run() => new("run");
}

public sealed class GhRunCommand
{
  private readonly string Verb;

  internal GhRunCommand(string verb)
  {
    Verb = verb;
  }

  public GhRunListBuilder List() => new($"{Verb} list");

  public GhRunDownloadBuilder Download() => new($"{Verb} download", null);

  public GhRunDownloadBuilder Download(string runId) => new($"{Verb} download", runId);
}
