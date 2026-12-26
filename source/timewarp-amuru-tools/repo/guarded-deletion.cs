#region Purpose
// Protect tracked paths and links during repository and dev CLI feed cleanup.
#endregion

#region Design
// Index every ancestor once so a recursive delete needs only an exact lookup.
// Git uses slash separators even on Windows. NUL preserves whitespace in names.
// A failed index read disables deletion for the entire operation.
#endregion

namespace TimeWarp.Amuru;

internal sealed class GuardedDeletion
{
  private readonly ITerminal Terminal;
  private readonly HashSet<string> TrackedPaths;

  private GuardedDeletion(ITerminal terminal, HashSet<string> trackedPaths)
  {
    Terminal = terminal;
    TrackedPaths = trackedPaths;
  }

  internal static async Task<GuardedDeletion?> CreateAsync(string repoRoot, ITerminal terminal, CancellationToken cancellationToken)
  {
    CommandOutput commandOutput = await Shell.Builder("git")
      .WithArguments("-C", repoRoot, "ls-files", "-z")
      .CaptureAsync(cancellationToken).ConfigureAwait(false);

    if (!commandOutput.Success)
    {
      await terminal.WriteErrorLineAsync("Skipped cleanup: git ls-files failed").ConfigureAwait(false);
      return null;
    }

    HashSet<string> trackedPaths = new(StringComparer.OrdinalIgnoreCase);
    foreach (string entry in commandOutput.Stdout.Split('\0', StringSplitOptions.RemoveEmptyEntries))
    {
      string? path = Path.Combine(repoRoot, entry.Replace('/', Path.DirectorySeparatorChar));
      while (path != null && trackedPaths.Add(path))
      {
        path = Path.GetDirectoryName(path);
      }
    }

    return new GuardedDeletion(terminal, trackedPaths);
  }

  internal async Task<bool> TryDeletePathAsync
  (
    string path,
    bool isDirectory,
    CancellationToken cancellationToken
  )
  {
    cancellationToken.ThrowIfCancellationRequested();
    try
    {
      if (IsReparsePoint(path))
      {
        await Terminal.WriteErrorLineAsync($"Skipped (reparse point): {path}").ConfigureAwait(false);
        return false;
      }

      if (TrackedPaths.Contains(path))
      {
        string reason = isDirectory ? "contains git-tracked files" : "git-tracked file";
        await Terminal.WriteErrorLineAsync($"Skipped ({reason}): {path}").ConfigureAwait(false);
        return false;
      }

      if (isDirectory)
      {
        Directory.Delete(path, recursive: true);
      }
      else
      {
        File.Delete(path);
      }

      await Terminal.WriteLineAsync($"Deleted: {path}").ConfigureAwait(false);
      return true;
    }
    catch (IOException ioException)
    {
      await Terminal.WriteErrorLineAsync($"Warning: Could not delete {path}: {ioException.Message}").ConfigureAwait(false);
      return false;
    }
    catch (UnauthorizedAccessException unauthorizedAccessException)
    {
      await Terminal.WriteErrorLineAsync($"Warning: Could not delete {path}: {unauthorizedAccessException.Message}").ConfigureAwait(false);
      return false;
    }
  }

  internal static bool IsReparsePoint(string path)
  {
    if (new FileInfo(path).LinkTarget != null || new DirectoryInfo(path).LinkTarget != null)
    {
      return true;
    }

    return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
  }
}
