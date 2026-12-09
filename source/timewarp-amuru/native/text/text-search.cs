#region Purpose
// Line-at-a-time matcher that yields TextMatch with bounded before/after context.
#endregion

#region Design
// Only the context window and in-flight matches are buffered, so a file is never
// loaded as one string. MaxMatches counts matching lines, like grep -m: every hit on a
// counted line is still yielded, and the read stops once the last counted line's
// after-context is filled. Each file gets its own window. A file whose first
// BinarySniffLength bytes contain NUL, without a UTF-16/32 BOM, is binary and is
// skipped with no matches (unlike grep, no "Binary file matches" line is produced).
// Reader and stream inputs are never sniffed.
#endregion

namespace TimeWarp.Amuru.Native.Text;

internal static class TextSearch
{
  private const int BinarySniffLength = 8000;

  public static IEnumerable<TextMatch> ReadFile(Regex regex, string path, SelectStringOptions selectStringOptions)
  {
    ArgumentNullException.ThrowIfNull(regex);
    ArgumentNullException.ThrowIfNull(selectStringOptions);
    using FileStream fileStream = Open(path, asynchronous: false);
    byte[] head = new byte[BinarySniffLength];
    int read = fileStream.ReadAtLeast(head, BinarySniffLength, throwOnEndOfStream: false);
    if (IsBinary(head.AsSpan(0, read)))
    {
      yield break;
    }

    fileStream.Position = 0;
    using StreamReader streamReader = new(fileStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
    foreach (TextMatch textMatch in Read(regex, streamReader, path, selectStringOptions))
    {
      yield return textMatch;
    }
  }

  public static IEnumerable<TextMatch> Read(Regex regex, TextReader textReader, string path, SelectStringOptions selectStringOptions)
  {
    ArgumentNullException.ThrowIfNull(regex);
    ArgumentNullException.ThrowIfNull(textReader);
    ArgumentNullException.ThrowIfNull(selectStringOptions);
    MatchWindow matchWindow = new(regex, selectStringOptions);
    while (textReader.ReadLine() is string line)
    {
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

  public static async IAsyncEnumerable<TextMatch> ReadFileAsync(
    Regex regex,
    string path,
    SelectStringOptions selectStringOptions,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(regex);
    ArgumentNullException.ThrowIfNull(selectStringOptions);
    FileStream fileStream = Open(path, asynchronous: true);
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
      using StreamReader streamReader = new(
        fileStream,
        Encoding.UTF8,
        detectEncodingFromByteOrderMarks: true,
        bufferSize: 1024,
        leaveOpen: true);
      await foreach (TextMatch textMatch in ReadAsync(regex, streamReader, path, selectStringOptions, cancellationToken)
        .ConfigureAwait(false))
      {
        yield return textMatch;
      }
    }
  }

  public static async IAsyncEnumerable<TextMatch> ReadAsync(
    Regex regex,
    TextReader textReader,
    string path,
    SelectStringOptions selectStringOptions,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(regex);
    ArgumentNullException.ThrowIfNull(textReader);
    ArgumentNullException.ThrowIfNull(selectStringOptions);
    MatchWindow matchWindow = new(regex, selectStringOptions);
    while (true)
    {
      cancellationToken.ThrowIfCancellationRequested();
      string? line = await textReader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
      if (line is null)
      {
        break;
      }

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

  private static FileStream Open(string path, bool asynchronous)
  {
    FileOptions fileOptions = FileOptions.SequentialScan;
    if (asynchronous)
    {
      fileOptions |= FileOptions.Asynchronous;
    }

    return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, fileOptions);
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
