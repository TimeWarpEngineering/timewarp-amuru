#region Purpose
// Fluent builder for `gh pr view`, with a typed result for the JSON view. Task 152.
#endregion

#region Design
// ViewPullRequestAsync replaces any --json fields and --jq with GhPullRequest.JsonFields.
// A non-zero exit (no pull request for the branch, for one) returns Success false.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhPrViewBuilder : GhJsonCommandBuilder<GhPrViewBuilder>
{
  private readonly string? Selector;
  private bool Comments;

  internal GhPrViewBuilder(string command, string? selector) : base(command)
  {
    Selector = selector;
  }

  public GhPrViewBuilder WithComments()
  {
    Comments = true;
    return this;
  }

  public async Task<GhPullRequestViewResult> ViewPullRequestAsync(CancellationToken cancellationToken = default)
  {
    UseJsonFields(GhPullRequest.JsonFields);
    CommandOutput commandOutput = await CaptureAsync(cancellationToken).ConfigureAwait(false);
    if (!commandOutput.Success)
    {
      return new GhPullRequestViewResult(false, null, commandOutput);
    }

    GhPullRequest? ghPullRequest = GhJson.Deserialize(commandOutput.Stdout, GhJsonContext.Default.GhPullRequest);
    return new GhPullRequestViewResult(ghPullRequest is not null, ghPullRequest, commandOutput);
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    if (!string.IsNullOrWhiteSpace(Selector))
    {
      arguments.Add(Selector);
    }

    AddFlag(arguments, "--comments", Comments);
  }
}
