#region Purpose
// How many lines or bytes Tail keeps, and whether that count is from the start.
#endregion

#region Design
// One value replaces both -n and -c. The parser writes a new measure when either
// option appears, so the last one wins, matching tail.
// A from-start count is 1-based. Zero from the start means the first byte or line,
// which is how tail treats +0.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public readonly record struct TailMeasure([TypeStemIdentifier("Shipped public API name")] TailUnit Unit, long Count, bool FromStart)
{
  public static TailMeasure LastLines(long count) => new(TailUnit.Lines, count, false);

  public static TailMeasure FromLine(long line) => new(TailUnit.Lines, line, true);

  public static TailMeasure LastBytes(long count) => new(TailUnit.Bytes, count, false);

  public static TailMeasure FromByte(long offset) => new(TailUnit.Bytes, offset, true);
}
