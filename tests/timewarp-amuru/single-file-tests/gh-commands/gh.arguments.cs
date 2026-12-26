#!/usr/bin/env -S dotnet --

#region Purpose
// Argument lists for every Gh builder (task 152). No gh process runs.
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// Asserts ToArguments(), the list Build() hands to Shell.Run. ToCommandString is not used: a
// CliConfiguration override of "gh" elsewhere in the aggregate run would change the executable.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Gh_
{
  [TestTag("GhCommands")]
  public class Arguments_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Arguments_Given_>();

    public static async Task RunList_Should_EmitFiltersThenSharedFlags()
    {
      Gh.Run().List()
        .WithWorkflow("workflow.yml")
        .WithBranch("master")
        .WithStatus("success")
        .WithEvent("push")
        .WithCommit("abc123")
        .WithRepo("TimeWarpEngineering/timewarp-amuru")
        .WithJson("databaseId", "event")
        .WithJson(["event", "headSha"], ".[0].databaseId")
        .WithLimit(5)
        .ToArguments()
        .ShouldBe(
        [
          "run", "list",
          "--workflow", "workflow.yml",
          "--branch", "master",
          "--status", "success",
          "--event", "push",
          "--commit", "abc123",
          "--repo", "TimeWarpEngineering/timewarp-amuru",
          "--json", "databaseId,event,headSha",
          "--jq", ".[0].databaseId",
          "--limit", "5",
        ]);

      await Task.CompletedTask;
    }

    public static async Task RunListWithNothingSet_Should_BeTheCommandWordsOnly()
    {
      Gh.Run().List().ToArguments().ShouldBe(["run", "list"]);
      await Task.CompletedTask;
    }

    public static async Task RunDownload_Should_PutRunIdFirst()
    {
      Gh.Run().Download(123456789L)
        .WithName("Packages-3.0.0")
        .WithName("Logs")
        .WithDirectory("artifacts/packages")
        .WithRepo("o/r")
        .ToArguments()
        .ShouldBe(
        [
          "run", "download", "123456789",
          "--name", "Packages-3.0.0",
          "--name", "Logs",
          "--dir", "artifacts/packages",
          "--repo", "o/r",
        ]);

      Gh.Run().Download().ToArguments().ShouldBe(["run", "download"]);
      await Task.CompletedTask;
    }

    public static async Task Api_Should_EmitEndpointMethodFieldsAndFlags()
    {
      Gh.Api("repos/{owner}/{repo}/dispatches")
        .WithMethod("POST")
        .WithRawField("event_type", "rebuild")
        .WithInput("body.json")
        .WithPaginate()
        .WithJq(".id")
        .ToArguments()
        .ShouldBe(
        [
          "api", "repos/{owner}/{repo}/dispatches",
          "--method", "POST",
          "-f", "event_type=rebuild",
          "--input", "body.json",
          "--paginate",
          "--jq", ".id",
        ]);

      await Task.CompletedTask;
    }

    public static async Task ApiWithBlankEndpoint_Should_Throw()
    {
      Should.Throw<ArgumentException>(() => Gh.Api(" "));
      await Task.CompletedTask;
    }

    public static async Task AuthToken_Should_EmitCommandWords()
    {
      Gh.Auth().Token().ToArguments().ShouldBe(["auth", "token"]);

      await Task.CompletedTask;
    }

    public static async Task AuthStatus_Should_AppendExtraFlags()
    {
      Gh.Auth().Status()
        .WithArgument("--active")
        .ToArguments()
        .ShouldBe(["auth", "status", "--active"]);

      await Task.CompletedTask;
    }

    public static async Task IssueList_Should_EmitFiltersAndListFlags()
    {
      Gh.Issue().List()
        .WithLabel("bug")
        .WithLabel("p1")
        .WithRepo("o/r")
        .WithJson("number", "title")
        .WithLimit(50)
        .ToArguments()
        .ShouldBe(
        [
          "issue", "list",
          "--label", "bug",
          "--label", "p1",
          "--repo", "o/r",
          "--json", "number,title",
          "--limit", "50",
        ]);

      await Task.CompletedTask;
    }

    public static async Task IssueCreate_Should_EmitTitleBodyAndLists()
    {
      Gh.Issue().Create()
        .WithTitle("Flaky test")
        .WithBody("Seen twice")
        .WithLabel("bug")
        .WithRepo("o/r")
        .ToArguments()
        .ShouldBe(
        [
          "issue", "create",
          "--title", "Flaky test",
          "--body", "Seen twice",
          "--label", "bug",
          "--repo", "o/r",
        ]);

      await Task.CompletedTask;
    }

    public static async Task BlankSelectors_Should_ThrowAndEmptyText_Should_PassThrough()
    {
      Should.Throw<ArgumentException>(() => Gh.Pr().View(""));
      Should.Throw<ArgumentException>(() => Gh.Pr().Merge(" "));
      Should.Throw<ArgumentException>(() => Gh.Pr().Create().WithHead(""));
      Should.Throw<ArgumentException>(() => Gh.Pr().Create().WithBase(" "));
      Should.Throw<ArgumentException>(() => Gh.Run().List().WithCommit(""));
      Should.Throw<ArgumentException>(() => Gh.Run().List().WithBranch(" "));
      Should.Throw<ArgumentException>(() => Gh.Run().List().WithRepo(""));
      Should.Throw<ArgumentException>(() => Gh.Run().List().WithJson([], ".id"));
      Gh.Pr().Create().WithTitle("").WithBody("").ToArguments().ShouldBe(["pr", "create", "--title", "", "--body", ""]);
      Gh.Pr().View("feature").ToArguments().ShouldBe(["pr", "view", "feature"]);

      await Task.CompletedTask;
    }

    public static async Task PrView_Should_EmitSelectorAndJson()
    {
      Gh.Pr().View(42)
        .WithRepo("o/r")
        .WithJson(["state", "mergeStateStatus"], ".state")
        .ToArguments()
        .ShouldBe(["pr", "view", "42", "--repo", "o/r", "--json", "state,mergeStateStatus", "--jq", ".state"]);

      Gh.Pr().View().ToArguments().ShouldBe(["pr", "view"]);
      await Task.CompletedTask;
    }

    public static async Task PrCreate_Should_EmitAllModeledFlags()
    {
      Gh.Pr().Create()
        .WithTitle("feat: gh builder")
        .WithBody("Body")
        .WithBase("master")
        .WithHead("task/152")
        .WithRepo("o/r")
        .ToArguments()
        .ShouldBe(
        [
          "pr", "create",
          "--title", "feat: gh builder",
          "--body", "Body",
          "--base", "master",
          "--head", "task/152",
          "--repo", "o/r",
        ]);

      await Task.CompletedTask;
    }

    public static async Task PrMerge_Should_EmitMergeOptions()
    {
      Gh.Pr().Merge(42)
        .WithMergeCommit()
        .WithAuto()
        .WithRepo("o/r")
        .ToArguments()
        .ShouldBe(
        [
          "pr", "merge", "42",
          "--merge",
          "--auto",
          "--repo", "o/r",
        ]);

      await Task.CompletedTask;
    }

    public static async Task ReleaseCreate_Should_PutTagFirst()
    {
      Gh.Release().Create("v3.0.0")
        .WithTitle("3.0.0")
        .WithGenerateNotes()
        .WithPrerelease()
        .WithVerifyTag()
        .WithRepo("o/r")
        .ToArguments()
        .ShouldBe(
        [
          "release", "create", "v3.0.0",
          "--title", "3.0.0",
          "--generate-notes",
          "--prerelease",
          "--verify-tag",
          "--repo", "o/r",
        ]);

      await Task.CompletedTask;
    }

    public static async Task WithArgument_Should_AppendAfterModeledArguments()
    {
      Gh.Run().List()
        .WithArgument("--all")
        .WithLimit(1)
        .WithArguments("--created", ">2026-11-01")
        .ToArguments()
        .ShouldBe(["run", "list", "--limit", "1", "--all", "--created", ">2026-11-01"]);

      await Task.CompletedTask;
    }

    public static async Task WithLimitOfZero_Should_Throw()
    {
      Should.Throw<ArgumentOutOfRangeException>(() => Gh.Issue().List().WithLimit(0));
      await Task.CompletedTask;
    }

    public static async Task Command_Should_BeTheCommandWords()
    {
      Gh.Run().List().Command.ShouldBe("run list");
      Gh.Api("user").Command.ShouldBe("api");
      Gh.Auth().Token().Command.ShouldBe("auth token");
      Gh.Release().Create("v1").Command.ShouldBe("release create");
      await Task.CompletedTask;
    }
  }
}
