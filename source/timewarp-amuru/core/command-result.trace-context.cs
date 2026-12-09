#region Purpose
// Start-time trace context for CommandResult: the command handed to CliWrap carries TRACEPARENT and
// TRACESTATE from the Activity current when the run starts.
#endregion

#region Design
// - InternalCommand never holds trace variables. Its environment is exactly what the caller configured,
//   so TraceContextPropagation can tell an explicit caller value (or null removal) from its own.
// - StartCommand runs inside each execution mode, right before the CliWrap call. That is the start-time
//   choice: a CommandResult built before a span opens still propagates the span active when it runs.
// - A Pipe composition keeps its stages. CliWrap's pipe operator hides the downstream command inside a
//   pipe target, so StartCommand rebuilds the left fold (stage0 | stage1 | ...) with each stage's
//   environment resolved. That fold is the same shape PipeCore builds.
// - TtyPassthroughAsync and the JSON-RPC child fill ProcessStartInfo themselves and call
//   TraceContextPropagation.VariablesToAdd directly.
// - PipeStages: Null for a single command. For a Pipe composition, the stage commands in pipe order.
#endregion

namespace TimeWarp.Amuru;

public partial class CommandResult
{
  private IReadOnlyList<Command>? PipeStages { get; }

  private Command StartCommand()
  {
    TraceContext? traceContext = TraceContextPropagation.Capture();
    if (traceContext is null)
    {
      return InternalCommand!;
    }

    if (PipeStages is null)
    {
      return TraceContextPropagation.Apply(InternalCommand!, traceContext);
    }

    Command composedCommand = TraceContextPropagation.Apply(PipeStages[0], traceContext);
    for (int index = 1; index < PipeStages.Count; index++)
    {
      composedCommand |= TraceContextPropagation.Apply(PipeStages[index], traceContext);
    }

    return composedCommand;
  }

  private void FillTtyEnvironment(System.Collections.Specialized.StringDictionary environmentStringDictionary)
  {
    foreach (KeyValuePair<string, string?> variableKeyValuePair in InternalCommand!.EnvironmentVariables)
    {
      if (variableKeyValuePair.Value is null)
      {
        environmentStringDictionary.Remove(variableKeyValuePair.Key);
      }
      else
      {
        environmentStringDictionary[variableKeyValuePair.Key] = variableKeyValuePair.Value;
      }
    }

    TraceContext? traceContext = TraceContextPropagation.Capture();
    foreach (KeyValuePair<string, string> traceVariableKeyValuePair in
      TraceContextPropagation.VariablesToAdd(InternalCommand.EnvironmentVariables, traceContext))
    {
      environmentStringDictionary[traceVariableKeyValuePair.Key] = traceVariableKeyValuePair.Value;
    }
  }

  private IReadOnlyList<Command> StagesForPipe(Command nextCommand) =>
    PipeStages is null ? [InternalCommand!, nextCommand] : [.. PipeStages, nextCommand];
}
