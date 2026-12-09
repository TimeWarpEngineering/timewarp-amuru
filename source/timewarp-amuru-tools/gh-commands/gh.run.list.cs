#region Purpose
// Fluent builder for `gh run list`, with a typed result for the JSON listing. Task 152.
#endregion

#region Design
// ListRunsAsync replaces any --json fields and --jq with GhWorkflowRun.JsonFields, so the output
// always deserializes. A non-zero exit returns Success false and no runs; it does not throw unless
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
  private string? User;

  internal GhRunListBuilder(string command) : base(command)
  {
  }

  public GhRunListBuilder WithWorkflow(string workflow)
  {
    Workflow = workflow;
    return this;
  }

  public GhRunListBuilder WithBranch(string branch)
  {
    Branch = branch;
    return this;
  }

  public GhRunListBuilder WithStatus(string status)
  {
    Status = status;
    return this;
  }

  public GhRunListBuilder WithEvent(string eventName)
  {
    Event = eventName;
    return this;
  }

  public GhRunListBuilder WithCommit(string sha)
  {
    Commit = sha;
    return this;
  }

  public GhRunListBuilder WithUser(string user)
  {
    User = user;
    return this;
  }

  public async Task<GhRunListResult> ListRunsAsync(CancellationToken cancellationToken = default)
  {
    UseJsonFields(GhWorkflowRun.JsonFields);
    CommandOutput commandOutput = await CaptureAsync(cancellationToken).ConfigureAwait(false);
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
    AddOption(arguments, "--user", User);
  }
}
