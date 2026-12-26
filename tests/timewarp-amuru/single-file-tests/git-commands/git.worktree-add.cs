#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Git.WorktreeAddAsync() - validates adding worktrees for existing branches
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: Git (the static class providing git operations)
// Action: WorktreeAdd (the method being tested)
// Tests verify successful worktree creation and error handling using CommandMock
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Git_
{
  [TestTag("Git")]
  public class WorktreeAdd_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<WorktreeAdd_Given_>();

    public static async Task ExistingBranch_Should_AddWorktreeSuccessfully()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "worktree", "add", "/path/to/worktree", "feature-branch")
          .Returns("");

        GitWorktreeAddResult gitWorktreeAddResult = await Git.WorktreeAddAsync("/path/to/repo.git", "/path/to/worktree", "feature-branch");

        gitWorktreeAddResult.Success.ShouldBeTrue();
        gitWorktreeAddResult.WorktreePath.ShouldBe("/path/to/worktree");
        gitWorktreeAddResult.ErrorMessage.ShouldBeNull();
      }

      await Task.CompletedTask;
    }

    public static async Task EmptyStderr_Should_ReturnStdoutOnFailure()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "worktree", "add", "/path/to/worktree", "feature-branch")
          .Returns("fatal: invalid reference: feature-branch", exitCode: 128);

        GitWorktreeAddResult gitWorktreeAddResult = await Git.WorktreeAddAsync("/path/to/repo.git", "/path/to/worktree", "feature-branch");

        gitWorktreeAddResult.Success.ShouldBeFalse();
        gitWorktreeAddResult.WorktreePath.ShouldBeNull();
        gitWorktreeAddResult.ErrorMessage.ShouldBe("fatal: invalid reference: feature-branch");
      }

      await Task.CompletedTask;
    }
  }
}
