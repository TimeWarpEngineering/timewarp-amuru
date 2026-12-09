#region Purpose
// Options for SelectString (grep): literal vs regex, invert, context, and file globs.
#endregion

#region Design
// Line numbers are always present on TextMatch, so there is no switch for them.
// MaxMatches counts matching lines per file, matching grep -m. Include and Exclude are name globs
// applied with FindCriteria / GlobMatcher, not a second glob engine.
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

  public string? Include { get; init; }

  public string? Exclude { get; init; }
}
