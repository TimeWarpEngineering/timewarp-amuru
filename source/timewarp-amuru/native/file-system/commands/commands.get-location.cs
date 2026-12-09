#region Purpose
// Shell-style current-directory query that returns CommandOutput.
#endregion

#region Design
// Delegates to Direct.GetLocation and always reports exit code 0. Pwd is the bash alias.
// This partial does not change the process directory.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Commands
{
  public static CommandOutput GetLocation()
  {
    return new CommandOutput(
      Direct.GetLocation(),
      string.Empty,
      0
    );
  }

  public static CommandOutput Pwd() => GetLocation();
}