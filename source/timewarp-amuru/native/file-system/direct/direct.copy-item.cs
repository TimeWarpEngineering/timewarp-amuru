#region Purpose
// Direct API for copying files and directory trees.
#endregion

#region Design
// File.Copy for files; recursive walk for directories. Reparse points are skipped
// on the walk (the named source is copied; children that are links are not followed
// or copied). Enumeration uses AttributesToSkip=None so Hidden/System and Unix
// dotfiles are included. Destination-is-directory matches cp: copy into dest under
// the source name. preserveAttributes copies timestamps, attributes, and Unix mode.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Direct
{
  public static void CopyItem(
    string source,
    string destination,
    bool recursive = false,
    bool overwrite = false,
    bool preserveAttributes = true)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(source);
    ArgumentException.ThrowIfNullOrWhiteSpace(destination);

    if (GlobMatcher.IsGlob(source))
    {
      CopyGlob(source, destination, recursive, overwrite, preserveAttributes);
      return;
    }

    string sourcePath = FileSystemWalk.NormalizePath(source);
    string destinationPath = FileSystemWalk.NormalizePath(destination);

    if (Directory.Exists(sourcePath))
    {
      if (!recursive)
      {
        throw new IOException($"CopyItem: {source}: is a directory");
      }

      string destDirectory = FileSystemWalk.ResolveDirectoryDestination(sourcePath, destinationPath, "CopyItem");
      CopyDirectory(sourcePath, destDirectory, overwrite, preserveAttributes);
    }
    else if (File.Exists(sourcePath))
    {
      string destFile = FileSystemWalk.ResolveFileDestination(sourcePath, destinationPath);
      CopyFile(sourcePath, destFile, overwrite, preserveAttributes);
    }
    else
    {
      throw new FileNotFoundException($"Path not found: {source}", source);
    }
  }

  public static void Cp(
    string source,
    string destination,
    bool recursive = false,
    bool overwrite = false,
    bool preserveAttributes = true) =>
    CopyItem(source, destination, recursive, overwrite, preserveAttributes);

  private static void CopyGlob(
    string source,
    string destination,
    bool recursive,
    bool overwrite,
    bool preserveAttributes)
  {
    string root = FileSystemWalk.ResolveRoot(source, out string? globPattern);
    bool effectiveRecursive = recursive || GlobMatcher.PatternImpliesRecursive(globPattern);
    List<FileSystemInfo> matches = [.. FileSystemWalk.Enumerate(root, effectiveRecursive, includeHidden: true, globPattern, excludePattern: null)];
    if (matches.Count == 0)
    {
      throw new FileNotFoundException($"Path not found: {source}", source);
    }

    string destinationPath = FileSystemWalk.NormalizePath(destination);
    bool destinationIsDirectory = Directory.Exists(destinationPath);

    if (matches.Count > 1 && !destinationIsDirectory)
    {
      throw new IOException($"CopyItem: {destination}: target is not a directory");
    }

    foreach (FileSystemInfo matchFileSystemInfo in matches)
    {
      if (matchFileSystemInfo is DirectoryInfo)
      {
        if (!effectiveRecursive)
        {
          continue;
        }

        string destDirectory = destinationIsDirectory
          ? Path.Combine(destinationPath, matchFileSystemInfo.Name)
          : destinationPath;
        CopyDirectory(matchFileSystemInfo.FullName, destDirectory, overwrite, preserveAttributes);
      }
      else
      {
        string destFile = destinationIsDirectory
          ? Path.Combine(destinationPath, matchFileSystemInfo.Name)
          : destinationPath;
        CopyFile(matchFileSystemInfo.FullName, destFile, overwrite, preserveAttributes);
      }
    }
  }

  private static void CopyDirectory(
    string sourcePath,
    string destinationPath,
    bool overwrite,
    bool preserveAttributes)
  {
    Directory.CreateDirectory(destinationPath);
    DirectoryInfo sourceDirectoryInfo = new(sourcePath);
    EnumerationOptions enumerationOptions = FileSystemWalk.CreateEnumerationOptions();

    foreach (FileInfo fileInfo in sourceDirectoryInfo.EnumerateFiles("*", enumerationOptions))
    {
      if (FileSystemWalk.IsReparsePoint(fileInfo))
      {
        continue;
      }

      CopyFile(fileInfo.FullName, Path.Combine(destinationPath, fileInfo.Name), overwrite, preserveAttributes);
    }

    foreach (DirectoryInfo childDirectoryInfo in sourceDirectoryInfo.EnumerateDirectories("*", enumerationOptions))
    {
      if (FileSystemWalk.IsReparsePoint(childDirectoryInfo))
      {
        continue;
      }

      CopyDirectory(childDirectoryInfo.FullName, Path.Combine(destinationPath, childDirectoryInfo.Name), overwrite, preserveAttributes);
    }

    if (preserveAttributes)
    {
      CopyDirectoryAttributes(sourceDirectoryInfo, new DirectoryInfo(destinationPath));
    }
  }

  private static void CopyFile(
    string sourcePath,
    string destinationPath,
    bool overwrite,
    bool preserveAttributes)
  {
    string? parent = Path.GetDirectoryName(destinationPath);
    if (!string.IsNullOrEmpty(parent))
    {
      Directory.CreateDirectory(parent);
    }

    if (overwrite && File.Exists(destinationPath))
    {
      FileInfo existingFileInfo = new(destinationPath);
      if (existingFileInfo.IsReadOnly)
      {
        existingFileInfo.IsReadOnly = false;
      }
    }

    File.Copy(sourcePath, destinationPath, overwrite);

    if (preserveAttributes)
    {
      CopyFileAttributes(new FileInfo(sourcePath), new FileInfo(destinationPath));
    }
  }

  private static void CopyFileAttributes(FileInfo sourceFileInfo, FileInfo destinationFileInfo)
  {
    destinationFileInfo.CreationTime = sourceFileInfo.CreationTime;
    destinationFileInfo.LastWriteTime = sourceFileInfo.LastWriteTime;
    destinationFileInfo.LastAccessTime = sourceFileInfo.LastAccessTime;
    destinationFileInfo.Attributes = sourceFileInfo.Attributes & ~(FileAttributes.Directory | FileAttributes.ReparsePoint);
    CopyUnixFileMode(sourceFileInfo.FullName, destinationFileInfo.FullName);
  }

  private static void CopyDirectoryAttributes(DirectoryInfo sourceDirectoryInfo, DirectoryInfo destinationDirectoryInfo)
  {
    destinationDirectoryInfo.CreationTime = sourceDirectoryInfo.CreationTime;
    destinationDirectoryInfo.LastWriteTime = sourceDirectoryInfo.LastWriteTime;
    destinationDirectoryInfo.LastAccessTime = sourceDirectoryInfo.LastAccessTime;
    FileAttributes fileAttributes = sourceDirectoryInfo.Attributes & ~FileAttributes.ReparsePoint;
    destinationDirectoryInfo.Attributes = fileAttributes;
    CopyUnixFileMode(sourceDirectoryInfo.FullName, destinationDirectoryInfo.FullName);
  }

  private static void CopyUnixFileMode(string sourcePath, string destinationPath)
  {
    if (OperatingSystem.IsWindows())
    {
      return;
    }

    try
    {
      UnixFileMode unixFileMode = File.GetUnixFileMode(sourcePath);
      File.SetUnixFileMode(destinationPath, unixFileMode);
    }
    catch (PlatformNotSupportedException)
    {
    }
  }
}
