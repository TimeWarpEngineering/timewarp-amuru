#region Purpose
// Entry point for the fluent shell command execution API
// Provides static methods to create command builders for generic command execution
#endregion

#region Design
// - Static class serving as the primary API entry point
// - Builder() method creates a ShellBuilder for configuring command execution
// - Used for executing arbitrary executables (not just fzf)
// - Mirrors Fzf.Builder() for consistent API design across the library
// - Returns ShellBuilder which supports RunAsync, CaptureAsync, Pipe, etc.
#endregion

namespace TimeWarp.Amuru;

public static class Shell
{
  public static ShellBuilder Builder(string executable)
  {
    return new ShellBuilder(executable);
  }

  public static CommandResult Run(string executable, string[]? arguments, [TypeStemIdentifier("Shipped public API name")] CommandOptions options, string? standardInput = null)
  {
    return CommandExtensions.Run(executable, arguments, options, standardInput);
  }
}