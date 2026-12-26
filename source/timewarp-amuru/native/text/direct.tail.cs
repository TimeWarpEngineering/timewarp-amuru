#region Purpose
// Direct API for Tail: writes the slice to caller-supplied streams.
#endregion

#region Design
// File errors are stderr and exit code 1, matching the command. Programmer errors
// (a null argument, a negative count, follow without a token) throw.
// A failed output write during follow polling propagates IOException to the caller.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public static partial class Direct
{
  public static TailRunResult Tail(
    [TypeStemIdentifier("Shipped public API name")] TailOptions options,
    IReadOnlyList<string> paths,
    [TypeStemIdentifier("Shipped public API name")] Stream standardInput,
    [TypeStemIdentifier("Shipped public API name")] Stream standardOutput,
    [TypeStemIdentifier("Shipped public API name")] Stream standardError,
    CancellationToken cancellationToken = default)
  {
    return TailEngine.Run(
      options,
      paths,
      standardInput,
      standardOutput,
      standardError,
      cancellationToken);
  }
}
