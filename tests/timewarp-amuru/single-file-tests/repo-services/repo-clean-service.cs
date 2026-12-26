#!/usr/bin/env -S dotnet --
#:include ../../../../source/timewarp-amuru-tools/repo/guarded-deletion.cs
#:include ../../../../tools/dev-cli/endpoints/local-feed-cleaner.cs

#region Purpose
// Tests for RepoCleanService - validates repository cleaning operations
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Repo_Services
{
  [TestTag("Repo")]
  public class RepoCleanService_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<RepoCleanService_Given_>();

    public static async Task Constructor_WithValidTerminal_ShouldSucceed()
    {
      using TestTerminal testTerminal = new();
      RepoCleanService repoCleanService = new(testTerminal);

      repoCleanService.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task CleanAsync_WhenNotInGitRepo_ShouldReturnEmptyResult()
    {
      using TestTerminal testTerminal = new();
      RepoCleanService repoCleanService = new(testTerminal);

      string tempDir = Path.Combine(Path.GetTempPath(), $"not-a-repo-{Guid.NewGuid()}");
      Directory.CreateDirectory(tempDir);

      string originalDir = Directory.GetCurrentDirectory();
      try
      {
        Directory.SetCurrentDirectory(tempDir);
        CleanResult cleanResult = await repoCleanService.CleanAsync();

        cleanResult.ObjDirectoriesDeleted.ShouldBe(0);
        cleanResult.BinDirectoriesDeleted.ShouldBe(0);
        cleanResult.RootBinFilesCleaned.ShouldBe(0);
        testTerminal.ErrorOutput.ShouldContain("Not in a git repository");
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        Directory.Delete(tempDir, recursive: true);
      }
    }

    public static async Task CleanAsync_WhenInGitRepo_ShouldDeleteObjDirectories()
    {
      string originalDir = Directory.GetCurrentDirectory();
      string root = await GitRepositoryFixture.CreateRepositoryAsync("clean-obj");
      try
      {
        string objDir = Path.Combine(root, "project", "obj");
        Directory.CreateDirectory(objDir);
        await GitRepositoryFixture.CommitFileAsync(root, "other/obj/sub dir/keep.txt", "keep", "Track source");
        Directory.SetCurrentDirectory(root);
        using TestTerminal testTerminal = new();
        CleanResult cleanResult = await new RepoCleanService(testTerminal).CleanAsync();

        cleanResult.ObjDirectoriesDeleted.ShouldBe(1);
        Directory.Exists(objDir).ShouldBeFalse();
        File.Exists(Path.Combine(root, "other", "obj", "sub dir", "keep.txt")).ShouldBeTrue();
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        GitRepositoryFixture.Delete(root);
      }
    }

    public static async Task CleanAsync_WhenObjDeletionRemovesNestedBin_ShouldContinueToRootBin()
    {
      string originalDir = Directory.GetCurrentDirectory();
      string root = await GitRepositoryFixture.CreateRepositoryAsync("clean-nested-bin");
      try
      {
        Directory.SetCurrentDirectory(root);
        Directory.CreateDirectory("project/obj/x/bin");
        Directory.CreateDirectory("bin");
        await File.WriteAllTextAsync("bin/output.txt", "output");

        using TestTerminal testTerminal = new();
        CleanResult cleanResult = await new RepoCleanService(testTerminal).CleanAsync();

        cleanResult.ShouldBe(new CleanResult(1, 0, 1));
        Directory.Exists("project/obj").ShouldBeFalse();
        File.Exists("bin/output.txt").ShouldBeFalse();
        testTerminal.ErrorOutput.ShouldContain("Warning: Could not delete");
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        GitRepositoryFixture.Delete(root);
      }
    }

    public static async Task CleanAsync_WhenGitFails_ShouldSkipAllCandidates()
    {
      string originalDir = Directory.GetCurrentDirectory();
      string root = await GitRepositoryFixture.CreateRepositoryAsync("clean-failure");
      try
      {
        Directory.SetCurrentDirectory(root);
        Directory.CreateDirectory("obj");
        Directory.CreateDirectory("project/bin");
        using TestTerminal testTerminal = new();
        using (CommandMock.Enable())
        {
          CommandMock.Setup("git", "-C", root, "ls-files", "-z").ReturnsError("index unavailable", 128);
          CleanResult cleanResult = await new RepoCleanService(testTerminal).CleanAsync();

          cleanResult.ShouldBe(new CleanResult(0, 0, 0));
          CommandMock.CallCount("git", "-C", root, "ls-files", "-z").ShouldBe(1);
          Directory.Exists("obj").ShouldBeTrue();
          Directory.Exists("project/bin").ShouldBeTrue();
          testTerminal.ErrorOutput.ShouldContain("git ls-files failed");
        }
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        GitRepositoryFixture.Delete(root);
      }
    }

    public static async Task CleanAsync_ShouldPreservePackagesGitRefsAndNestedRepositories()
    {
      string originalDir = Directory.GetCurrentDirectory();
      string root = await GitRepositoryFixture.CreateRepositoryAsync("clean");
      try
      {
        await GitRepositoryFixture.CommitFileAsync(root, ".gitignore", "node_modules/", "Ignore dependencies");
        await GitRepositoryFixture.GitAsync(root, "branch", "bin/x");
        string packageBin = Path.Combine(root, "node_modules", "x", "bin");
        Directory.CreateDirectory(packageBin);
        string tool = Path.Combine(packageBin, "tool");
        await File.WriteAllTextAsync(tool, "keep");

        string nested = Path.Combine(root, "nested");
        await GitRepositoryFixture.GitAsync(root, "init", nested);
        await GitRepositoryFixture.GitAsync(nested, "config", "user.name", "Amuru Tests");
        await GitRepositoryFixture.GitAsync(nested, "config", "user.email", "amuru-tests@example.com");
        await GitRepositoryFixture.CommitFileAsync(nested, "bin/tracked", "keep", "Track tool");
        string worktree = Path.Combine(root, "bin", "linked");
        await GitRepositoryFixture.GitAsync(root, "worktree", "add", "--detach", worktree);
        string linkedObj = Path.Combine(worktree, "obj");
        Directory.CreateDirectory(linkedObj);

        string embedded = Path.Combine(root, "other", "obj", "vendor", "node_modules");
        Directory.CreateDirectory(embedded);
        string bin = Path.Combine(root, "project", "bin");
        string obj = Path.Combine(root, "project", "obj");
        Directory.CreateDirectory(bin);
        Directory.CreateDirectory(obj);
        Directory.SetCurrentDirectory(root);
        using TestTerminal testTerminal = new();
        CleanResult cleanResult = await new RepoCleanService(testTerminal).CleanAsync();

        File.Exists(tool).ShouldBeTrue();
        await GitRepositoryFixture.GitAsync(root, "show-ref", "--verify", "refs/heads/bin/x");
        File.Exists(Path.Combine(nested, "bin", "tracked")).ShouldBeTrue();
        Directory.Exists(linkedObj).ShouldBeTrue();
        Directory.Exists(embedded).ShouldBeTrue();
        Directory.Exists(bin).ShouldBeFalse();
        Directory.Exists(obj).ShouldBeFalse();
        cleanResult.BinDirectoriesDeleted.ShouldBe(1);
        cleanResult.ObjDirectoriesDeleted.ShouldBe(1);
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        GitRepositoryFixture.Delete(root);
      }
    }

    public static async Task CleanAsync_RootBin_ShouldSkipTrackedFilesReparsePointsAndPreservedNames()
    {
      string tempRoot = Path.Combine(AppContext.BaseDirectory, "temp-fixtures", Guid.NewGuid().ToString("N"));
      string sentinel = Path.Combine(AppContext.BaseDirectory, "temp-fixtures", $"sentinel-{Guid.NewGuid():N}");
      string originalDir = Directory.GetCurrentDirectory();
      try
      {
        Directory.CreateDirectory(tempRoot);
        CommandOutput initCommandOutput = await Shell.Builder("git")
          .WithArguments("-C", tempRoot, "init")
          .WithNoValidation()
          .CaptureAsync();
        initCommandOutput.Success.ShouldBeTrue();

        string bin = Path.Combine(tempRoot, "bin");
        Directory.CreateDirectory(bin);
        await File.WriteAllTextAsync(Path.Combine(bin, "dev"), "keep");
        await File.WriteAllTextAsync(Path.Combine(bin, "dev.exe"), "keep");
        await File.WriteAllTextAsync(Path.Combine(bin, "loose.txt"), "delete");
        await File.WriteAllTextAsync(Path.Combine(bin, "tracked.txt"), "keep");

        string looseDir = Path.Combine(bin, "loose-dir");
        Directory.CreateDirectory(looseDir);
        await File.WriteAllTextAsync(Path.Combine(looseDir, "a.txt"), "delete");

        string trackedDir = Path.Combine(bin, "tracked-dir");
        Directory.CreateDirectory(trackedDir);
        await File.WriteAllTextAsync(Path.Combine(trackedDir, "a.txt"), "keep");

        Directory.CreateDirectory(sentinel);
        string sentinelFile = Path.Combine(sentinel, "keep.txt");
        await File.WriteAllTextAsync(sentinelFile, "keep");
        File.CreateSymbolicLink(Path.Combine(bin, "linked-dir"), sentinel);
        File.CreateSymbolicLink(Path.Combine(bin, "linked-file"), sentinelFile);

        CommandOutput addCommandOutput = await Shell.Builder("git")
          .WithArguments("-C", tempRoot, "add", "--", "bin/tracked.txt", "bin/tracked-dir/a.txt")
          .WithNoValidation()
          .CaptureAsync();
        addCommandOutput.Success.ShouldBeTrue();

        Directory.SetCurrentDirectory(tempRoot);
        using TestTerminal testTerminal = new();
        RepoCleanService repoCleanService = new(testTerminal);
        CleanResult cleanResult = await repoCleanService.CleanAsync();

        cleanResult.RootBinFilesCleaned.ShouldBe(2);
        File.Exists(Path.Combine(bin, "dev")).ShouldBeTrue();
        File.Exists(Path.Combine(bin, "dev.exe")).ShouldBeTrue();
        File.Exists(Path.Combine(bin, "loose.txt")).ShouldBeFalse();
        File.Exists(Path.Combine(bin, "tracked.txt")).ShouldBeTrue();
        Directory.Exists(looseDir).ShouldBeFalse();
        Directory.Exists(trackedDir).ShouldBeTrue();
        Directory.Exists(Path.Combine(bin, "linked-dir")).ShouldBeTrue();
        File.Exists(Path.Combine(bin, "linked-file")).ShouldBeTrue();
        File.Exists(sentinelFile).ShouldBeTrue();
        testTerminal.ErrorOutput.ShouldContain("reparse point");
        testTerminal.ErrorOutput.ShouldContain("git-tracked file");
        testTerminal.ErrorOutput.ShouldContain("contains git-tracked files");
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        if (Directory.Exists(tempRoot))
        {
          Directory.Delete(tempRoot, recursive: true);
        }

        if (Directory.Exists(sentinel))
        {
          Directory.Delete(sentinel, recursive: true);
        }
      }
    }

    public static async Task CleanLocalFeedAsync_ShouldDeleteNupkgsAndSkipTrackedAndReparse()
    {
      string tempRoot = Path.Combine(AppContext.BaseDirectory, "temp-fixtures", Guid.NewGuid().ToString("N"));
      string outside = Path.Combine(AppContext.BaseDirectory, "temp-fixtures", $"outside-{Guid.NewGuid():N}");
      string originalDir = Directory.GetCurrentDirectory();
      try
      {
        Directory.CreateDirectory(tempRoot);
        CommandOutput initCommandOutput = await Shell.Builder("git")
          .WithArguments("-C", tempRoot, "init")
          .WithNoValidation()
          .CaptureAsync();
        initCommandOutput.Success.ShouldBeTrue();

        string feed = Path.Combine(tempRoot, "artifacts", "packages");
        string packageDir = Path.Combine(feed, "timewarp.amuru");
        Directory.CreateDirectory(packageDir);
        string looseNupkg = Path.Combine(feed, "TimeWarp.Amuru.1.0.0.nupkg");
        string toolsNupkg = Path.Combine(feed, "TimeWarp.Amuru.Tools.1.0.0-beta.2.nupkg");
        string trackedNupkg = Path.Combine(feed, "TimeWarp.Amuru.Tracked.1.0.0.nupkg");
        await File.WriteAllTextAsync(looseNupkg, "loose");
        await File.WriteAllTextAsync(toolsNupkg, "tools");
        await File.WriteAllTextAsync(trackedNupkg, "tracked");
        await File.WriteAllTextAsync(Path.Combine(packageDir, "placeholder.txt"), "dir");

        Directory.CreateDirectory(outside);
        string outsideFile = Path.Combine(outside, "keep.txt");
        string outsideNupkg = Path.Combine(outside, "TimeWarp.Amuru.Outside.1.0.0.nupkg");
        string outsidePackageDir = Path.Combine(outside, "timewarp.amuru");
        Directory.CreateDirectory(outsidePackageDir);
        await File.WriteAllTextAsync(outsideFile, "keep");
        await File.WriteAllTextAsync(outsideNupkg, "keep");
        await File.WriteAllTextAsync(Path.Combine(outsidePackageDir, "keep.txt"), "keep");
        string linkNupkg = Path.Combine(feed, "TimeWarp.Amuru.Link.1.0.0.nupkg");
        File.CreateSymbolicLink(linkNupkg, outsideFile);
        File.CreateSymbolicLink(Path.Combine(feed, "linked-tree"), outside);

        CommandOutput addCommandOutput = await Shell.Builder("git")
          .WithArguments("-C", tempRoot, "add", "--", "artifacts/packages/TimeWarp.Amuru.Tracked.1.0.0.nupkg")
          .WithNoValidation()
          .CaptureAsync();
        addCommandOutput.Success.ShouldBeTrue();

        Directory.SetCurrentDirectory(tempRoot);
        using TestTerminal testTerminal = new();
        DevCli.LocalFeedCleaner localFeedCleaner = new(testTerminal);
        int removed = await localFeedCleaner.CleanAsync(CancellationToken.None);

        removed.ShouldBe(3);
        File.Exists(looseNupkg).ShouldBeFalse();
        File.Exists(toolsNupkg).ShouldBeFalse();
        File.Exists(trackedNupkg).ShouldBeTrue();
        Directory.Exists(packageDir).ShouldBeFalse();
        File.Exists(linkNupkg).ShouldBeTrue();
        File.Exists(outsideFile).ShouldBeTrue();
        File.Exists(outsideNupkg).ShouldBeTrue();
        Directory.Exists(outsidePackageDir).ShouldBeTrue();
        Directory.Exists(Path.Combine(feed, "linked-tree")).ShouldBeTrue();
        testTerminal.ErrorOutput.ShouldContain("git-tracked file");
        testTerminal.ErrorOutput.ShouldContain("reparse point");
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
        if (Directory.Exists(tempRoot))
        {
          Directory.Delete(tempRoot, recursive: true);
        }

        if (Directory.Exists(outside))
        {
          Directory.Delete(outside, recursive: true);
        }
      }
    }
  }
}
