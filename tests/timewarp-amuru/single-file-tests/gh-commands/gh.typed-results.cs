#!/usr/bin/env -S dotnet --

#region Purpose
// Typed results for gh run list, gh pr view, and gh auth status (task 152). gh runs under
// CommandMock with recorded JSON shapes; no GitHub call.
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// The mock setups spell out the exact argument list, so a test also proves the typed method
// replaced earlier --json fields and --jq with the record's JsonFields.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Gh_
{
  [TestTag("GhCommands")]
  public class TypedResults_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TypedResults_Given_>();

    private const string RunsJson =
      """
      [{"attempt":1,"conclusion":"success","createdAt":"2026-11-18T10:00:00Z","databaseId":123456789,
        "displayTitle":"feat: gh builder","event":"push","headBranch":"master","headSha":"abc123","name":"CI",
        "number":42,"startedAt":"2026-11-18T10:00:05Z","status":"completed","updatedAt":"2026-11-18T10:05:00Z",
        "url":"https://github.com/o/r/actions/runs/123456789","workflowDatabaseId":987,"workflowName":"CI"},
       {"attempt":2,"conclusion":"","createdAt":"2026-11-18T11:00:00Z","databaseId":123456790,
        "displayTitle":"wip","event":"workflow_dispatch","headBranch":"task/152","headSha":"def456","name":"CI",
        "number":43,"startedAt":"2026-11-18T11:00:05Z","status":"in_progress","updatedAt":"2026-11-18T11:01:00Z",
        "url":"https://github.com/o/r/actions/runs/123456790","workflowDatabaseId":987,"workflowName":"CI","newField":1}]
      """;

    private const string PullRequestJson =
      """
      {"author":{"id":"MDQ","is_bot":false,"login":"octocat","name":"Mona"},"baseRefName":"master",
       "createdAt":"2026-11-18T10:00:00Z","headRefName":"task/152","headRefOid":"def456","isDraft":false,
       "mergeStateStatus":"CLEAN","mergeable":"MERGEABLE","mergedAt":null,"number":42,"reviewDecision":"",
       "state":"OPEN","title":"feat: gh builder","url":"https://github.com/o/r/pull/42"}
      """;

    private const string SignedInJson =
      """
      {"hosts":{"github.com":[
        {"state":"success","active":true,"host":"github.com","login":"octocat","tokenSource":"keyring","scopes":"repo","gitProtocol":"https"},
        {"state":"success","active":false,"host":"github.com","login":"other","tokenSource":"keyring","scopes":"repo","gitProtocol":"https"}]}}
      """;

    private const string FailedJson =
      """
      {"hosts":{"github.com":[{"state":"error","active":true,"host":"github.com","login":"octocat","tokenSource":"GH_TOKEN","error":"bad credentials"}]}}
      """;

    public static async Task ListRunsAsync_Should_ParseTheRuns()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "run", "list", "--workflow", "workflow.yml", "--repo", "o/r", "--json", string.Join(',', GhWorkflowRun.JsonFields), "--limit", "2")
        .Returns(RunsJson);

      GhRunListResult ghRunListResult = await Gh.Run().List()
        .WithWorkflow("workflow.yml")
        .WithRepo("o/r")
        .WithJson("name")
        .WithJq(".[].name")
        .WithLimit(2)
        .ListRunsAsync();

      ghRunListResult.Success.ShouldBeTrue();
      ghRunListResult.Runs.Count.ShouldBe(2);
      GhWorkflowRun firstGhWorkflowRun = ghRunListResult.Runs[0];
      firstGhWorkflowRun.DatabaseId.ShouldBe(123456789L);
      firstGhWorkflowRun.Number.ShouldBe(42);
      firstGhWorkflowRun.Attempt.ShouldBe(1);
      firstGhWorkflowRun.Conclusion.ShouldBe("success");
      firstGhWorkflowRun.Status.ShouldBe("completed");
      firstGhWorkflowRun.Event.ShouldBe("push");
      firstGhWorkflowRun.HeadBranch.ShouldBe("master");
      firstGhWorkflowRun.HeadSha.ShouldBe("abc123");
      firstGhWorkflowRun.WorkflowName.ShouldBe("CI");
      firstGhWorkflowRun.WorkflowDatabaseId.ShouldBe(987L);
      firstGhWorkflowRun.DisplayTitle.ShouldBe("feat: gh builder");
      firstGhWorkflowRun.Url.ShouldBe(new Uri("https://github.com/o/r/actions/runs/123456789"));
      firstGhWorkflowRun.CreatedAt.ShouldBe(new DateTimeOffset(2026, 11, 18, 10, 0, 0, TimeSpan.Zero));
      ghRunListResult.Runs[1].Conclusion.ShouldBe(string.Empty);
      ghRunListResult.Runs[1].Status.ShouldBe("in_progress");
    }

    public static async Task ListRunsAsyncOnFailure_Should_ReturnNoRuns()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "run", "list", "--json", string.Join(',', GhWorkflowRun.JsonFields))
        .ReturnsError("HTTP 404: Not Found", exitCode: 1);

      GhRunListResult ghRunListResult = await Gh.Run().List().ListRunsAsync();

      ghRunListResult.Success.ShouldBeFalse();
      ghRunListResult.Runs.ShouldBeEmpty();
      ghRunListResult.Output.Stderr.ShouldContain("404");
    }

    public static async Task ViewPullRequestAsync_Should_ParseThePullRequest()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "pr", "view", "42", "--repo", "o/r", "--json", string.Join(',', GhPullRequest.JsonFields))
        .Returns(PullRequestJson);

      GhPullRequestViewResult ghPullRequestViewResult = await Gh.Pr().View("42").WithRepo("o/r").WithJq(".state").ViewPullRequestAsync();

      ghPullRequestViewResult.Success.ShouldBeTrue();
      GhPullRequest prGhPullRequest = ghPullRequestViewResult.PullRequest.ShouldNotBeNull();
      prGhPullRequest.Number.ShouldBe(42);
      prGhPullRequest.Title.ShouldBe("feat: gh builder");
      prGhPullRequest.State.ShouldBe("OPEN");
      prGhPullRequest.IsDraft.ShouldBeFalse();
      prGhPullRequest.HeadRefName.ShouldBe("task/152");
      prGhPullRequest.HeadRefOid.ShouldBe("def456");
      prGhPullRequest.BaseRefName.ShouldBe("master");
      prGhPullRequest.Mergeable.ShouldBe("MERGEABLE");
      prGhPullRequest.MergeStateStatus.ShouldBe("CLEAN");
      prGhPullRequest.ReviewDecision.ShouldBe(string.Empty);
      prGhPullRequest.MergedAt.ShouldBeNull();
      prGhPullRequest.Url.ShouldBe(new Uri("https://github.com/o/r/pull/42"));
      prGhPullRequest.Author.ShouldNotBeNull().Login.ShouldBe("octocat");
    }

    public static async Task ViewPullRequestAsyncWithNoPullRequest_Should_ReturnFailure()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "pr", "view", "--json", string.Join(',', GhPullRequest.JsonFields))
        .ReturnsError("no pull requests found for branch \"master\"", exitCode: 1);

      GhPullRequestViewResult ghPullRequestViewResult = await Gh.Pr().View().ViewPullRequestAsync();

      ghPullRequestViewResult.Success.ShouldBeFalse();
      ghPullRequestViewResult.PullRequest.ShouldBeNull();
    }

    public static async Task GetStatusAsyncWhenSignedIn_Should_ReportHostAndLogin()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "auth", "status", "--json", "hosts").Returns(SignedInJson);

      GhAuthStatus ghAuthStatus = await Gh.Auth().Status().GetStatusAsync();

      ghAuthStatus.SignedIn.ShouldBeTrue();
      ghAuthStatus.Host.ShouldBe("github.com");
      ghAuthStatus.Login.ShouldBe("octocat");
    }

    public static async Task GetStatusAsyncWithBadCredentials_Should_ReportSignedOut()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "auth", "status", "--hostname", "github.com", "--json", "hosts").Returns(FailedJson);

      GhAuthStatus ghAuthStatus = await Gh.Auth().Status().WithHostname("github.com").GetStatusAsync();

      ghAuthStatus.SignedIn.ShouldBeFalse();
      ghAuthStatus.Host.ShouldBe("github.com");
      ghAuthStatus.Login.ShouldBe("octocat");
    }

    public static async Task GetStatusAsyncWithUnknownHost_Should_ReportSignedOut()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "auth", "status", "--hostname", "ghe.example.com", "--json", "hosts").Returns("""{"hosts":{}}""");

      GhAuthStatus ghAuthStatus = await Gh.Auth().Status().WithHostname("ghe.example.com").GetStatusAsync();

      ghAuthStatus.SignedIn.ShouldBeFalse();
      ghAuthStatus.Host.ShouldBe("ghe.example.com");
      ghAuthStatus.Login.ShouldBeNull();
    }

    public static async Task GetStatusAsyncWithNoHosts_Should_ReportSignedOutWithNoHost()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "auth", "status", "--json", "hosts").Returns("""{"hosts":{}}""");

      GhAuthStatus ghAuthStatus = await Gh.Auth().Status().GetStatusAsync();

      ghAuthStatus.SignedIn.ShouldBeFalse();
      ghAuthStatus.Host.ShouldBeNull();
    }
  }
}
