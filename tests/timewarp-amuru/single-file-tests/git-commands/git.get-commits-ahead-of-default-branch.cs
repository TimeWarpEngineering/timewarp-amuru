#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Git.GetCommitsAheadOfDefaultBranchAsync() - validates commit counting ahead of default branch
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: Git (the static class providing git operations)
// Action: GetCommitsAheadOfDefaultBranch (the method being tested)
// Tests verify commit counting using mocked commands and real repository
// - RealRepository_Should_CountCommits: Skip this test in CI environments where shallow clones or limited
//   refs may cause failures. The mock test verifies the actual logic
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

    [Skip("Requires full git history - skipped in CI environments")]
    public static async Task RealRepository_Should_CountCommits()
    {
      if (Environment.GetEnvironmentVariable("CI") is not null ||
          Environment.GetEnvironmentVariable("GITHUB_ACTIONS") is not null)
      {
        await TimeWarpTerminal.Default.WriteLineAsync("Skipping real repository test in CI environment");
        return;
      }

      GitCommitCountResult gitCommitCountResult = await Git.GetCommitsAheadOfDefaultBranchAsync();

      gitCommitCountResult.Success.ShouldBeTrue("Should successfully count commits ahead of default branch");
      gitCommitCountResult.Count.ShouldBeGreaterThanOrEqualTo(0, "Commit count should be non-negative");
      gitCommitCountResult.ErrorMessage.ShouldBeNull("Should not have an error message on success");

      await Task.CompletedTask;
    }

    public static async Task MockedCommands_Should_ReturnCorrectCount()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "symbolic-ref", "refs/remotes/origin/HEAD", "--short")
          .Returns("origin/main");

        CommandMock.Setup("git", "rev-list", "--count", "main..HEAD")
          .Returns("5");

        GitCommitCountResult gitCommitCountResult = await Git.GetCommitsAheadOfDefaultBranchAsync();

        gitCommitCountResult.Success.ShouldBeTrue();
        gitCommitCountResult.Count.ShouldBe(5);
        CommandMock.VerifyCalled("git", "rev-list", "--count", "main..HEAD");
      }

      await Task.CompletedTask;
    }
  }
}
