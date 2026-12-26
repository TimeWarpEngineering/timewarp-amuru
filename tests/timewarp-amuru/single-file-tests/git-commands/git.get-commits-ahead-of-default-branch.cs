#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Git.GetCommitsAheadOfDefaultBranchAsync() - validates commit counting ahead of default branch
#endregion

#region Design
// The clone fetches a new base commit without advancing local master. Only the feature
// commit should count, both before and after deleting local master.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Git_
{
  [TestTag("Git")]
  public class GetCommitsAheadOfDefaultBranch_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<GetCommitsAheadOfDefaultBranch_Given_>();

    public static async Task StaleOrMissingLocalDefault_Should_CountOnlyFeatureCommits()
    {
      string origin = await GitRepositoryFixture.CreateRepositoryAsync("ahead-origin");
      string? clone = null;
      try
      {
        await GitRepositoryFixture.CommitFileAsync(origin, "a.txt", "a", "A");
        clone = await GitRepositoryFixture.CloneAsync(origin, "ahead-clone");
        await GitRepositoryFixture.CommitFileAsync(origin, "b.txt", "b", "B");
        await GitRepositoryFixture.GitAsync(clone, "fetch", "origin");
        await GitRepositoryFixture.GitAsync(clone, "checkout", "-b", "feature", "origin/master");
        await GitRepositoryFixture.CommitFileAsync(clone, "feature.txt", "feature", "Feature");

        GitCommitCountResult staleGitCommitCountResult = await Git.GetCommitsAheadOfDefaultBranchAsync(clone);
        staleGitCommitCountResult.Success.ShouldBeTrue(staleGitCommitCountResult.ErrorMessage);
        staleGitCommitCountResult.Count.ShouldBe(1);

        await GitRepositoryFixture.GitAsync(clone, "branch", "-d", "master");
        GitCommitCountResult missingGitCommitCountResult = await Git.GetCommitsAheadOfDefaultBranchAsync(clone);
        missingGitCommitCountResult.Success.ShouldBeTrue(missingGitCommitCountResult.ErrorMessage);
        missingGitCommitCountResult.Count.ShouldBe(1);
      }
      finally
      {
        GitRepositoryFixture.Delete(clone);
        GitRepositoryFixture.Delete(origin);
      }
    }

    public static async Task MockedCommands_Should_ReturnCorrectCount()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "symbolic-ref", "refs/remotes/origin/HEAD", "--short")
          .Returns("origin/main");

        CommandMock.Setup("git", "rev-list", "--count", "origin/main..HEAD")
          .Returns("5");

        GitCommitCountResult gitCommitCountResult = await Git.GetCommitsAheadOfDefaultBranchAsync();

        gitCommitCountResult.Success.ShouldBeTrue();
        gitCommitCountResult.Count.ShouldBe(5);
        CommandMock.VerifyCalled("git", "rev-list", "--count", "origin/main..HEAD");
      }

      await Task.CompletedTask;
    }
  }
}
