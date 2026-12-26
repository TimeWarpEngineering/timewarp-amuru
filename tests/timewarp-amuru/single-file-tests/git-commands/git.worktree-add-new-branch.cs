#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Git.WorktreeAddNewBranchAsync() - validates adding worktrees with new branches
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: Git (the static class providing git operations)
// Action: WorktreeAddNewBranch (the method being tested)
// CommandMock checks arguments and failures. A local remote-tracking ref exercises Git’s tracking rules.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Git_
{
  [TestTag("Git")]
  public class WorktreeAddNewBranch_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<WorktreeAddNewBranch_Given_>();

    public static async Task NewBranch_Should_CreateWorktreeWithBranch()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "worktree", "add", "-b", "new-feature", "/path/to/worktree")
          .Returns("");

        GitWorktreeAddResult gitWorktreeAddResult = await Git.WorktreeAddNewBranchAsync("/path/to/repo.git", "/path/to/worktree", "new-feature");

        gitWorktreeAddResult.Success.ShouldBeTrue();
        gitWorktreeAddResult.WorktreePath.ShouldBe("/path/to/worktree");
        gitWorktreeAddResult.ErrorMessage.ShouldBeNull();
      }

      await Task.CompletedTask;
    }

    public static async Task RemoteStartPoint_Should_TrackOnlyByDefault()
    {
      string repository = await GitRepositoryFixture.CreateRepositoryAsync("worktree-tracking");
      try
      {
        await GitRepositoryFixture.CommitFileAsync(repository, "a.txt", "a", "Initial commit");
        await GitRepositoryFixture.GitAsync(repository, "remote", "add", "origin", repository);
        await GitRepositoryFixture.GitAsync(repository, "update-ref", "refs/remotes/origin/main", "HEAD");
        await GitRepositoryFixture.GitAsync(repository, "config", "branch.autoSetupMerge", "true");

        GitWorktreeAddResult untrackedGitWorktreeAddResult = await Git.WorktreeAddNewBranchAsync(
          repository, Path.Combine(repository, "untracked"), "untracked", "origin/main", noTrack: true);
        untrackedGitWorktreeAddResult.Success.ShouldBeTrue(untrackedGitWorktreeAddResult.ErrorMessage);
        GitWorktreeAddResult trackedGitWorktreeAddResult = await Git.WorktreeAddNewBranchAsync(
          repository, Path.Combine(repository, "tracked"), "tracked", "origin/main");
        trackedGitWorktreeAddResult.Success.ShouldBeTrue(trackedGitWorktreeAddResult.ErrorMessage);

        string merge = await GitRepositoryFixture.GitAsync(repository, "config", "--local", "--get", "branch.tracked.merge");
        merge.Trim().ShouldBe("refs/heads/main");
        CommandOutput missingCommandOutput = await Shell.Builder("git")
          .WithArguments("config", "--local", "--get", "branch.untracked.merge")
          .WithWorkingDirectory(repository)
          .WithNoValidation()
          .CaptureAsync();
        missingCommandOutput.ExitCode.ShouldBe(1);
      }
      finally
      {
        GitRepositoryFixture.Delete(repository);
      }
    }

    public static async Task Error_Should_ReturnFailure()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "worktree", "add", "-b", "new-feature", "/path/to/worktree")
          .ReturnsError("fatal: failed to create worktree", 128);

        GitWorktreeAddResult gitWorktreeAddResult = await Git.WorktreeAddNewBranchAsync("/path/to/repo.git", "/path/to/worktree", "new-feature");

        gitWorktreeAddResult.Success.ShouldBeFalse();
        gitWorktreeAddResult.WorktreePath.ShouldBeNull();
        gitWorktreeAddResult.ErrorMessage.ShouldNotBeNullOrWhiteSpace();
      }

      await Task.CompletedTask;
    }

    public static async Task StartPoint_Should_CreateWorktreeFromSpecifiedRef()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "worktree", "add", "-b", "new-feature", "/path/to/worktree", "origin/develop")
          .Returns("");

        GitWorktreeAddResult gitWorktreeAddResult = await Git.WorktreeAddNewBranchAsync("/path/to/repo.git", "/path/to/worktree", "new-feature", startPoint: "origin/develop");

        gitWorktreeAddResult.Success.ShouldBeTrue();
        gitWorktreeAddResult.WorktreePath.ShouldBe("/path/to/worktree");
        gitWorktreeAddResult.ErrorMessage.ShouldBeNull();
      }

      await Task.CompletedTask;
    }

    public static async Task StartPoint_WithCommitSha_Should_CreateWorktreeFromCommit()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "worktree", "add", "-b", "hotfix-123", "/path/to/worktree", "abc1234")
          .Returns("");

        GitWorktreeAddResult gitWorktreeAddResult = await Git.WorktreeAddNewBranchAsync("/path/to/repo.git", "/path/to/worktree", "hotfix-123", "abc1234", CancellationToken.None);

        gitWorktreeAddResult.Success.ShouldBeTrue();
        gitWorktreeAddResult.WorktreePath.ShouldBe("/path/to/worktree");
        gitWorktreeAddResult.ErrorMessage.ShouldBeNull();
      }

      await Task.CompletedTask;
    }
  }
}
