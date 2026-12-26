#region Purpose
// Parses `git worktree list --porcelain` into WorktreeEntry values.
#endregion

#region Design
// Each worktree line starts a new entry with no branch until a branch line appears.
// Bare and detached entries therefore have no branch ref.
// The last record has no following `worktree ` line and is flushed after the loop.
#endregion

namespace TimeWarp.Amuru;

internal static class WorktreePorcelainParser
{
  public static IReadOnlyList<WorktreeEntry> Parse(string porcelainOutput)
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
      else if (line.TrimEnd() == "bare")
      {
        currentIsBare = true;
      }
    }

    if (currentPath != null)
    {
      entries.Add(new WorktreeEntry(currentPath, currentHeadCommit, currentBranchRef, currentIsBare));
    }

    return entries;
  }
}
