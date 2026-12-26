#region Purpose
// The diagnostic for an invalid Tail command line.
#endregion

namespace TimeWarp.Amuru.Native.Text.TailParsing;

public sealed class UsageError(string text) : TailParseResult
{
  public string Text { get; } = text;
}
