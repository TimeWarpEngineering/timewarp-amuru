#region Purpose
// Commands API for ReplaceInFiles: one stdout line per changed file, sed exit codes.
#endregion

#region Design
// Exit 0 when every file was readable, including when nothing matched.
// Exit 1 when a regex or I/O error occurs. A missing input path, an unreadable
// directory, or a file that is not valid text is reported on stderr as
// "ReplaceInFiles: <path>: <reason>" and the walk continues, so stdout still lists
// every file already changed. Stdout lists only files whose text changed, including
// dry-run hits.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public static partial class Commands
{
  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput ReplaceInFiles(
    string pattern,
    string replacement,
    string path,
    [TypeStemIdentifier("Shipped public API name")] ReplaceInFilesOptions? options = null)
  {
    try
    {
      ReplaceInFilesOptions resolvedReplaceInFilesOptions = TextPatterns.Replace(options);
      Regex regex = TextPatterns.Compile(pattern, resolvedReplaceInFilesOptions);
      ArgumentNullException.ThrowIfNull(replacement);
      return Replace(regex, replacement, TextFiles.Enumerate(path, TextFileQuery.From(resolvedReplaceInFilesOptions)), resolvedReplaceInFilesOptions);
    }
    catch (Exception exception)
    {
      return TextCommand.Fail("ReplaceInFiles", path, exception, TextCommand.NoMatchExitCode);
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput ReplaceInFiles(
    string pattern,
    string replacement,
    IEnumerable<string> paths,
    [TypeStemIdentifier("Shipped public API name")] ReplaceInFilesOptions? options = null)
  {
    try
    {
      ReplaceInFilesOptions resolvedReplaceInFilesOptions = TextPatterns.Replace(options);
      Regex regex = TextPatterns.Compile(pattern, resolvedReplaceInFilesOptions);
      ArgumentNullException.ThrowIfNull(replacement);
      return Replace(regex, replacement, TextFiles.Enumerate(TextFiles.RequirePaths(paths), TextFileQuery.From(resolvedReplaceInFilesOptions)), resolvedReplaceInFilesOptions);
    }
    catch (Exception exception)
    {
      return TextCommand.Fail("ReplaceInFiles", null, exception, TextCommand.NoMatchExitCode);
    }
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI command wrapper: unexpected failures should return error CommandOutput, not throw."
  )]
  public static CommandOutput ReplaceInFiles(
    string pattern,
    string replacement,
    string root,
    string globPattern,
    [TypeStemIdentifier("Shipped public API name")] ReplaceInFilesOptions? options = null)
  {
    try
    {
      ReplaceInFilesOptions resolvedReplaceInFilesOptions = TextPatterns.Replace(options);
      Regex regex = TextPatterns.Compile(pattern, resolvedReplaceInFilesOptions);
      ArgumentNullException.ThrowIfNull(replacement);
      var textFileQuery = TextFileQuery.FromGlob(globPattern, resolvedReplaceInFilesOptions.Include, resolvedReplaceInFilesOptions.Exclude);
      return Replace(regex, replacement, TextFiles.EnumerateGlob(root, textFileQuery), resolvedReplaceInFilesOptions);
    }
    catch (Exception exception)
    {
      return TextCommand.Fail("ReplaceInFiles", root, exception, TextCommand.NoMatchExitCode);
    }
  }

  private static CommandOutput Replace(
    Regex regex,
    string replacement,
    IEnumerable<TextFileItem> files,
    ReplaceInFilesOptions replaceInFilesOptions)
  {
    StringBuilder stdoutStringBuilder = new();
    StringBuilder stderrStringBuilder = new();
    bool error = false;
    foreach (TextFileItem textFileItem in files)
    {
      if (textFileItem.ErrorException is not null)
      {
        error = true;
        AppendReplaceError(stderrStringBuilder, textFileItem.Path, textFileItem.ErrorException);
        continue;
      }

      try
      {
        ReplaceResult replaceResult = TextReplace.ReplaceFile(regex, replacement, textFileItem.Path, replaceInFilesOptions);
        if (!replaceResult.Changed)
        {
          continue;
        }

        if (stdoutStringBuilder.Length > 0)
        {
          stdoutStringBuilder.Append('\n');
        }

        stdoutStringBuilder.Append(replaceResult.Path);
        stdoutStringBuilder.Append(": ");
        stdoutStringBuilder.Append(replaceResult.ReplacementCount.ToString(CultureInfo.InvariantCulture));
        stdoutStringBuilder.Append(" replacement(s)");
      }
      catch (Exception exception) when (TextCommand.IsFileError(exception))
      {
        error = true;
        AppendReplaceError(stderrStringBuilder, textFileItem.Path, exception);
      }
    }

    return new CommandOutput(stdoutStringBuilder.ToString(), stderrStringBuilder.ToString(), error ? TextCommand.NoMatchExitCode : 0);
  }

  private static void AppendReplaceError(StringBuilder stderrStringBuilder, string path, Exception exception)
  {
    if (stderrStringBuilder.Length > 0)
    {
      stderrStringBuilder.Append('\n');
    }

    stderrStringBuilder.Append("ReplaceInFiles: ");
    stderrStringBuilder.Append(path);
    stderrStringBuilder.Append(": ");
    stderrStringBuilder.Append(TextCommand.DescribeIo(exception));
  }
}
