#region Purpose
// Applies a replacement to one file and atomically writes it when the text changes.
#endregion

#region Design
// The match runs on text with \r\n folded to \n so ^, $, and . see logical lines.
// When the text changes, the whole file is written back in the detected newline style,
// so a mixed-newline file comes out uniform. Zero replacements, or replacements that
// leave the text identical, skip encoding and the write, which keeps mtime and the
// original bytes. Binary files (NUL in a UTF-8 or no-BOM file) are skipped with zero
// replacements. Undecodable bytes, or a replacement that leaves text the encoding
// cannot write (such as a split surrogate pair), throw InvalidDataException naming
// the path instead of writing U+FFFD. A symlink is resolved to its final target and the target is rewritten,
// so the link stays a link (sed --follow-symlinks). The .bak goes beside the link
// path that was passed in, not beside the target. Hard links are still split by the
// move. The temp file lives in the target's directory so the final move stays on one
// volume. Create with the target mode before writing any bytes, then restore
// permissions filtered by the process umask before moving the file.
#endregion

namespace TimeWarp.Amuru.Native.Text;

internal static class TextReplace
{
  public static async Task<ReplaceResult> ReplaceFileAsync(
    Regex regex,
    string replacement,
    string path,
    ReplaceInFilesOptions replaceInFilesOptions,
    CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(regex);
    ArgumentNullException.ThrowIfNull(replacement);
    ArgumentNullException.ThrowIfNull(replaceInFilesOptions);
    byte[] bytes = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
    ReplacePlan replacePlan = Plan(regex, replacement, path, bytes, replaceInFilesOptions);
    if (!replacePlan.Changed)
    {
      return ToResult(replacePlan, backupPath: null);
    }

    string? backupPath = await CommitAsync(path, ResolveTarget(path), replacePlan.Encoded, replaceInFilesOptions.Backup, cancellationToken)
      .ConfigureAwait(false);
    return ToResult(replacePlan, backupPath);
  }

  private static ReplacePlan Plan(
    Regex regex,
    string replacement,
    string path,
    byte[] bytes,
    ReplaceInFilesOptions replaceInFilesOptions)
  {
    var textFileEncoding = TextFileEncoding.Detect(bytes);
    if (textFileEncoding.IsBinary(bytes))
    {
      return new ReplacePlan(path, 0, Changed: false, []);
    }

    string original = Decode(textFileEncoding, bytes, path);
    var newlineStyle = NewlineStyle.Detect(original);
    string normalized = newlineStyle.ToLineFeed(original);
    string normalizedReplacement = replacement.Replace("\r\n", "\n", StringComparison.Ordinal);
    int count = 0;
    string replaced = regex.Replace(
      normalized,
      match =>
      {
        if (replaceInFilesOptions.MaxReplacements is int limit && count >= limit)
        {
          return match.Value;
        }

        count++;
        return replaceInFilesOptions.SimpleMatch ? normalizedReplacement : match.Result(normalizedReplacement);
      });

    string updated = newlineStyle.Apply(replaced);
    bool changed = count > 0 && !string.Equals(updated, original, StringComparison.Ordinal);
    byte[] encoded = changed ? Encode(textFileEncoding, updated, path) : [];
    return new ReplacePlan(path, count, changed, encoded);
  }

  private static string Decode(TextFileEncoding textFileEncoding, byte[] bytes, string path)
  {
    try
    {
      return textFileEncoding.GetString(bytes);
    }
    catch (DecoderFallbackException decoderFallbackException)
    {
      string reason = $"not valid {textFileEncoding.Encoding.WebName} text";
      throw new InvalidDataException($"ReplaceInFiles: {path}: {reason}", decoderFallbackException);
    }
  }

  private static byte[] Encode(TextFileEncoding textFileEncoding, string text, string path)
  {
    try
    {
      return textFileEncoding.GetBytes(text);
    }
    catch (EncoderFallbackException encoderFallbackException)
    {
      string reason = $"replacement produced invalid {textFileEncoding.Encoding.WebName} text";
      throw new InvalidDataException($"ReplaceInFiles: {path}: {reason}", encoderFallbackException);
    }
  }

  private static string ResolveTarget(string path)
  {
    FileInfo fileInfo = new(path);
    if (fileInfo.LinkTarget is null)
    {
      return path;
    }

    FileSystemInfo? targetFileSystemInfo = fileInfo.ResolveLinkTarget(returnFinalTarget: true);
    return targetFileSystemInfo?.FullName ?? path;
  }

  private static ReplaceResult ToResult(ReplacePlan replacePlan, string? backupPath)
  {
    return new ReplaceResult
    {
      Path = replacePlan.Path,
      ReplacementCount = replacePlan.Count,
      Changed = replacePlan.Changed,
      BackupPath = backupPath
    };
  }

  private static async Task<string?> CommitAsync(
    string path,
    string target,
    byte[] contents,
    bool backup,
    CancellationToken cancellationToken)
  {
    string temp = CreateTempPath(target);
    FileStreamOptions fileStreamOptions = new()
    {
      Mode = FileMode.CreateNew,
      Access = FileAccess.Write,
      Share = FileShare.None,
      Options = FileOptions.Asynchronous
    };
    if (!OperatingSystem.IsWindows())
    {
      fileStreamOptions.UnixCreateMode = File.GetUnixFileMode(target);
    }

    FileStream fileStream = new(temp, fileStreamOptions);
    try
    {
      await using (fileStream.ConfigureAwait(false))
      {
        await fileStream.WriteAsync(contents, cancellationToken).ConfigureAwait(false);
      }

      if (!OperatingSystem.IsWindows() && fileStreamOptions.UnixCreateMode is UnixFileMode unixFileMode)
      {
        File.SetUnixFileMode(temp, unixFileMode);
      }

      string? backupPath = WriteBackup(path, backup);
      File.Move(temp, target, overwrite: true);
      return backupPath;
    }
    finally
    {
      DeleteIfExists(temp);
    }
  }

  private static string CreateTempPath(string path)
  {
    string? directory = Path.GetDirectoryName(path);
    if (string.IsNullOrEmpty(directory))
    {
      throw new IOException($"ReplaceInFiles: {path}: cannot determine directory");
    }

    return Path.Combine(
      directory,
      "." + Path.GetFileName(path) + "." + Guid.NewGuid().ToString("N") + ".tmp");
  }

  private static string? WriteBackup(string path, bool backup)
  {
    if (!backup)
    {
      return null;
    }

    string backupPath = path + ".bak";
    File.Copy(path, backupPath, overwrite: true);
    return backupPath;
  }

  private static void DeleteIfExists(string path)
  {
    if (!File.Exists(path))
    {
      return;
    }

    try
    {
      File.Delete(path);
    }
    catch (IOException)
    {
    }
    catch (UnauthorizedAccessException)
    {
    }
  }

  private readonly record struct ReplacePlan(
    string Path,
    int Count,
    bool Changed,
    byte[] Encoded);
}
