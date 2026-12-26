# Git commands

Reference `TimeWarp.Amuru.Tools` and import `TimeWarp.Amuru`. For commands that return a result, check `Success` before using the value. On failure, `ErrorMessage` carries Git's diagnostic when available.

## Find a repository

```csharp
string root = Git.FindRoot() ?? throw new InvalidOperationException("Outside a repository");
string? name = await Git.GetRepositoryNameAsync(root);
```

## Clone and configure a bare repository

`ConfigureFetchRefspecAsync` tells future fetches where to store remote branches.

```csharp
GitCloneResult clone = await Git.CloneBareAsync("https://example.org/team/app.git", "app.git");
if (clone.Success)
{
  GitConfigureFetchRefspecResult config = await Git.ConfigureFetchRefspecAsync(clone.Path!);
}
```

## Refresh remote branches

After fetching, use `SetRemoteHeadAutoAsync` to align the local origin/HEAD with the remote default.

```csharp
GitFetchResult fetch = await Git.FetchAsync("app.git");
if (fetch.Success)
{
  GitSetRemoteHeadResult head = await Git.SetRemoteHeadAutoAsync("app.git");
}
```

## Update a branch

Use `UpdateDefaultBranchAsync` to combine default branch detection and update. To choose a branch explicitly, use `UpdateBranchAsync`. It fast-forwards a checked-out branch in its worktree.

```csharp
GitDefaultBranchResult branch = await Git.GetDefaultBranchAsync();
if (branch.Success)
{
  GitBranchUpdateResult update = await Git.UpdateBranchAsync(branch.BranchName!);
}
```

## Count commits ahead

Use `GetCommitsAheadAsync("origin/main")` for a specific base or let Git detect the remote default.

```csharp
GitCommitCountResult ahead = await Git.GetCommitsAheadOfDefaultBranchAsync();
if (ahead.Success) Console.WriteLine(ahead.Count);
```

## List and locate worktrees

`WorktreeListPorcelainAsync` returns parsed entries. For one branch, use `GetWorktreePathAsync`. A successful lookup with a null `Path` means the branch has no checkout. A failed lookup has `Success == false`.

```csharp
GitWorktreeListResult list = await Git.WorktreeListPorcelainAsync("app.git");
if (!list.Success) throw new InvalidOperationException(list.ErrorMessage);
foreach (WorktreeEntry entry in list.Entries)
{
  Console.WriteLine($"{entry.Path} {entry.BranchRef}");
}
```

## Add and remove a worktree

Use `WorktreeAddAsync` for an existing branch. This example creates a new branch without tracking its start point, then removes the checkout. The branch remains. Relative removal paths resolve from the caller's current directory.

```csharp
string path = Path.GetFullPath("feature");
GitWorktreeAddResult added = await Git.WorktreeAddNewBranchAsync(
  "app.git", path, "feature", "origin/main", noTrack: true);
if (added.Success)
{
  GitWorktreeRemoveResult removed = await Git.WorktreeRemoveAsync(path);
}
```
