#region Purpose
// Typed results for the gh JSON shapes that are stable: run list, pr view, and auth status. Task 152.
#endregion

#region Design
// Data records mirror gh's --json field names (camelCase via GhJsonContext). Every field is
// nullable or defaulted: gh omits or nulls fields that do not apply (conclusion while a run is in
// progress, mergedAt on an open pull request). The result wrappers carry the CommandOutput so a
// caller can read stderr when Success is false. GhAuthStatus never holds a token: it is read from
// `gh auth status --json hosts`, which has no token field.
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

public sealed record GhActor
{
  public string? Login { get; init; }

  public string? Name { get; init; }
}

public sealed record GhPullRequest
{
  public static IReadOnlyList<string> JsonFields { get; } =
  [
    "author",
    "baseRefName",
    "createdAt",
    "headRefName",
    "headRefOid",
    "isDraft",
    "mergeStateStatus",
    "mergeable",
    "mergedAt",
    "number",
    "reviewDecision",
    "state",
    "title",
    "url",
  ];

  public int Number { get; init; }

  public string? Title { get; init; }

  public string? State { get; init; }

  [TypeStemIdentifier("Shipped public API name")]
  public Uri? Url { get; init; }

  public bool IsDraft { get; init; }

  public string? HeadRefName { get; init; }

  public string? HeadRefOid { get; init; }

  public string? BaseRefName { get; init; }

  public string? Mergeable { get; init; }

  public string? MergeStateStatus { get; init; }

  public string? ReviewDecision { get; init; }

  [TypeStemIdentifier("Shipped public API name")]
  public GhActor? Author { get; init; }

  public DateTimeOffset CreatedAt { get; init; }

  public DateTimeOffset? MergedAt { get; init; }
}

public sealed class GhPullRequestViewResult
{
  internal GhPullRequestViewResult(bool success, GhPullRequest? ghPullRequest, CommandOutput commandOutput)
  {
    Success = success;
    PullRequest = ghPullRequest;
    Output = commandOutput;
  }

  public bool Success { get; }

  [TypeStemIdentifier("Shipped public API name")]
  public GhPullRequest? PullRequest { get; }

  [TypeStemIdentifier("Shipped public API name")]
  public CommandOutput Output { get; }
}

public sealed class GhAuthStatus
{
  internal GhAuthStatus(bool signedIn, string? host, string? login, CommandOutput commandOutput)
  {
    SignedIn = signedIn;
    Host = host;
    Login = login;
    Output = commandOutput;
  }

  public bool SignedIn { get; }

  public string? Host { get; }

  public string? Login { get; }

  [TypeStemIdentifier("Shipped public API name")]
  public CommandOutput Output { get; }
}
