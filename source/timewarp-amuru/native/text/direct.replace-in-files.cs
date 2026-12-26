#region Purpose
// Direct API for ReplaceInFiles: one ReplaceResult per file, with atomic writes.
#endregion

#region Design
// A file whose text does not change is not rewritten. Backup copies to path.bak only after the temp write succeeds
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
    return ReplaceAsync(regex, replacement, path, resolvedReplaceInFilesOptions, cancellationToken);
  }

  private static async IAsyncEnumerable<ReplaceResult> ReplaceAsync(
    Regex regex,
    string replacement,
    string path,
    ReplaceInFilesOptions replaceInFilesOptions,
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    cancellationToken.ThrowIfCancellationRequested();
    string file = TextFiles.RequireExisting(path);
    yield return await TextReplace.ReplaceFileAsync(regex, replacement, file, replaceInFilesOptions, cancellationToken)
      .ConfigureAwait(false);
  }
}
