#region Purpose
// Represents a single line of command output with metadata about its source stream
// Used for streaming and capturing output with line-level detail
#endregion

#region Design
// - Immutable record holding text, error flag, and timestamp (value equality)
// - IsError distinguishes stdout (false) from stderr (true)
// - Timestamp tracks when the line was produced (defaults to UtcNow)
// - Used by StreamCombinedAsync, CaptureAsync and RunAndCaptureAsync for timestamped line-by-line output
// - CommandOutput aggregates OutputLine instances for post-execution analysis
#endregion

namespace TimeWarp.Amuru;

public sealed record OutputLine(string Text, bool IsError, DateTimeOffset Timestamp)
{
  public OutputLine(string text, bool isError) : this(text ?? string.Empty, isError, DateTimeOffset.UtcNow) { }
}
