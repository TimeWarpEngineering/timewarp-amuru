#region Purpose
// Direct API for streaming file content line-by-line as an async enumerable.
#endregion

#region Design
// Streams via StreamReader so large files do not require a full in-memory buffer.
// [EnumeratorCancellation] forwards WithCancellation tokens into ReadLineAsync.
// Async method suffix is deferred: the public name shipped in 1.0.0 stays GetContent.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Direct
{
  public static async IAsyncEnumerable<string> GetContent(
    string path,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();
    using StreamReader streamReader = File.OpenText(path);
    while (true)
    {
      cancellationToken.ThrowIfCancellationRequested();
      string? line = await streamReader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
      if (line is null)
      {
        yield break;
      }

      yield return line;
    }
  }

  public static IAsyncEnumerable<string> Cat(string path) => GetContent(path);
}
