#region Purpose
// Parser output: options, operands, or a usage error.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public sealed record TailParseResult([TypeStemIdentifier("Shipped public API name")] TailOptions Options, IReadOnlyList<string> Operands, string? Error)
{
  public bool Success => Error is null;
}
