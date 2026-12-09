#region Purpose
// Compiles SelectString and ReplaceInFiles patterns and checks option bounds.
#endregion

#region Design
// RegexOptions.Compiled is intentional; native AOT ignores it and runs the interpreter.
// CultureInvariant keeps case folding stable across machines. Literal patterns are
// Regex.Escape'd so SimpleMatch cannot inject regex syntax.
#endregion

namespace TimeWarp.Amuru.Native.Text;

internal static class TextPatterns
{
  public static SelectStringOptions Select(SelectStringOptions? selectStringOptions)
  {
    SelectStringOptions resolvedSelectStringOptions = selectStringOptions ?? new SelectStringOptions();
    if (resolvedSelectStringOptions.ContextBefore < 0)
    {
      throw new ArgumentOutOfRangeException(
        nameof(selectStringOptions),
        resolvedSelectStringOptions.ContextBefore,
        "ContextBefore must be greater than or equal to zero.");
    }

    if (resolvedSelectStringOptions.ContextAfter < 0)
    {
      throw new ArgumentOutOfRangeException(
        nameof(selectStringOptions),
        resolvedSelectStringOptions.ContextAfter,
        "ContextAfter must be greater than or equal to zero.");
    }

    if (resolvedSelectStringOptions.MaxMatches is < 0)
    {
      throw new ArgumentOutOfRangeException(
        nameof(selectStringOptions),
        resolvedSelectStringOptions.MaxMatches,
        "MaxMatches must be greater than or equal to zero.");
    }

    return resolvedSelectStringOptions;
  }

  public static ReplaceInFilesOptions Replace(ReplaceInFilesOptions? replaceInFilesOptions)
  {
    ReplaceInFilesOptions resolvedReplaceInFilesOptions = replaceInFilesOptions ?? new ReplaceInFilesOptions();
    if (resolvedReplaceInFilesOptions.MaxReplacements is < 0)
    {
      throw new ArgumentOutOfRangeException(
        nameof(replaceInFilesOptions),
        resolvedReplaceInFilesOptions.MaxReplacements,
        "MaxReplacements must be greater than or equal to zero.");
    }

    return resolvedReplaceInFilesOptions;
  }

  public static Regex Compile(string pattern, SelectStringOptions selectStringOptions)
  {
    ArgumentNullException.ThrowIfNull(pattern);
    ArgumentNullException.ThrowIfNull(selectStringOptions);
    return CompileCore(
      pattern,
      selectStringOptions.SimpleMatch,
      selectStringOptions.CaseInsensitive,
      multiline: false,
      singleline: false);
  }

  public static Regex Compile(string pattern, ReplaceInFilesOptions replaceInFilesOptions)
  {
    ArgumentNullException.ThrowIfNull(pattern);
    ArgumentNullException.ThrowIfNull(replaceInFilesOptions);
    return CompileCore(
      pattern,
      replaceInFilesOptions.SimpleMatch,
      replaceInFilesOptions.CaseInsensitive,
      replaceInFilesOptions.Multiline,
      replaceInFilesOptions.Singleline);
  }

  private static Regex CompileCore(
    string pattern,
    bool simpleMatch,
    bool caseInsensitive,
    bool multiline,
    bool singleline)
  {
    RegexOptions flagsRegexOptions = RegexOptions.Compiled | RegexOptions.CultureInvariant;
    if (caseInsensitive)
    {
      flagsRegexOptions |= RegexOptions.IgnoreCase;
    }

    if (multiline)
    {
      flagsRegexOptions |= RegexOptions.Multiline;
    }

    if (singleline)
    {
      flagsRegexOptions |= RegexOptions.Singleline;
    }

    string body = simpleMatch ? Regex.Escape(pattern) : pattern;
    return new Regex(body, flagsRegexOptions);
  }
}
