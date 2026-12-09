#region Purpose
// Shared path normalization, reparse-safe directory walk, and glob filtering.
#endregion

#region Design
// Recursive walks enumerate one directory at a time and skip reparse points so
// directory symlinks/junctions are not followed (copy/move/find/list). Hidden
// filtering is opt-out: default includeHidden=true matches shipped GetChildItem.
// Paths are normalized with Path.GetFullPath.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

internal static class FileSystemWalk
{
  public static string NormalizePath(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    return Path.GetFullPath(path);
  }

  public static string ResolveRoot(string path, out string? globPattern)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    if (GlobMatcher.IsGlob(path))
    {
      (string root, string pattern) = GlobMatcher.SplitGlobPath(path);
      globPattern = pattern;
      return NormalizePath(root);
    }

    globPattern = null;
    return NormalizePath(path);
  }

  public static bool IsReparsePoint(FileSystemInfo fileSystemInfo)
  {
    ArgumentNullException.ThrowIfNull(fileSystemInfo);
    return (fileSystemInfo.Attributes & FileAttributes.ReparsePoint) == FileAttributes.ReparsePoint;
  }

  public static bool IsHidden(FileSystemInfo fileSystemInfo)
  {
    ArgumentNullException.ThrowIfNull(fileSystemInfo);
    if ((fileSystemInfo.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden)
    {
      return true;
    }

    string name = fileSystemInfo.Name;
    return name.StartsWith('.', StringComparison.Ordinal) && name is not "." and not "..";
  }

  public static EnumerationOptions CreateEnumerationOptions()
  {
    return new EnumerationOptions
    {
      RecurseSubdirectories = false,
      IgnoreInaccessible = false,
      AttributesToSkip = FileAttributes.None,
      ReturnSpecialDirectories = false
    };
  }

  public static IEnumerable<FileSystemInfo> Enumerate(
    string rootPath,
    bool recursive,
    bool includeHidden,
    string? includePattern,
    string? excludePattern)
  {
    string root = NormalizePath(rootPath);
    DirectoryInfo directoryInfo = new(root);
    if (!directoryInfo.Exists)
    {
      throw new DirectoryNotFoundException($"Path not found: {root}");
    }

    bool matchNameOnly = includePattern is not null
      && !includePattern.Contains('/', StringComparison.Ordinal)
      && !includePattern.Contains('\\', StringComparison.Ordinal)
      && !includePattern.Contains("**", StringComparison.Ordinal);

    foreach (FileSystemInfo entryFileSystemInfo in Walk(directoryInfo, recursive, includeHidden))
    {
      if (!MatchesPattern(entryFileSystemInfo, root, includePattern, matchNameOnly, isExclude: false))
      {
        continue;
      }

      if (excludePattern is not null
        && MatchesPattern(entryFileSystemInfo, root, excludePattern, matchNameOnly: false, isExclude: true))
      {
        continue;
      }

      yield return entryFileSystemInfo;
    }
  }

  public static bool MatchesCriteria(FileSystemInfo entryFileSystemInfo, string root, FindCriteria findCriteria)
  {
    ArgumentNullException.ThrowIfNull(entryFileSystemInfo);
    ArgumentNullException.ThrowIfNull(findCriteria);

    if (findCriteria.Name is not null)
    {
      bool nameOnly = !findCriteria.Name.Contains('/', StringComparison.Ordinal)
        && !findCriteria.Name.Contains('\\', StringComparison.Ordinal)
        && !findCriteria.Name.Contains("**", StringComparison.Ordinal);
      if (!MatchesPattern(entryFileSystemInfo, root, findCriteria.Name, nameOnly, isExclude: false))
      {
        return false;
      }
    }

    bool sizeFilter = findCriteria.MinSize.HasValue || findCriteria.MaxSize.HasValue;
    if (sizeFilter)
    {
      if (entryFileSystemInfo is not FileInfo fileInfo)
      {
        return false;
      }

      long length = fileInfo.Length;
      if (findCriteria.MinSize.HasValue && length < findCriteria.MinSize.Value)
      {
        return false;
      }

      if (findCriteria.MaxSize.HasValue && length > findCriteria.MaxSize.Value)
      {
        return false;
      }
    }

    DateTimeOffset lastWrite = new(entryFileSystemInfo.LastWriteTime);
    if (findCriteria.ModifiedAfter.HasValue && lastWrite < findCriteria.ModifiedAfter.Value)
    {
      return false;
    }

    if (findCriteria.ModifiedBefore.HasValue && lastWrite > findCriteria.ModifiedBefore.Value)
    {
      return false;
    }

    if (findCriteria.Attributes.HasValue)
    {
      FileAttributes requiredFileAttributes = findCriteria.Attributes.Value;
      if ((entryFileSystemInfo.Attributes & requiredFileAttributes) != requiredFileAttributes)
      {
        return false;
      }
    }

    return true;
  }

  public static string RelativePath(string root, string fullName)
  {
    string relative = Path.GetRelativePath(root, fullName);
    return relative.Replace('\\', '/');
  }

  public static string ResolveFileDestination(string sourcePath, string destinationPath)
  {
    if (Directory.Exists(destinationPath))
    {
      return Path.Combine(destinationPath, Path.GetFileName(sourcePath));
    }

    return destinationPath;
  }

  public static string ResolveDirectoryDestination(string sourcePath, string destinationPath, string operation)
  {
    if (File.Exists(destinationPath))
    {
      throw new IOException($"{operation}: {destinationPath}: cannot overwrite non-directory");
    }

    if (Directory.Exists(destinationPath))
    {
      string name = Path.GetFileName(
        sourcePath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
      return Path.Combine(destinationPath, name);
    }

    return destinationPath;
  }

  private static IEnumerable<FileSystemInfo> Walk(
    DirectoryInfo directoryInfo,
    bool recursive,
    bool includeHidden)
  {
    EnumerationOptions enumerationOptions = CreateEnumerationOptions();

    foreach (FileSystemInfo entryFileSystemInfo in directoryInfo.EnumerateFileSystemInfos("*", enumerationOptions))
    {
      if (!includeHidden && IsHidden(entryFileSystemInfo))
      {
        continue;
      }

      yield return entryFileSystemInfo;

      if (recursive
        && entryFileSystemInfo is DirectoryInfo childDirectoryInfo
        && !IsReparsePoint(entryFileSystemInfo))
      {
        foreach (FileSystemInfo childFileSystemInfo in Walk(childDirectoryInfo, recursive: true, includeHidden))
        {
          yield return childFileSystemInfo;
        }
      }
    }
  }

  private static bool MatchesPattern(
    FileSystemInfo entryFileSystemInfo,
    string root,
    string? pattern,
    bool matchNameOnly,
    bool isExclude)
  {
    if (string.IsNullOrEmpty(pattern) || pattern == "*")
    {
      return !isExclude;
    }

    string candidate = matchNameOnly
      ? entryFileSystemInfo.Name
      : RelativePath(root, entryFileSystemInfo.FullName);

    if (isExclude && !pattern.Contains('/', StringComparison.Ordinal)
      && !pattern.Contains('\\', StringComparison.Ordinal)
      && !pattern.Contains("**", StringComparison.Ordinal))
    {
      candidate = entryFileSystemInfo.Name;
    }

    return GlobMatcher.IsMatch(candidate, pattern);
  }
}
