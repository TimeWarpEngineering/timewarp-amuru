#region Purpose
// Entry point for `gh auth` builders: token and status. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhAuthCommand Auth() => new("auth");
}

public sealed class GhAuthCommand
{
  private readonly string Verb;

  internal GhAuthCommand(string verb)
  {
    Verb = verb;
  }

  public GhAuthTokenBuilder Token() => new($"{Verb} token");

  public GhAuthStatusBuilder Status() => new($"{Verb} status");
}
