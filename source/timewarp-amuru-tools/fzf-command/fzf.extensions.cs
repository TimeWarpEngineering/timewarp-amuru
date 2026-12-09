#region Purpose
// Pipes an existing command into fzf using the builder's option flags and command options.
#endregion

#region Design
// ExtractFzfArguments reads the builder's argument list. The builder's CommandOptions are
// applied to the fzf stage. Re-parsing a built CommandResult would split CliWrap's escaped
// argument string and drop flags that contain spaces.
// Input methods on the builder are not applied: the upstream command already owns stdin.
// - SelectWithFzf: Option flags and command options (validation, working directory, environment) from
//   configure are passed to the fzf stage. Input methods on the builder are ignored because command
//   supplies stdin.
#endregion

namespace TimeWarp.Amuru;

public static class FzfExtensions
{
  public static CommandResult SelectWithFzf([TypeStemIdentifier("Shipped public API name")] this CommandResult command, Action<FzfBuilder>? configure = null)
  {
    ArgumentNullException.ThrowIfNull(command);
    FzfBuilder fzfBuilder = new();
    configure?.Invoke(fzfBuilder);
    return command.Pipe("fzf", fzfBuilder.StageOptionsCommandOptions, ExtractFzfArguments(fzfBuilder));
  }

  private static string[] ExtractFzfArguments(FzfBuilder fzfBuilder)
  {
    return fzfBuilder.CopyArguments();
  }
}