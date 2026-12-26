#region Purpose
// Line-at-a-time matcher that yields TextMatch with bounded before/after context.
#endregion

#region Design
// Scan through the first LF before splitting. Only a file with no LF can use CR
// as its separator. Reopen the decoder after rewinding so it consumes the BOM again.
// Only the context window and in-flight matches are buffered, so a file is never
// loaded as one string. MaxMatches counts matching lines, like grep -m: every hit on a
// counted line is still yielded, and the read stops once the last counted line's
// after-context is filled. Each file gets its own window. A file whose first
// BinarySniffLength bytes contain NUL, without a UTF-16/32 BOM, is binary and is
// skipped with no matches (unlike grep, no "Binary file matches" line is produced).
#endregion

namespace TimeWarp.Amuru.Native.Text;

internal static class TextSearch
{
  private const int BinarySniffLength = 8000;

  public static async IAsyncEnumerable<TextMatch> ReadFileAsync(
    Regex regex,
    string path,
    SelectStringOptions selectStringOptions,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(regex);
    ArgumentNullException.ThrowIfNull(selectStringOptions);
    cancellationToken.ThrowIfCancellationRequested();
    path = TextFiles.RequireExisting(path);
    FileStream fileStream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096,
      FileOptions.SequentialScan | FileOptions.Asynchronous);
    await using (fileStream.ConfigureAwait(false))
    {
      byte[] head = new byte[BinarySniffLength];
      int read = await fileStream.ReadAtLeastAsync(head, BinarySniffLength, throwOnEndOfStream: false, cancellationToken)
        .ConfigureAwait(false);
      if (IsBinary(head.AsSpan(0, read)))
      {
        yield break;
      }

      fileStream.Position = 0;
      char[] buffer = new char[4096];
      char separator = await FindSeparatorAsync(fileStream, buffer, cancellationToken).ConfigureAwait(false);
      fileStream.Position = 0;
      using StreamReader streamReader = new(
        fileStream,
        Encoding.UTF8,
        detectEncodingFromByteOrderMarks: true,
        bufferSize: 1024,
        leaveOpen: true);
      await foreach (TextMatch textMatch in ReadAsync(regex, streamReader, buffer, separator, path, selectStringOptions, cancellationToken)
        .ConfigureAwait(false))
      {
        yield return textMatch;
      }
    }
  }

  private static async Task<char> FindSeparatorAsync(FileStream fileStream, char[] buffer, CancellationToken cancellationToken)
  {
    using StreamReader streamReader = new(fileStream, leaveOpen: true);
    bool hasCarriageReturn = false;
    int read;
    while ((read = await streamReader.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false)) > 0)
    {
      if (buffer.AsSpan(0, read).Contains('\n'))
      {
        return '\n';
      }

      hasCarriageReturn |= buffer.AsSpan(0, read).Contains('\r');
    }

    return hasCarriageReturn ? NewlineStyle.CrNewlineStyle.Sequence[0] : '\n';
  }

  private static async IAsyncEnumerable<string> ReadLinesAsync(
    StreamReader streamReader,
    char[] buffer,
    char separator,
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    StringBuilder lineStringBuilder = new();
    int read;
    while ((read = await streamReader.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false)) > 0)
    {
      int start = 0;
      int end;
      while ((end = Array.IndexOf(buffer, separator, start, read - start)) >= 0)
      {
        lineStringBuilder.Append(buffer, start, end - start);
        if (separator == '\n' && lineStringBuilder.Length > 0 && lineStringBuilder[^1] == '\r')
        {
          lineStringBuilder.Length--;
        }

        yield return lineStringBuilder.ToString();
        lineStringBuilder.Clear();
        start = end + 1;
      }

      lineStringBuilder.Append(buffer, start, read - start);
    }

    if (lineStringBuilder.Length > 0)
    {
      yield return lineStringBuilder.ToString();
    }
  }

  private static async IAsyncEnumerable<TextMatch> ReadAsync(
    Regex regex,
    StreamReader streamReader,
    char[] buffer,
    char separator,
    string path,
    SelectStringOptions selectStringOptions,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(regex);
    ArgumentNullException.ThrowIfNull(streamReader);
    ArgumentNullException.ThrowIfNull(selectStringOptions);
    MatchWindow matchWindow = new(regex, selectStringOptions);
    await foreach (string line in ReadLinesAsync(streamReader, buffer, separator, cancellationToken).ConfigureAwait(false))
    {
      cancellationToken.ThrowIfCancellationRequested();
      foreach (TextMatch textMatch in matchWindow.Push(path, line))
      {
        yield return textMatch;
      }

      if (matchWindow.IsDone)
      {
        yield break;
      }
    }

    foreach (TextMatch textMatch in matchWindow.Finish(path))
    {
      yield return textMatch;
    }
  }

  private static bool IsBinary(ReadOnlySpan<byte> head)
  {
    return TextFileEncoding.Detect(head).IsBinary(head);
  }

  private sealed class MatchWindow
  {
    private readonly Regex PatternRegex;
    private readonly SelectStringOptions SelectStringOptions;
    private readonly Queue<string> Before = new();
    private readonly List<PendingMatch> Pending = [];
    private int LineNumber;
    private int Started;

    public MatchWindow(Regex patternRegex, SelectStringOptions selectStringOptions)
    {
      PatternRegex = patternRegex;
      SelectStringOptions = selectStringOptions;
    }

    public bool IsDone => IsSaturated && Pending.Count == 0;

    public IEnumerable<TextMatch> Push(string path, string line)
    {
      LineNumber++;
      foreach (TextMatch completedTextMatch in CompletePending(path, line))
      {
        yield return completedTextMatch;
      }

      if (!IsSaturated)
      {
        foreach (TextMatch immediateTextMatch in Start(path, line))
        {
          yield return immediateTextMatch;
        }
      }

      Remember(line);
    }

    public IEnumerable<TextMatch> Finish(string path)
    {
      foreach (PendingMatch pendingMatch in Pending)
      {
        yield return pendingMatch.ToTextMatch(path);
      }

      Pending.Clear();
    }

    private bool IsSaturated => SelectStringOptions.MaxMatches is int max && Started >= max;

    private IEnumerable<TextMatch> CompletePending(string path, string line)
    {
      if (SelectStringOptions.ContextAfter <= 0 || Pending.Count == 0)
      {
        yield break;
      }

      List<TextMatch> completed = [];
      for (int index = 0; index < Pending.Count;)
      {
        PendingMatch pendingMatch = Pending[index];
        pendingMatch.ContextAfter.Add(line);
        if (pendingMatch.ContextAfter.Count >= SelectStringOptions.ContextAfter)
        {
          completed.Add(pendingMatch.ToTextMatch(path));
          Pending.RemoveAt(index);
          continue;
        }

        index++;
      }

      foreach (TextMatch textMatch in completed)
      {
        yield return textMatch;
      }
    }

    private IEnumerable<TextMatch> Start(string path, string line)
    {
      if (SelectStringOptions.InvertMatch)
      {
        if (PatternRegex.IsMatch(line))
        {
          yield break;
        }

        Started++;
        foreach (TextMatch textMatch in Add(path, line, PatternRegex.Match(line)))
        {
          yield return textMatch;
        }

        yield break;
      }

      bool counted = false;
      for (Match foundMatch = PatternRegex.Match(line); foundMatch.Success; foundMatch = foundMatch.NextMatch())
      {
        if (!counted)
        {
          Started++;
          counted = true;
        }

        foreach (TextMatch textMatch in Add(path, line, foundMatch))
        {
          yield return textMatch;
        }
      }
    }

    private IEnumerable<TextMatch> Add(string path, string line, Match match)
    {
      string[] contextBefore = SelectStringOptions.ContextBefore <= 0 ? [] : Before.ToArray();
      PendingMatch pendingMatch = new()
      {
        LineNumber = LineNumber,
        Line = line,
        Match = match,
        ContextBefore = contextBefore
      };

      if (SelectStringOptions.ContextAfter <= 0)
      {
        yield return pendingMatch.ToTextMatch(path);
        yield break;
      }

      Pending.Add(pendingMatch);
    }

    private void Remember(string line)
    {
      if (SelectStringOptions.ContextBefore <= 0)
      {
        return;
      }

      Before.Enqueue(line);
      while (Before.Count > SelectStringOptions.ContextBefore)
      {
        Before.Dequeue();
      }
    }
  }

  private sealed class PendingMatch
  {
    public required int LineNumber { get; init; }

    public required string Line { get; init; }

    public required Match Match { get; init; }

    public required string[] ContextBefore { get; init; }

    public List<string> ContextAfter { get; } = [];

    public TextMatch ToTextMatch(string path)
    {
      return new TextMatch
      {
        Path = path,
        LineNumber = LineNumber,
        Line = Line,
        Match = Match,
        ContextBefore = ContextBefore,
        ContextAfter = ContextAfter.ToArray()
      };
    }
  }
}
