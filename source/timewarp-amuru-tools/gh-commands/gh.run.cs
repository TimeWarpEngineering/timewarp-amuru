#region Purpose
// Entry point for `gh run` builders: list and download. Task 152.
#endregion

#region Design
// - Verb is an instance field because CA1822 flags builder methods that use only constants.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhRunCommand Run() => new();
}

public sealed class GhRunCommand
{
  private readonly string Verb = "run";

  internal GhRunCommand()
  {
  }

  public GhRunListBuilder List() => new($"{Verb} list");

  public GhRunDownloadBuilder Download() => new($"{Verb} download", null);

  public GhRunDownloadBuilder Download(long runId) => new($"{Verb} download", runId.ToString(System.Globalization.CultureInfo.InvariantCulture));
}
