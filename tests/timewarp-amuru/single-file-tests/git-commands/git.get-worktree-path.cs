#!/usr/bin/env -S dotnet --

#region Purpose
// Real-execution tests for Git.GetWorktreePathAsync.
#endregion

#region Design
// The repository path is passed explicitly so the test does not depend on process CWD.
// A missing branch returns null. The path of a linked worktree matches the directory git created.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Git_
{
  [TestTag("Git")]
  public class GetWorktreePath_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<GetWorktreePath_Given_>();

    public static async Task CheckedOutBranch_Should_ReturnWorktreeDirectory()
    {
      string repository = await GitRepositoryFixture.CreateRepositoryAsync("worktree-path");
      string worktree = Path.Combine(Path.GetTempPath(), "amuru-git-wt-" + Guid.NewGuid().ToString("N"));
      try
      {
        await GitRepositoryFixture.CommitFileAsync(repository, "a.txt", "a", "A");
        await GitRepositoryFixture.GitAsync(repository, "branch", "feature");
        await GitRepositoryFixture.GitAsync(repository, "worktree", "add", worktree, "feature");

        GitWorktreePathResult gitWorktreePathResult = await Git.GetWorktreePathAsync("feature", repository);

        gitWorktreePathResult.Success.ShouldBeTrue();
        Path.GetFullPath(gitWorktreePathResult.Path!).ShouldBe(Path.GetFullPath(worktree));
      }
      finally
      {
        GitRepositoryFixture.Delete(worktree);
        GitRepositoryFixture.Delete(repository);
      }
    }

    public static async Task MissingBranch_Should_ReturnNull()
    {
      string repository = await GitRepositoryFixture.CreateRepositoryAsync("worktree-path-missing");
      try
      {
        await GitRepositoryFixture.CommitFileAsync(repository, "a.txt", "a", "A");

        GitWorktreePathResult gitWorktreePathResult = await Git.GetWorktreePathAsync("does-not-exist", repository);

        gitWorktreePathResult.Success.ShouldBeTrue();
        gitWorktreePathResult.Path.ShouldBeNull();
      }
      finally
      {
        GitRepositoryFixture.Delete(repository);
      }
    }

    public static async Task FailedList_Should_StopBranchUpdateAndPreserveError()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "worktree", "list", "--porcelain")
          .ReturnsError("fatal: cannot list worktrees", 128);

        GitBranchUpdateResult gitBranchUpdateResult = await Git.UpdateBranchAsync("feature");

        gitBranchUpdateResult.Success.ShouldBeFalse();
        gitBranchUpdateResult.ErrorMessage.ShouldBe("fatal: cannot list worktrees");
      }
    }
  }
}
