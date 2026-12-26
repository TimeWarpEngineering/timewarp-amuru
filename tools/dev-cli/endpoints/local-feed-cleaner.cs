#region Purpose
// Remove this repository's packages without discarding other entries in the feed.
#endregion

namespace DevCli;

internal sealed class LocalFeedCleaner
{
  private readonly ITerminal Terminal;

  internal LocalFeedCleaner(ITerminal terminal)
  {
    Terminal = terminal;
  }

  internal async Task<int> CleanAsync(CancellationToken cancellationToken)
  {
    string? repoRoot = Git.FindRoot();
    if (repoRoot == null)
    {
      return 0;
    }

    string localFeedPath = Path.Combine(repoRoot, "artifacts", "packages");
    if (!Directory.Exists(localFeedPath))
    {
      return 0;
    }

    if (GuardedDeletion.IsReparsePoint(Path.Combine(repoRoot, "artifacts")) || GuardedDeletion.IsReparsePoint(localFeedPath))
    {
      await Terminal.WriteErrorLineAsync($"Skipped (reparse point): {localFeedPath}").ConfigureAwait(false);
      return 0;
    }

    GuardedDeletion? guardedDeletion = await GuardedDeletion.CreateAsync(repoRoot, Terminal, cancellationToken).ConfigureAwait(false);
    if (guardedDeletion is null)
    {
      return 0;
    }

    return await DeleteLocalFeedEntriesAsync(guardedDeletion, localFeedPath, cancellationToken).ConfigureAwait(false);
  }

  private async Task<int> DeleteLocalFeedEntriesAsync
  (
    GuardedDeletion guardedDeletion,
    string directory,
    CancellationToken cancellationToken
  )
  {
    int count = 0;
    foreach (string file in Directory.GetFiles(directory, "TimeWarp.Amuru.*.nupkg"))
    {
      cancellationToken.ThrowIfCancellationRequested();
      if (await guardedDeletion.TryDeletePathAsync(file, isDirectory: false, cancellationToken).ConfigureAwait(false))
      {
        count++;
      }
    }

    foreach (string child in Directory.GetDirectories(directory))
    {
      cancellationToken.ThrowIfCancellationRequested();
      if (GuardedDeletion.IsReparsePoint(child))
      {
        await Terminal.WriteErrorLineAsync($"Skipped (reparse point): {child}").ConfigureAwait(false);
        continue;
      }

      count += await DeleteLocalFeedEntriesAsync(guardedDeletion, child, cancellationToken).ConfigureAwait(false);

      if (!Directory.Exists(child) || !IsLocalFeedPackageDirectory(Path.GetFileName(child)))
      {
        continue;
      }

      if (await guardedDeletion.TryDeletePathAsync(child, isDirectory: true, cancellationToken).ConfigureAwait(false))
      {
        count++;
      }
    }

    return count;
  }

  private static bool IsLocalFeedPackageDirectory(string name)
  {
    return string.Equals(name, "timewarp.amuru", StringComparison.Ordinal)
      || string.Equals(name, "timewarp.amuru.tools", StringComparison.Ordinal);
  }
}
