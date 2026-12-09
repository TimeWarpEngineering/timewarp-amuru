#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Git.GetDefaultBranchAsync() - validates default branch detection
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: Git (the static class providing git operations)
// Action: GetDefaultBranch (the method being tested)
// Tests verify detection via symbolic-ref, fallback to show-ref, and error handling
// - RealRepository_Should_DetectAsPrerequisiteForUpdate: Note: We don't actually run
//   UpdateDefaultBranchAsync in tests as it modifies repository state. The detection step verifies the core
//   functionality works. In a real scenario, UpdateDefaultBranchAsync would use the detected branch.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Git_
{
  [TestTag("Git")]
  public class GetDefaultBranch_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<GetDefaultBranch_Given_>();

    public static async Task RealRepository_Should_DetectDefaultBranch()
    {
      GitDefaultBranchResult gitDefaultBranchResult = await Git.GetDefaultBranchAsync();

      gitDefaultBranchResult.Success.ShouldBeTrue("Should detect default branch in a valid git repository");
      gitDefaultBranchResult.BranchName.ShouldNotBeNullOrWhiteSpace("Branch name should not be empty");
      gitDefaultBranchResult.ErrorMessage.ShouldBeNull("Should not have an error message on success");

      string[] expectedBranches = ["main", "master", "dev"];
      expectedBranches.ShouldContain(gitDefaultBranchResult.BranchName, $"Branch '{gitDefaultBranchResult.BranchName}' should be a common default branch name");

      await Task.CompletedTask;
    }

    public static async Task MockedSymbolicRef_Should_ReturnConfiguredBranch()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "symbolic-ref", "refs/remotes/origin/HEAD", "--short")
          .Returns("origin/main");

        GitDefaultBranchResult gitDefaultBranchResult = await Git.GetDefaultBranchAsync();

        gitDefaultBranchResult.Success.ShouldBeTrue();
        gitDefaultBranchResult.BranchName.ShouldBe("main");
        CommandMock.VerifyCalled("git", "symbolic-ref", "refs/remotes/origin/HEAD", "--short");
      }

      await Task.CompletedTask;
    }

    public static async Task SymbolicRefFailure_Should_FallbackToShowRef()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "symbolic-ref", "refs/remotes/origin/HEAD", "--short")
          .ReturnsError("fatal: ref refs/remotes/origin/HEAD is not a symbolic ref", 128);

        CommandMock.Setup("git", "show-ref", "--verify", "--quiet", "refs/remotes/origin/main")
          .Returns("");

        GitDefaultBranchResult gitDefaultBranchResult = await Git.GetDefaultBranchAsync();

        gitDefaultBranchResult.Success.ShouldBeTrue();
        gitDefaultBranchResult.BranchName.ShouldBe("main");
      }

      await Task.CompletedTask;
    }

    public static async Task MainNotFound_Should_CheckMaster()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "symbolic-ref", "refs/remotes/origin/HEAD", "--short")
          .ReturnsError("fatal: ref refs/remotes/origin/HEAD is not a symbolic ref", 128);

        CommandMock.Setup("git", "show-ref", "--verify", "--quiet", "refs/remotes/origin/main")
          .ReturnsError("", 1);

        CommandMock.Setup("git", "show-ref", "--verify", "--quiet", "refs/remotes/origin/master")
          .Returns("");

        GitDefaultBranchResult gitDefaultBranchResult = await Git.GetDefaultBranchAsync();

        gitDefaultBranchResult.Success.ShouldBeTrue();
        gitDefaultBranchResult.BranchName.ShouldBe("master");
      }

      await Task.CompletedTask;
    }

    public static async Task SymbolicRefWithOriginInsideBranchName_Should_StripOnlyLeadingPrefix()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "symbolic-ref", "refs/remotes/origin/HEAD", "--short")
          .Returns("origin/feature/origin/topic");

        GitDefaultBranchResult gitDefaultBranchResult = await Git.GetDefaultBranchAsync();

        gitDefaultBranchResult.Success.ShouldBeTrue();
        gitDefaultBranchResult.BranchName.ShouldBe("feature/origin/topic");
      }

      await Task.CompletedTask;
    }

    public static async Task NoBranchFound_Should_ReturnError()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "symbolic-ref", "refs/remotes/origin/HEAD", "--short")
          .ReturnsError("fatal: ref refs/remotes/origin/HEAD is not a symbolic ref", 128);

        CommandMock.Setup("git", "show-ref", "--verify", "--quiet", "refs/remotes/origin/main")
          .ReturnsError("", 1);

        CommandMock.Setup("git", "show-ref", "--verify", "--quiet", "refs/remotes/origin/master")
          .ReturnsError("", 1);

        CommandMock.Setup("git", "show-ref", "--verify", "--quiet", "refs/remotes/origin/dev")
          .ReturnsError("", 1);

        GitDefaultBranchResult gitDefaultBranchResult = await Git.GetDefaultBranchAsync();

        gitDefaultBranchResult.Success.ShouldBeFalse();
        gitDefaultBranchResult.BranchName.ShouldBeNull();
        gitDefaultBranchResult.ErrorMessage.ShouldNotBeNullOrWhiteSpace();
      }

      await Task.CompletedTask;
    }

    public static async Task RealRepository_Should_DetectAsPrerequisiteForUpdate()
    {
      GitDefaultBranchResult gitDefaultBranchResult = await Git.GetDefaultBranchAsync();
      gitDefaultBranchResult.Success.ShouldBeTrue("Should detect default branch before attempting update");

      gitDefaultBranchResult.BranchName.ShouldNotBeNullOrWhiteSpace();

      await Task.CompletedTask;
    }
  }
}
