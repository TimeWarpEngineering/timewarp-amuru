#region Purpose
// Resolves SelectString and ReplaceInFiles inputs to files via FindItem's walker.
#endregion

#region Design
// Direct calls FileSystem.Direct.FindItem and throws on the first missing path or
// unreadable directory. Commands walk synchronously, one directory at a time, with
// the same rules as FileSystemWalk (hidden entries included, reparse-point directories
// not followed). A missing input path or an unreadable directory becomes a
// TextFileItem with an Error, so the caller reports it and the walk continues.
// A sequence of paths is validated up front (RequirePaths), so a null or blank entry
// fails the call before any file is read or written.
// Include/Exclude reuse GlobMatcher name rules: a slash or ** matches the relative
// path; otherwise the file name.
#endregion

namespace TimeWarp.Amuru.Native.Text;

using FileSystem = TimeWarp.Amuru.Native.FileSystem;

internal readonly record struct TextFileQuery(string? NameGlob, string? Include, string? Exclude)
{
  public static TextFileQuery From(SelectStringOptions selectStringOptions)
  {
    ArgumentNullException.ThrowIfNull(selectStringOptions);
    return new TextFileQuery(null, selectStringOptions.Include, selectStringOptions.Exclude);
  }

  public static TextFileQuery From(ReplaceInFilesOptions replaceInFilesOptions)
  {
    ArgumentNullException.ThrowIfNull(replaceInFilesOptions);
    return new TextFileQuery(null, replaceInFilesOptions.Include, replaceInFilesOptions.Exclude);
  }

  public static TextFileQuery FromGlob(string globPattern, string? include, string? exclude)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(globPattern);
    return new TextFileQuery(globPattern, include, exclude);
  }

  public FileSystem.FindCriteria? FindCriteria
  {
    get
    {
      string? name = NameGlob ?? Include;
      return name is null ? null : new FileSystem.FindCriteria { Name = name };
    }
  }

  public string? ExtraInclude => NameGlob is null ? null : Include;
}

internal readonly record struct TextFileItem(string Path, Exception? ErrorException);

internal static class TextFiles
{
  public const string StandardInputPath = "-";

  public static string RequireExisting(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    string full = Path.GetFullPath(path);
    if (File.Exists(full) || Directory.Exists(full))
    {
      return full;
    }

    throw new FileNotFoundException($"Path not found: {full}", full);
  }

  public static string[] RequirePaths(IEnumerable<string> paths)
  {
    ArgumentNullException.ThrowIfNull(paths);
    string[] list = [.. paths];
    foreach (string path in list)
    {
      ArgumentException.ThrowIfNullOrWhiteSpace(path, nameof(paths));
    }

    return list;
  }

  public static IEnumerable<TextFileItem> Enumerate(string path, TextFileQuery textFileQuery)
  {
    return Enumerate([path], textFileQuery);
  }

  public static IEnumerable<TextFileItem> Enumerate(IEnumerable<string> paths, TextFileQuery textFileQuery)
  {
    ArgumentNullException.ThrowIfNull(paths);
    foreach (string path in paths)
    {
      string? full = null;
      Exception? errorException = null;
      try
      {
        full = RequireExisting(path);
      }
      catch (FileNotFoundException fileNotFoundException)
      {
        errorException = fileNotFoundException;
      }

      if (full is null)
      {
        yield return new TextFileItem(path, errorException);
        continue;
      }

      if (File.Exists(full))
      {
        if (AcceptsFile(Path.GetDirectoryName(full) ?? full, new FileInfo(full), textFileQuery.Include, textFileQuery.Exclude))
        {
          yield return new TextFileItem(full, null);
        }

        continue;
      }

      foreach (TextFileItem textFileItem in WalkDirectory(full, new DirectoryInfo(full), textFileQuery))
      {
        yield return textFileItem;
      }
    }
  }

  public static IEnumerable<TextFileItem> EnumerateGlob(string root, TextFileQuery textFileQuery)
  {
    string full = RequireDirectory(root);
    return WalkDirectory(full, new DirectoryInfo(full), textFileQuery);
  }

  public static async IAsyncEnumerable<string> EnumerateAsync(
    string path,
    TextFileQuery textFileQuery,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    string full = RequireExisting(path);
    cancellationToken.ThrowIfCancellationRequested();
    if (File.Exists(full))
    {
      if (AcceptsFile(Path.GetDirectoryName(full) ?? full, new FileInfo(full), textFileQuery.Include, textFileQuery.Exclude))
      {
        yield return full;
      }

      yield break;
    }

    await foreach (string file in EnumerateDirectoryAsync(full, textFileQuery, cancellationToken).ConfigureAwait(false))
    {
      yield return file;
    }
  }

  public static async IAsyncEnumerable<string> EnumerateAsync(
    IEnumerable<string> paths,
    TextFileQuery textFileQuery,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(paths);
    foreach (string path in paths)
    {
      cancellationToken.ThrowIfCancellationRequested();
      await foreach (string file in EnumerateAsync(path, textFileQuery, cancellationToken).ConfigureAwait(false))
      {
        yield return file;
      }
    }
  }

  public static IAsyncEnumerable<string> EnumerateGlobAsync(
    string root,
    TextFileQuery textFileQuery,
    CancellationToken cancellationToken = default)
  {
    string full = RequireDirectory(root);
    return EnumerateDirectoryAsync(full, textFileQuery, cancellationToken);
  }

  public static bool AcceptsFile(string root, FileSystemInfo entryFileSystemInfo, string? include, string? exclude)
  {
    ArgumentNullException.ThrowIfNull(entryFileSystemInfo);
    if (entryFileSystemInfo is not FileInfo)
    {
      return false;
    }

    if (include is not null && !Matches(root, entryFileSystemInfo, include))
    {
      return false;
    }

    if (exclude is not null && Matches(root, entryFileSystemInfo, exclude))
    {
      return false;
    }

    return true;
  }

  private static IEnumerable<TextFileItem> WalkDirectory(string root, DirectoryInfo directoryInfo, TextFileQuery textFileQuery)
  {
    List<FileSystemInfo> entries = [];
    Exception? errorException = null;
    try
    {
      entries.AddRange(directoryInfo.EnumerateFileSystemInfos("*", FileSystem.FileSystemWalk.CreateEnumerationOptions()));
    }
    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
    {
      errorException = exception;
    }

    if (errorException is not null)
    {
      yield return new TextFileItem(directoryInfo.FullName, errorException);
      yield break;
    }

    FileSystem.FindCriteria? findCriteria = textFileQuery.FindCriteria;
    foreach (FileSystemInfo entryFileSystemInfo in entries)
    {
      if (entryFileSystemInfo is DirectoryInfo childDirectoryInfo)
      {
        if (FileSystem.FileSystemWalk.IsReparsePoint(childDirectoryInfo))
        {
          continue;
        }

        foreach (TextFileItem textFileItem in WalkDirectory(root, childDirectoryInfo, textFileQuery))
        {
          yield return textFileItem;
        }

        continue;
      }

      if (findCriteria is not null && !FileSystem.FileSystemWalk.MatchesCriteria(entryFileSystemInfo, root, findCriteria))
      {
        continue;
      }

      if (!AcceptsFile(root, entryFileSystemInfo, textFileQuery.ExtraInclude, textFileQuery.Exclude))
      {
        continue;
      }

      yield return new TextFileItem(entryFileSystemInfo.FullName, null);
    }
  }

  private static async IAsyncEnumerable<string> EnumerateDirectoryAsync(
    string root,
    TextFileQuery textFileQuery,
    [EnumeratorCancellation] CancellationToken cancellationToken)
  {
    await foreach (FileSystemInfo entryFileSystemInfo in FileSystem.Direct.FindItem(root, textFileQuery.FindCriteria, cancellationToken)
      .ConfigureAwait(false))
    {
      if (!AcceptsFile(root, entryFileSystemInfo, textFileQuery.ExtraInclude, textFileQuery.Exclude))
      {
        continue;
      }

      yield return entryFileSystemInfo.FullName;
    }
  }

  private static string RequireDirectory(string root)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(root);
    string full = Path.GetFullPath(root);
    if (!Directory.Exists(full))
    {
      throw new DirectoryNotFoundException($"Path not found: {full}");
    }

    return full;
  }

  private static bool Matches(string root, FileSystemInfo entryFileSystemInfo, string pattern)
  {
    bool nameOnly = !pattern.Contains('/', StringComparison.Ordinal)
      && !pattern.Contains('\\', StringComparison.Ordinal)
      && !pattern.Contains("**", StringComparison.Ordinal);
    string candidate = nameOnly ? entryFileSystemInfo.Name : FileSystem.FileSystemWalk.RelativePath(root, entryFileSystemInfo.FullName);
    return FileSystem.GlobMatcher.IsMatch(candidate, pattern);
  }
}
