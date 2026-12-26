#region Purpose
// A runnable Tail command with its file operands.
#endregion

namespace TimeWarp.Amuru.Native.Text.TailParsing;

public sealed class Run(TailOptions tailOptions, IReadOnlyList<string> operands) : TailParseResult
{
  public TailOptions TailOptions { get; } = tailOptions;

  public IReadOnlyList<string> Operands { get; } = operands;
}
