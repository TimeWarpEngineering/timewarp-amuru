#region Purpose
// Fluent builder for `gh run list`, with a typed result for the JSON listing. Task 152.
#endregion

#region Design
// ListRunsAsync uses GhWorkflowRun.JsonFields without jq for this capture only. Later calls keep
// the caller's JSON fields and jq. A non-zero exit returns Success false and no runs unless
// strict validation was set.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhRunListBuilder : GhListCommandBuilder<GhRunListBuilder>
{
  private string? Workflow;
  private string? Branch;
  private string? Status;
  private string? Event;
  private string? Commit;

  internal GhRunListBuilder(string command) : base(command)
  {
  }

  public GhRunListBuilder WithWorkflow(string workflow)
  {
    Workflow = ValidateSelector(workflow);
    return this;
  }

  public GhRunListBuilder WithBranch(string branch)
  {
    Branch = ValidateSelector(branch);
    return this;
  }

  public GhRunListBuilder WithStatus(string status)
  {
    Status = ValidateSelector(status);
    return this;
  }

  public GhRunListBuilder WithEvent(string eventName)
  {
    Event = ValidateSelector(eventName);
    return this;
  }

  public GhRunListBuilder WithCommit(string sha)
  {
    Commit = ValidateSelector(sha);
    return this;
  }

  public async Task<GhRunListResult> ListRunsAsync(CancellationToken cancellationToken = default)
  {
    CommandOutput commandOutput = await CaptureWithJsonAsync(GhWorkflowRun.JsonFields, cancellationToken).ConfigureAwait(false);
    if (!commandOutput.Success)
    {
      return new GhRunListResult(false, [], commandOutput);
    }

    List<GhWorkflowRun> runs = GhJson.Deserialize(commandOutput.Stdout, GhJsonContext.Default.ListGhWorkflowRun) ?? [];
    return new GhRunListResult(true, runs, commandOutput);
  }

  private protected override void AppendVerbArguments(List<string> arguments)
  {
    AddOption(arguments, "--workflow", Workflow);
    AddOption(arguments, "--branch", Branch);
    AddOption(arguments, "--status", Status);
    AddOption(arguments, "--event", Event);
    AddOption(arguments, "--commit", Commit);
  }
}
