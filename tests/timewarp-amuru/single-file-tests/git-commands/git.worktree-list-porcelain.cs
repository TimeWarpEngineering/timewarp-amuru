#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Git.WorktreeListPorcelainAsync() - validates worktree list in porcelain format
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: Git (the static class providing git operations)
// Action: WorktreeListPorcelain (the method being tested)
// Tests verify porcelain output retrieval using CommandMock
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Git_
{
  [TestTag("Git")]
  public class WorktreeListPorcelain_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<WorktreeListPorcelain_Given_>();

    public static async Task ValidRepo_Should_ReturnParsedEntries()
    {
      using (CommandMock.Enable())
      {
        string porcelainOutput = @"worktree /home/user/project
HEAD abcd1234
branch refs/heads/main

worktree /home/user/project-feature
HEAD efgh5678
detached

worktree /home/user/bare.git
bare

";

        CommandMock.Setup("git", "worktree", "list", "--porcelain")
          .Returns(porcelainOutput);

        GitWorktreeListResult gitWorktreeListResult = await Git.WorktreeListPorcelainAsync("/path/to/repo.git");

        gitWorktreeListResult.Success.ShouldBeTrue();
        gitWorktreeListResult.ErrorMessage.ShouldBeNull();
        gitWorktreeListResult.Entries.Count.ShouldBe(3);
        gitWorktreeListResult.Entries[0].ShouldBe(new WorktreeEntry("/home/user/project", "abcd1234", "refs/heads/main", false));
        gitWorktreeListResult.Entries[1].ShouldBe(new WorktreeEntry("/home/user/project-feature", "efgh5678", null, false));
        gitWorktreeListResult.Entries[2].ShouldBe(new WorktreeEntry("/home/user/bare.git", null, null, true));
      }

      await Task.CompletedTask;
    }

    public static async Task EmptyList_Should_Succeed()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "worktree", "list", "--porcelain").Returns("");
        GitWorktreeListResult gitWorktreeListResult = await Git.WorktreeListPorcelainAsync("/path/to/repo.git");

        gitWorktreeListResult.Success.ShouldBeTrue();
        gitWorktreeListResult.Entries.ShouldBeEmpty();
      }
    }

    public static async Task GitFailure_Should_ReturnErrorInsteadOfSuccess()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "worktree", "list", "--porcelain")
          .ReturnsError("fatal: not a git repository", 128);

        GitWorktreeListResult gitWorktreeListResult = await Git.WorktreeListPorcelainAsync("/path/to/repo.git");

        gitWorktreeListResult.Success.ShouldBeFalse();
        gitWorktreeListResult.Entries.ShouldBeEmpty();
        gitWorktreeListResult.ErrorMessage.ShouldNotBeNull();
        gitWorktreeListResult.ErrorMessage!.ShouldContain("not a git repository");
      }

      await Task.CompletedTask;
    }
  }
}
