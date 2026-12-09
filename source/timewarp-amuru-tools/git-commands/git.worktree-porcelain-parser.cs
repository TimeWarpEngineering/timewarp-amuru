#region Purpose
// Parses `git worktree list --porcelain` into WorktreeEntry values.
#endregion

#region Design
// The type is internal. Git.ParseWorktreeList is the public entry. A record starts at a `worktree ` line,
// `detached` clears the branch, and `bare` is its own flag. A record is flushed when the next `worktree ` line
// starts. The split drops empty lines, so the blank-line branch only sees whitespace-only lines such as a bare `\r`.
// The last record has no following `worktree ` line and is flushed after the loop.
#endregion

namespace TimeWarp.Amuru;

internal static class WorktreePorcelainParser
{
  public static IReadOnlyList<WorktreeEntry> ParseWorktreeList(string porcelainOutput)
  {
    List<WorktreeEntry> entries = new();

    if (string.IsNullOrWhiteSpace(porcelainOutput))
    {
      return entries;
    }

    string[] lines = porcelainOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries);

    string? currentPath = null;
    string? currentHeadCommit = null;
    string? currentBranchRef = null;
    bool currentIsBare = false;

    foreach (string line in lines)
    {
      if (line.StartsWith("worktree ", StringComparison.Ordinal))
      {
        if (currentPath != null)
        {
          entries.Add(new WorktreeEntry(currentPath, currentHeadCommit, currentBranchRef, currentIsBare));
        }

        currentPath = line["worktree ".Length..].Trim();
        currentHeadCommit = null;
        currentBranchRef = null;
        currentIsBare = false;
      }
      else if (line.StartsWith("HEAD ", StringComparison.Ordinal))
      {
        currentHeadCommit = line["HEAD ".Length..].Trim();
      }
      else if (line.StartsWith("branch ", StringComparison.Ordinal))
      {
        currentBranchRef = line["branch ".Length..].Trim();
      }
      else if (line == "bare")
      {
        currentIsBare = true;
      }
      else if (line == "detached")
      {
        currentBranchRef = null;
      }
      else if (string.IsNullOrWhiteSpace(line))
      {
        if (currentPath != null)
        {
          entries.Add(new WorktreeEntry(currentPath, currentHeadCommit, currentBranchRef, currentIsBare));
          currentPath = null;
          currentHeadCommit = null;
          currentBranchRef = null;
          currentIsBare = false;
        }
      }
    }

    if (currentPath != null)
    {
      entries.Add(new WorktreeEntry(currentPath, currentHeadCommit, currentBranchRef, currentIsBare));
    }

    return entries;
  }
}
