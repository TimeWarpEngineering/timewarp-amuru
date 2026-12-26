#region Purpose
// Entry point for `gh auth` builders: token and status. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhAuthCommand Auth() => GhAuthCommand.SharedGhAuthCommand;
}

public sealed class GhAuthCommand
{
  internal static readonly GhAuthCommand SharedGhAuthCommand = new();

  private readonly string StatusCommand = "auth status";
  private readonly string TokenCommand = "auth token";

  private GhAuthCommand()
  {
  }

  public GhAuthTokenBuilder Token() => new(TokenCommand);

  public GhAuthStatusBuilder Status() => new(StatusCommand);
}
