#region Purpose
// Implementation of repository cleaning operations
#endregion

#region Design
// Safety rules for a destructive operation:
// - Enumeration never follows directory symlinks/reparse points, so a link inside the
//   repo can never cause deletion (or traversal) outside the repo.
// - CleanAsync skips node_modules, .git and nested repositories (including worktrees
//   with a .git file). Keep an output directory if recursive deletion would remove one.
// - A directory containing git-TRACKED files is skipped with a warning: "bin"/"obj" are
//   build-output conventions, but nothing stops a repo from tracking sources under those
//   names (e.g. tools/bin/*.sh), and tracked content must never be deleted by a cleaner.
// - Root bin children (files and subdirectories) use the same reparse and tracked-file
//   guards. dev and dev.exe are preserved by name.
#endregion

namespace TimeWarp.Amuru;

public sealed class RepoCleanService : IRepoCleanService
{
  private readonly ITerminal Terminal;

  public RepoCleanService(ITerminal terminal)
  {
    Terminal = terminal;
  }

  public async Task<CleanResult> CleanAsync(CancellationToken cancellationToken = default)
  {
    string? repoRoot = Git.FindRoot();
    if (repoRoot == null)
    {
      await Terminal.WriteErrorLineAsync("Not in a git repository").ConfigureAwait(false);
      return new CleanResult(0, 0, 0);
    }

    GuardedDeletion? guardedDeletion = await GuardedDeletion.CreateAsync(repoRoot, Terminal, cancellationToken).ConfigureAwait(false);
    if (guardedDeletion is null)
    {
      return new CleanResult(0, 0, 0);
    }

    string rootBinPath = Path.Combine(repoRoot, "bin");

    List<string> objDirectories = FindDirectories(repoRoot, "obj");
    var binDirectories = FindDirectories(repoRoot, "bin")
      .Where(dir => !string.Equals(dir, rootBinPath, StringComparison.Ordinal))
      .ToList();

    int objDirectoriesDeleted = await DeleteDirectoriesAsync(guardedDeletion, objDirectories, cancellationToken).ConfigureAwait(false);
    int binDirectoriesDeleted = await DeleteDirectoriesAsync(guardedDeletion, binDirectories, cancellationToken).ConfigureAwait(false);

    int rootBinFilesCleaned = await CleanRootBinDirectoryAsync(repoRoot, guardedDeletion, cancellationToken).ConfigureAwait(false);

    return new CleanResult(objDirectoriesDeleted, binDirectoriesDeleted, rootBinFilesCleaned);
  }

  private static bool IsProtectedDirectory(string path)
  {
    string name = Path.GetFileName(path);
    return string.Equals(name, ".git", StringComparison.OrdinalIgnoreCase)
      || string.Equals(name, "node_modules", StringComparison.OrdinalIgnoreCase)
      || Path.Exists(Path.Combine(path, ".git"));
  }

  private static bool ContainsProtectedDirectory(string path)
  {
    EnumerationOptions enumerationOptions = new()
    {
      RecurseSubdirectories = true,
      AttributesToSkip = FileAttributes.ReparsePoint,
      IgnoreInaccessible = false
    };
    return Directory.EnumerateDirectories(path, "*", enumerationOptions).Any(IsProtectedDirectory);
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI cleanup operation: directory enumeration failures should be reported as warnings and allow cleanup to continue."
  )]
  private List<string> FindDirectories(string root, string directoryName)
  {
    List<string> results = [];
    Stack<string> pending = new();
    pending.Push(root);

    while (pending.Count > 0)
    {
      string current = pending.Pop();

      try
      {
        foreach (string dir in Directory.GetDirectories(current))
        {
          FileAttributes fileAttributes = File.GetAttributes(dir);
          if ((fileAttributes & FileAttributes.ReparsePoint) != 0 || IsProtectedDirectory(dir))
          {
            continue;
          }

          if (string.Equals(Path.GetFileName(dir), directoryName, StringComparison.Ordinal))
          {
            if (!ContainsProtectedDirectory(dir))
            {
              results.Add(dir);
            }

            continue;
          }

          pending.Push(dir);
        }
      }
      catch (Exception exception)
      {
        Terminal.WriteErrorLine($"Warning: Error searching under {current}: {exception.Message}");
      }
    }

    return results;
  }

  private static async Task<int> DeleteDirectoriesAsync(GuardedDeletion guardedDeletion, IReadOnlyList<string> directories, CancellationToken cancellationToken)
  {
    int count = 0;

    foreach (string dir in directories)
    {
      if (await guardedDeletion.TryDeletePathAsync(dir, isDirectory: true, cancellationToken).ConfigureAwait(false))
      {
        count++;
      }
    }

    return count;
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "CLI cleanup operation: file/directory enumeration failures should be reported as warnings and allow cleanup to continue."
  )]
  private async Task<int> CleanRootBinDirectoryAsync(string repoRoot, GuardedDeletion guardedDeletion, CancellationToken cancellationToken)
  {
    string rootBinPath = Path.Combine(repoRoot, "bin");
    if (!Directory.Exists(rootBinPath) || GuardedDeletion.IsReparsePoint(rootBinPath) || IsProtectedDirectory(rootBinPath))
    {
      return 0;
    }

    int count = 0;
    string[] preserveNames = ["dev", "dev.exe"];

    try
    {
      foreach (string file in Directory.GetFiles(rootBinPath))
      {
        cancellationToken.ThrowIfCancellationRequested();
        string fileName = Path.GetFileName(file);
        if (preserveNames.Contains(fileName, StringComparer.OrdinalIgnoreCase))
        {
          continue;
        }

        if (await guardedDeletion.TryDeletePathAsync(file, isDirectory: false, cancellationToken).ConfigureAwait(false))
        {
          count++;
        }
      }

      foreach (string dir in Directory.GetDirectories(rootBinPath))
      {
        cancellationToken.ThrowIfCancellationRequested();
        if (!GuardedDeletion.IsReparsePoint(dir) && (IsProtectedDirectory(dir) || ContainsProtectedDirectory(dir)))
        {
          continue;
        }

        if (await guardedDeletion.TryDeletePathAsync(dir, isDirectory: true, cancellationToken).ConfigureAwait(false))
        {
          count++;
        }
      }
    }
    catch (Exception exception) when (exception is not OperationCanceledException)
    {
      await Terminal.WriteErrorLineAsync($"Warning: Error cleaning root bin directory: {exception.Message}").ConfigureAwait(false);
    }

    return count;
  }
}
