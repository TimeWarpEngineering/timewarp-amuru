#region Purpose
// Commands API for Tail: parse argv or take a TailOptions value and return the bytes.
#endregion

#region Design
// The result keeps the stdout bytes unchanged, including a trailing newline and
// non-UTF-8 input. CommandOutput cannot do that, so Tail does not return one.
// TailParser distinguishes help and version. This method does not print either.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public static partial class Commands
{
  public static TailOutput Tail(IReadOnlyList<string> arguments)
  {
    ArgumentNullException.ThrowIfNull(arguments);
    return Tail(arguments, null, CancellationToken.None);
  }

  public static TailOutput Tail(
    IReadOnlyList<string> arguments,
    [TypeStemIdentifier("Shipped public API name")] Stream? standardInput,
    CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(arguments);
    return TailParser.Parse(arguments) switch
    {
      TailParsing.Run run => Capture(run.TailOptions, run.Operands, standardInput, cancellationToken),
      TailParsing.UsageError usageError => new TailOutput(ReadOnlyMemory<byte>.Empty, Encoding.UTF8.GetBytes(usageError.Text), 1, null),
      TailParsing.Help or TailParsing.Version => new TailOutput(ReadOnlyMemory<byte>.Empty, ReadOnlyMemory<byte>.Empty, 0, null)
    };
  }

  public static TailOutput Tail([TypeStemIdentifier("Shipped public API name")] TailOptions options, IReadOnlyList<string> paths)
  {
    ArgumentNullException.ThrowIfNull(options);
    ArgumentNullException.ThrowIfNull(paths);
    return Tail(options, paths, null, CancellationToken.None);
  }

  public static TailOutput Tail(
    [TypeStemIdentifier("Shipped public API name")] TailOptions options,
    IReadOnlyList<string> paths,
    [TypeStemIdentifier("Shipped public API name")] Stream? standardInput,
    CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(options);
    ArgumentNullException.ThrowIfNull(paths);
    return Capture(options, paths, standardInput, cancellationToken);
  }

  private static TailOutput Capture(
    TailOptions tailOptions,
    IReadOnlyList<string> paths,
    Stream? standardInputStream,
    CancellationToken cancellationToken)
  {
    bool needsInput = paths.Count == 0 || ContainsStandardInput(paths);
    if (needsInput && standardInputStream is null)
    {
      throw new ArgumentNullException(
        nameof(standardInputStream),
        "Pass standard input. Tail does not open the process standard input.");
    }

    Stream inputStream = standardInputStream ?? Stream.Null;
    using MemoryStream stdoutMemoryStream = new();
    using MemoryStream stderrMemoryStream = new();
    try
    {
      TailRunResult tailRunResult = TailEngine.Run(tailOptions, paths, inputStream, stdoutMemoryStream, stderrMemoryStream, cancellationToken);
      return new TailOutput(stdoutMemoryStream.ToArray(), stderrMemoryStream.ToArray(), tailRunResult.ExitCode, tailRunResult.SavedPath);
    }
    catch (Exception exception) when (exception is ArgumentException or IOException or UnauthorizedAccessException)
    {
      byte[] message = Encoding.UTF8.GetBytes($"tail: {exception.Message}\n");
      return new TailOutput(stdoutMemoryStream.ToArray(), message, 1, null);
    }
  }

  private static bool ContainsStandardInput(IReadOnlyList<string> paths)
  {
    foreach (string path in paths)
    {
      if (path == "-")
      {
        return true;
      }
    }

    return false;
  }
}
