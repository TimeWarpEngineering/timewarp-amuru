#region Purpose
// Direct API for SelectString: streams TextMatch one line at a time.
#endregion

#region Design
// The regex is compiled before the iterator starts, so a bad pattern throws at the call.
// File bytes are read with StreamReader.ReadLineAsync; only the context window is kept.
// Files whose first 8000 bytes contain NUL (no UTF-16/32 BOM) are binary and yield no matches.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public static partial class Direct
{
  public static IAsyncEnumerable<TextMatch> SelectString(
    string pattern,
    string path,
    [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null,
    CancellationToken cancellationToken = default)
  {
    SelectStringOptions resolvedSelectStringOptions = TextPatterns.Select(options);
    Regex regex = TextPatterns.Compile(pattern, resolvedSelectStringOptions);
    return TextSearch.ReadFileAsync(regex, path, resolvedSelectStringOptions, cancellationToken);
  }
}
