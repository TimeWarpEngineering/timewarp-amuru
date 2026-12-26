#region Purpose
// Options for SelectString (grep): literal vs regex, invert, and context.
#endregion

#region Design
// Line numbers are always present on TextMatch, so there is no switch for them.
// MaxMatches counts matching lines per file, matching grep -m.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public sealed class SelectStringOptions
{
  public bool SimpleMatch { get; init; }

  public bool CaseInsensitive { get; init; }

  public bool InvertMatch { get; init; }

  public int ContextBefore { get; init; }

  public int ContextAfter { get; init; }

  public int? MaxMatches { get; init; }
}
