#!/usr/bin/env -S dotnet --

#region Purpose
// Typed results for gh run list (task 152). gh runs under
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

    public static async Task ListRunsAsync_Should_ParseTheRuns()
    {
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "run", "list", "--workflow", "workflow.yml", "--repo", "o/r", "--json", string.Join(',', GhWorkflowRun.JsonFields), "--limit", "2")
        .Returns(RunsJson);

      GhRunListBuilder ghRunListBuilder = Gh.Run().List()
        .WithWorkflow("workflow.yml")
        .WithRepo("o/r")
        .WithJson("name")
        .WithJq(".[].name")
        .WithLimit(2);
      IReadOnlyList<string> originalArguments = ghRunListBuilder.ToArguments();

      GhRunListResult ghRunListResult = await ghRunListBuilder.ListRunsAsync();

      ghRunListBuilder.ToArguments().ShouldBe(originalArguments);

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
  }
}
