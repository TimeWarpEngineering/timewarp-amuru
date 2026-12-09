#region Purpose
// Commands API for SelectString: grep-format stdout and grep exit codes.
#endregion

#region Design
// Synchronous file reads avoid sync-over-async. Exit 0 means at least one match,
// 1 means none, 2 means a regex or I/O error (grep). A missing input path, an
// unreadable directory, or an unreadable file is reported on stderr as
// "SelectString: <path>: <reason>"; the walk continues, earlier stdout is kept, and
// any error forces exit 2. A line with several hits is printed once, like grep.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public static partial class Commands
{
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput SelectString(string pattern, string path, [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null)
  {
    try
    {
      SelectStringOptions resolvedSelectStringOptions = TextPatterns.Select(options);
      Regex regex = TextPatterns.Compile(pattern, resolvedSelectStringOptions);
      return Search(regex, TextFiles.Enumerate(path, TextFileQuery.From(resolvedSelectStringOptions)), resolvedSelectStringOptions);
    }
    catch (Exception exception)
    {
      return TextCommand.Fail("SelectString", path, exception, TextCommand.ErrorExitCode);
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput SelectString(
    string pattern,
    IEnumerable<string> paths,
    [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null)
  {
    try
    {
      SelectStringOptions resolvedSelectStringOptions = TextPatterns.Select(options);
      Regex regex = TextPatterns.Compile(pattern, resolvedSelectStringOptions);
      return Search(regex, TextFiles.Enumerate(TextFiles.RequirePaths(paths), TextFileQuery.From(resolvedSelectStringOptions)), resolvedSelectStringOptions);
    }
    catch (Exception exception)
    {
      return TextCommand.Fail("SelectString", null, exception, TextCommand.ErrorExitCode);
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput SelectString(
    string pattern,
    string root,
    string globPattern,
    [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null)
  {
    try
    {
      SelectStringOptions resolvedSelectStringOptions = TextPatterns.Select(options);
      Regex regex = TextPatterns.Compile(pattern, resolvedSelectStringOptions);
      var textFileQuery = TextFileQuery.FromGlob(globPattern, resolvedSelectStringOptions.Include, resolvedSelectStringOptions.Exclude);
      return Search(regex, TextFiles.EnumerateGlob(root, textFileQuery), resolvedSelectStringOptions);
    }
    catch (Exception exception)
    {
      return TextCommand.Fail("SelectString", root, exception, TextCommand.ErrorExitCode);
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput SelectString(
    string pattern,
    [TypeStemIdentifier("Shipped public API name")] TextReader reader,
    string? path = null,
    [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null)
  {
    try
    {
      ArgumentNullException.ThrowIfNull(reader);
      SelectStringOptions resolvedSelectStringOptions = TextPatterns.Select(options);
      Regex regex = TextPatterns.Compile(pattern, resolvedSelectStringOptions);
      string label = path ?? TextFiles.StandardInputPath;
      return Format(TextSearch.Read(regex, reader, label, resolvedSelectStringOptions));
    }
    catch (Exception exception)
    {
      return TextCommand.Fail("SelectString", path, exception, TextCommand.ErrorExitCode);
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput SelectString(
    string pattern,
    Stream stream,
    string? path = null,
    [TypeStemIdentifier("Shipped public API name")] SelectStringOptions? options = null)
  {
    try
    {
      ArgumentNullException.ThrowIfNull(stream);
      using StreamReader streamReader = new(
        stream,
        Encoding.UTF8,
        detectEncodingFromByteOrderMarks: true,
        bufferSize: 1024,
        leaveOpen: true);
      return SelectString(pattern, streamReader, path, options);
    }
    catch (Exception exception)
    {
      return TextCommand.Fail("SelectString", path, exception, TextCommand.ErrorExitCode);
    }
  }

  private static CommandOutput Search(Regex regex, IEnumerable<TextFileItem> files, SelectStringOptions selectStringOptions)
  {
    StringBuilder stdoutStringBuilder = new();
    StringBuilder stderrStringBuilder = new();
    bool any = false;
    bool error = false;
    foreach (TextFileItem textFileItem in files)
    {
      if (textFileItem.ErrorException is not null)
      {
        error = true;
        AppendError(stderrStringBuilder, textFileItem.Path, textFileItem.ErrorException);
        continue;
      }

      try
      {
        int lastLine = 0;
        foreach (TextMatch textMatch in TextSearch.ReadFile(regex, textFileItem.Path, selectStringOptions))
        {
          any = true;
          if (textMatch.LineNumber == lastLine)
          {
            continue;
          }

          lastLine = textMatch.LineNumber;
          AppendHit(stdoutStringBuilder, textMatch);
        }
      }
      catch (Exception exception) when (TextCommand.IsFileError(exception))
      {
        error = true;
        AppendError(stderrStringBuilder, textFileItem.Path, exception);
      }
    }

    int exit = error ? TextCommand.ErrorExitCode : any ? 0 : TextCommand.NoMatchExitCode;
    return new CommandOutput(stdoutStringBuilder.ToString(), stderrStringBuilder.ToString(), exit);
  }

  private static CommandOutput Format(IEnumerable<TextMatch> matches)
  {
    StringBuilder stdoutStringBuilder = new();
    bool any = false;
    int lastLine = 0;
    foreach (TextMatch textMatch in matches)
    {
      any = true;
      if (textMatch.LineNumber == lastLine)
      {
        continue;
      }

      lastLine = textMatch.LineNumber;
      AppendHit(stdoutStringBuilder, textMatch);
    }

    return new CommandOutput(stdoutStringBuilder.ToString(), string.Empty, any ? 0 : TextCommand.NoMatchExitCode);
  }

  private static void AppendHit(StringBuilder stdoutStringBuilder, TextMatch textMatch)
  {
    if (stdoutStringBuilder.Length > 0)
    {
      stdoutStringBuilder.Append('\n');
    }

    stdoutStringBuilder.Append(textMatch.Path);
    stdoutStringBuilder.Append(':');
    stdoutStringBuilder.Append(textMatch.LineNumber.ToString(CultureInfo.InvariantCulture));
    stdoutStringBuilder.Append(':');
    stdoutStringBuilder.Append(textMatch.Line);
  }

  private static void AppendError(StringBuilder stderrStringBuilder, string file, Exception exception)
  {
    if (stderrStringBuilder.Length > 0)
    {
      stderrStringBuilder.Append('\n');
    }

    stderrStringBuilder.Append("SelectString: ");
    stderrStringBuilder.Append(file);
    stderrStringBuilder.Append(": ");
    stderrStringBuilder.Append(TextCommand.DescribeIo(exception));
  }
}
