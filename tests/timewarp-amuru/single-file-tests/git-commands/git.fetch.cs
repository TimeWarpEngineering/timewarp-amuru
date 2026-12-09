#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Git.FetchAsync() - validates fetching from remote repositories
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: Git (the static class providing git operations)
// Action: Fetch (the method being tested)
// Tests verify fetching from default and custom remotes, and error handling using CommandMock
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Git_
{
  [TestTag("Git")]
  public class Fetch_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Fetch_Given_>();

    public static async Task DefaultRemote_Should_FetchFromOrigin()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "fetch", "origin")
          .Returns("");

        GitFetchResult gitFetchResult = await Git.FetchAsync("/path/to/repo.git");

        gitFetchResult.Success.ShouldBeTrue();
        gitFetchResult.ErrorMessage.ShouldBeNull();
      }

      await Task.CompletedTask;
    }

    public static async Task CustomRemote_Should_FetchFromSpecifiedRemote()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "fetch", "upstream")
          .Returns("");

        GitFetchResult gitFetchResult = await Git.FetchAsync("/path/to/repo.git", "upstream");

        gitFetchResult.Success.ShouldBeTrue();
        gitFetchResult.ErrorMessage.ShouldBeNull();
      }

      await Task.CompletedTask;
    }

    public static async Task Error_Should_ReturnFalse()
    {
      using (CommandMock.Enable())
      {
        CommandMock.Setup("git", "fetch", "origin")
          .ReturnsError("fatal: not a git repository", 128);

        GitFetchResult gitFetchResult = await Git.FetchAsync("/path/to/repo.git");

        gitFetchResult.Success.ShouldBeFalse();
        gitFetchResult.ErrorMessage.ShouldNotBeNull();
        gitFetchResult.ErrorMessage!.ShouldContain("not a git repository");
      }

      await Task.CompletedTask;
    }
  }
}
