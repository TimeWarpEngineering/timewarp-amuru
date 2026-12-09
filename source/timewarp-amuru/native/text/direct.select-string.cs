#region Purpose
// Direct API for SelectString: streams TextMatch one line at a time.
#endregion

#region Design
// The regex is compiled before the iterator starts, so a bad pattern throws at the call.
// File bytes are read with StreamReader.ReadLineAsync; only the context window is kept.
// Multi-file input goes through Direct.FindItem and FindCriteria. Files whose first
// 8000 bytes contain NUL (no UTF-16/32 BOM) are binary and yield no matches.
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
    return SearchAsync(regex, TextFiles.EnumerateAsync(path, TextFileQuery.From(resolvedSelectStringOptions), cancellationToken), resolvedSelectStringOptions, cancellationToken);
  }

  public static IAsyncEnumerable<TextMatch> SelectString(
    string pattern,
    IEnumerable<string> paths,
    [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null,
    CancellationToken cancellationToken = default)
  {
    SelectStringOptions resolvedSelectStringOptions = TextPatterns.Select(options);
    Regex regex = TextPatterns.Compile(pattern, resolvedSelectStringOptions);
    ArgumentNullException.ThrowIfNull(paths);
    return SearchAsync(regex, TextFiles.EnumerateAsync(TextFiles.RequirePaths(paths), TextFileQuery.From(resolvedSelectStringOptions), cancellationToken), resolvedSelectStringOptions, cancellationToken);
  }

  public static IAsyncEnumerable<TextMatch> SelectString(
    string pattern,
    string root,
    string globPattern,
    [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null,
    CancellationToken cancellationToken = default)
  {
    SelectStringOptions resolvedSelectStringOptions = TextPatterns.Select(options);
    Regex regex = TextPatterns.Compile(pattern, resolvedSelectStringOptions);
    var textFileQuery = TextFileQuery.FromGlob(globPattern, resolvedSelectStringOptions.Include, resolvedSelectStringOptions.Exclude);
    return SearchAsync(regex, TextFiles.EnumerateGlobAsync(root, textFileQuery, cancellationToken), resolvedSelectStringOptions, cancellationToken);
  }

  public static IAsyncEnumerable<TextMatch> SelectString(
    string pattern,
    [TypeStemIdentifier("Shipped public API name")] TextReader reader,
    string? path = null,
    [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null,
    CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(reader);
    SelectStringOptions resolvedSelectStringOptions = TextPatterns.Select(options);
    Regex regex = TextPatterns.Compile(pattern, resolvedSelectStringOptions);
    string label = path ?? TextFiles.StandardInputPath;
    return TextSearch.ReadAsync(regex, reader, label, resolvedSelectStringOptions, cancellationToken);
  }

  public static IAsyncEnumerable<TextMatch> SelectString(
    string pattern,
    Stream stream,
    string? path = null,
    [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null,
    CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(stream);
    SelectStringOptions resolvedSelectStringOptions = TextPatterns.Select(options);
    Regex regex = TextPatterns.Compile(pattern, resolvedSelectStringOptions);
    return ReadStreamAsync(regex, stream, path ?? TextFiles.StandardInputPath, resolvedSelectStringOptions, cancellationToken);
  }

  private static async IAsyncEnumerable<TextMatch> SearchAsync(
    Regex regex,
    IAsyncEnumerable<string> filesAsyncEnumerable,
    SelectStringOptions selectStringOptions,
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    await foreach (string file in filesAsyncEnumerable.ConfigureAwait(false))
    {
      cancellationToken.ThrowIfCancellationRequested();
      await foreach (TextMatch textMatch in TextSearch.ReadFileAsync(regex, file, selectStringOptions, cancellationToken)
        .ConfigureAwait(false))
      {
        yield return textMatch;
      }
    }
  }

  private static async IAsyncEnumerable<TextMatch> ReadStreamAsync(
    Regex regex,
    Stream stream,
    string path,
    SelectStringOptions selectStringOptions,
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    using StreamReader streamReader = new(
      stream,
      Encoding.UTF8,
      detectEncodingFromByteOrderMarks: true,
      bufferSize: 1024,
      leaveOpen: true);
    await foreach (TextMatch textMatch in TextSearch.ReadAsync(regex, streamReader, path, selectStringOptions, cancellationToken)
      .ConfigureAwait(false))
    {
      yield return textMatch;
    }
  }
}
