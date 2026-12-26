#region Purpose
// Keep a command's limit and grace period together throughout pipeline execution.
#endregion

#region Design
// Options allow setting grace first. Only a configured limit creates a timeout.
// The shortest limit wins, with shorter grace breaking a tie.
#endregion

namespace TimeWarp.Amuru;

internal readonly record struct CommandTimeout(TimeSpan Limit, TimeSpan Grace)
{
  public static CommandTimeout? Merge(CommandTimeout? upstreamCommandTimeout, CommandTimeout? stageCommandTimeout)
  {
    if (upstreamCommandTimeout is null || stageCommandTimeout is null)
    {
      return upstreamCommandTimeout ?? stageCommandTimeout;
    }

    CommandTimeout resolvedUpstreamCommandTimeout = upstreamCommandTimeout.Value;
    CommandTimeout resolvedStageCommandTimeout = stageCommandTimeout.Value;
    return resolvedUpstreamCommandTimeout.Limit < resolvedStageCommandTimeout.Limit
      || (resolvedUpstreamCommandTimeout.Limit == resolvedStageCommandTimeout.Limit && resolvedUpstreamCommandTimeout.Grace <= resolvedStageCommandTimeout.Grace)
      ? resolvedUpstreamCommandTimeout
      : resolvedStageCommandTimeout;
  }
}
