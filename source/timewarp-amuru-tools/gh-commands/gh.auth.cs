#region Purpose
// Entry point for `gh auth` builders: token and status. Task 152.
#endregion

#region Design
// - Verb is an instance field because CA1822 flags builder methods that use only constants.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhAuthCommand Auth() => new();
}

public sealed class GhAuthCommand
{
  private readonly string Verb = "auth";

  internal GhAuthCommand()
  {
  }

  public GhAuthTokenBuilder Token() => new($"{Verb} token");

  public GhAuthStatusBuilder Status() => new($"{Verb} status");
}
