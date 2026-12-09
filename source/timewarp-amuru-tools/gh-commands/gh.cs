#region Purpose
// Entry point for the typed GitHub CLI builders. Each verb group lives in its own partial file.
#endregion

#region Design
// gh emits no OpenTelemetry of its own. Every Gh builder execution opens a span on the
// ActivitySource named ActivitySourceName, so an app that subscribes to that name sees each gh call
// as a child of its own span. TRACEPARENT reaches gh from CommandResult (task 149) and points at
// that span. Task 152.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public const string ActivitySourceName = "TimeWarp.Amuru.Gh";

  internal const string Executable = "gh";
}
