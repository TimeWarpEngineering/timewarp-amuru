#region Purpose
// Build gh auth status so callers can inspect the exit code and output.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhAuthStatusBuilder : GhCommandBuilder<GhAuthStatusBuilder>
{
  internal GhAuthStatusBuilder(string command) : base(command)
  {
  }

  private protected override void AppendArguments(List<string> arguments)
  {
  }
}
