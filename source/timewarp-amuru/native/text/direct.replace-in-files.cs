#region Purpose
// Direct API for ReplaceInFiles: one ReplaceResult per file, with atomic writes.
#endregion

#region Design
// A file whose text does not change is not rewritten. DryRun fills Preview and
// skips the temp file. Backup copies to path.bak only after the temp write succeeds
// and before the move, and only when the text changes. A binary file (NUL byte) is
// skipped with zero replacements. A file that is not valid text in its detected
// encoding throws InvalidDataException naming the path and ends the enumeration.
// A symlink is followed and its final target is rewritten.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public static partial class Direct
{
  public static IAsyncEnumerable<ReplaceResult> ReplaceInFiles(
    string pattern,
    string replacement,
    string path,
    [TypeStemIdentifier("Shipped public API name")] ReplaceInFilesOptions? options = null,
    CancellationToken cancellationToken = default)
  {
    ReplaceInFilesOptions resolvedReplaceInFilesOptions = TextPatterns.Replace(options);
    Regex regex = TextPatterns.Compile(pattern, resolvedReplaceInFilesOptions);
    ArgumentNullException.ThrowIfNull(replacement);
    return ReplaceAsync(
      regex,
      replacement,
      TextFiles.EnumerateAsync(path, TextFileQuery.From(resolvedReplaceInFilesOptions), cancellationToken),
      resolvedReplaceInFilesOptions,
      cancellationToken);
  }

  public static IAsyncEnumerable<ReplaceResult> ReplaceInFiles(
    string pattern,
    string replacement,
    IEnumerable<string> paths,
    [TypeStemIdentifier("Shipped public API name")] ReplaceInFilesOptions? options = null,
    CancellationToken cancellationToken = default)
  {
    ReplaceInFilesOptions resolvedReplaceInFilesOptions = TextPatterns.Replace(options);
    Regex regex = TextPatterns.Compile(pattern, resolvedReplaceInFilesOptions);
    ArgumentNullException.ThrowIfNull(replacement);
    ArgumentNullException.ThrowIfNull(paths);
    return ReplaceAsync(
      regex,
      replacement,
      TextFiles.EnumerateAsync(TextFiles.RequirePaths(paths), TextFileQuery.From(resolvedReplaceInFilesOptions), cancellationToken),
      resolvedReplaceInFilesOptions,
      cancellationToken);
  }

  public static IAsyncEnumerable<ReplaceResult> ReplaceInFiles(
    string pattern,
    string replacement,
    string root,
    string globPattern,
    [TypeStemIdentifier("Shipped public API name")] ReplaceInFilesOptions? options = null,
    CancellationToken cancellationToken = default)
  {
    ReplaceInFilesOptions resolvedReplaceInFilesOptions = TextPatterns.Replace(options);
    Regex regex = TextPatterns.Compile(pattern, resolvedReplaceInFilesOptions);
    ArgumentNullException.ThrowIfNull(replacement);
    var textFileQuery = TextFileQuery.FromGlob(globPattern, resolvedReplaceInFilesOptions.Include, resolvedReplaceInFilesOptions.Exclude);
    return ReplaceAsync(
      regex,
      replacement,
      TextFiles.EnumerateGlobAsync(root, textFileQuery, cancellationToken),
      resolvedReplaceInFilesOptions,
      cancellationToken);
  }

  private static async IAsyncEnumerable<ReplaceResult> ReplaceAsync(
    Regex regex,
    string replacement,
    IAsyncEnumerable<string> filesAsyncEnumerable,
    ReplaceInFilesOptions replaceInFilesOptions,
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    await foreach (string file in filesAsyncEnumerable.ConfigureAwait(false))
    {
      cancellationToken.ThrowIfCancellationRequested();
      yield return await TextReplace.ReplaceFileAsync(regex, replacement, file, replaceInFilesOptions, cancellationToken)
        .ConfigureAwait(false);
    }
  }
}
