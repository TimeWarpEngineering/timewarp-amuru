#region Purpose
// Typed workflow runs returned by gh run list.
#endregion

#region Design
// GhWorkflowRun mirrors the camelCase fields requested from gh. A run in progress may
// have no conclusion. GhRunListResult keeps stderr available when the command fails.
#endregion

namespace TimeWarp.Amuru;

public sealed record GhWorkflowRun
{
  public static IReadOnlyList<string> JsonFields { get; } =
  [
    "attempt",
    "conclusion",
    "createdAt",
    "databaseId",
    "displayTitle",
    "event",
    "headBranch",
    "headSha",
    "name",
    "number",
    "startedAt",
    "status",
    "updatedAt",
    "url",
    "workflowDatabaseId",
    "workflowName",
  ];

  public long DatabaseId { get; init; }

  public int Number { get; init; }

  public int Attempt { get; init; }

  public string? Name { get; init; }

  public string? DisplayTitle { get; init; }

  public string? Status { get; init; }

  public string? Conclusion { get; init; }

  public string? Event { get; init; }

  public string? HeadBranch { get; init; }

  public string? HeadSha { get; init; }

  public string? WorkflowName { get; init; }

  public long WorkflowDatabaseId { get; init; }

  [TypeStemIdentifier("Shipped public API name")]
  public Uri? Url { get; init; }

  public DateTimeOffset CreatedAt { get; init; }

  public DateTimeOffset StartedAt { get; init; }

  public DateTimeOffset UpdatedAt { get; init; }
}

public sealed class GhRunListResult
{
  internal GhRunListResult(bool success, IReadOnlyList<GhWorkflowRun> runs, CommandOutput commandOutput)
  {
    Success = success;
    Runs = runs;
    Output = commandOutput;
  }

  public bool Success { get; }

  public IReadOnlyList<GhWorkflowRun> Runs { get; }

  [TypeStemIdentifier("Shipped public API name")]
  public CommandOutput Output { get; }
}
