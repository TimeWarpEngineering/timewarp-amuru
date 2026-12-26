#region Purpose
// Build gh pr view for the current branch or a supplied selector.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhPrViewBuilder : GhJsonCommandBuilder<GhPrViewBuilder>
{
  private readonly string? Selector;

  internal GhPrViewBuilder(string command, string? selector) : base(command)
  {
    Selector = ValidateSelector(selector);
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    if (Selector is not null)
    {
      arguments.Add(Selector);
    }
  }
}
