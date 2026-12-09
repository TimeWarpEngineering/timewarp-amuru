#region Purpose
// One SelectString hit: path, line, the regular-expression match, and context lines.
#endregion

#region Design
// Match is the framework Match so callers read captures without a second type.
// An inverted hit still carries a Match; its Success flag is false.
// Context lists are snapshots, so later lines do not change an earlier result.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public sealed class TextMatch
{
  public required string Path { get; init; }

  public required int LineNumber { get; init; }

  public required string Line { get; init; }

  public required Match Match { get; init; }

  public required IReadOnlyList<string> ContextBefore { get; init; }

  public required IReadOnlyList<string> ContextAfter { get; init; }
}
