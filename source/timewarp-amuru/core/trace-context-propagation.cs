#region Purpose
// W3C trace context hand-off to child processes: TRACEPARENT and TRACESTATE from Activity.Current,
// so a child's spans join the caller's trace without each consumer wiring it by hand.
#endregion

#region Design
// - Capture reads Activity.Current when a command starts, not when the builder or CommandResult is built.
//   A CommandResult built before a span opens still hands the child the span active at ExecuteAsync/CaptureAsync.
// - No current activity, or a default trace id or span id, captures nothing. The child environment is then left
//   alone, so a TRACEPARENT inherited from ganda or CI still reaches the child.
// - TRACEPARENT is 00-{traceId}-{spanId}-{flags}. Flags are 01 when ActivityTraceFlags.Recorded is set, else 00.
// - TRACESTATE is written only when Activity.TraceStateString is non-empty.
// - A key the caller set through WithEnvironmentVariable(s) wins, including a null value (remove).
//   That null is the opt-out. Key matching ignores case on Windows, where environment names are case-insensitive.
// - The header values are never logged.
#endregion

namespace TimeWarp.Amuru;

internal readonly record struct TraceContext(string TraceParent, string? TraceState);

internal static class TraceContextPropagation
{
  internal const string TraceParentVariable = "TRACEPARENT";

  internal const string TraceStateVariable = "TRACESTATE";

  internal static TraceContext? Capture()
  {
    Activity? activity = Activity.Current;
    if (activity is null || activity.TraceId == default || activity.SpanId == default)
    {
      return null;
    }

    string flags = (activity.ActivityTraceFlags & ActivityTraceFlags.Recorded) != 0 ? "01" : "00";
    string traceParent = $"00-{activity.TraceId.ToHexString()}-{activity.SpanId.ToHexString()}-{flags}";
    string? traceState = string.IsNullOrEmpty(activity.TraceStateString) ? null : activity.TraceStateString;
    return new TraceContext(traceParent, traceState);
  }

  internal static List<KeyValuePair<string, string>> VariablesToAdd
  (
    IReadOnlyDictionary<string, string?>? explicitVariables,
    TraceContext? traceContext
  )
  {
    List<KeyValuePair<string, string>> variables = [];
    if (traceContext is not { } traceTraceContext)
    {
      return variables;
    }

    if (!IsExplicit(explicitVariables, TraceParentVariable))
    {
      variables.Add(new KeyValuePair<string, string>(TraceParentVariable, traceTraceContext.TraceParent));
    }

    if (traceTraceContext.TraceState is not null && !IsExplicit(explicitVariables, TraceStateVariable))
    {
      variables.Add(new KeyValuePair<string, string>(TraceStateVariable, traceTraceContext.TraceState));
    }

    return variables;
  }

  internal static Command Apply(Command command, TraceContext? traceContext)
  {
    List<KeyValuePair<string, string>> additions = VariablesToAdd(command.EnvironmentVariables, traceContext);
    if (additions.Count == 0)
    {
      return command;
    }

    Dictionary<string, string?> merged = new(command.EnvironmentVariables);
    foreach (KeyValuePair<string, string> additionKeyValuePair in additions)
    {
      merged[additionKeyValuePair.Key] = additionKeyValuePair.Value;
    }

    return command.WithEnvironmentVariables(merged);
  }

  private static bool IsExplicit(IReadOnlyDictionary<string, string?>? explicitVariables, string name)
  {
    if (explicitVariables is null)
    {
      return false;
    }

    if (!OperatingSystem.IsWindows())
    {
      return explicitVariables.ContainsKey(name);
    }

    foreach (string key in explicitVariables.Keys)
    {
      if (string.Equals(key, name, StringComparison.OrdinalIgnoreCase))
      {
        return true;
      }
    }

    return false;
  }
}
