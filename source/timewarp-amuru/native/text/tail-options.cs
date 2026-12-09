#region Purpose
// Options record for the native Tail command.
#endregion

#region Design
// In-process callers build this value directly. The parser fills the same type from argv.
// SaveStream applies only to a non-seekable stdin read of the last N lines. Files are never
// copied into the save folder. FollowInterval is not an argv option; -s is rejected.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public sealed record TailOptions
{
  public const long DefaultSaveLimit = 64L * 1024 * 1024;

  [TypeStemIdentifier("Shipped public API name")]
  public TailMeasure Measure { get; init; } = TailMeasure.LastLines(10);

  [TypeStemIdentifier("Shipped public API name")]
  public TailHeaders Headers { get; init; } = TailHeaders.Auto;

  public bool ZeroTerminated { get; init; }

  public bool Follow { get; init; }

  public TimeSpan FollowInterval { get; init; } = TimeSpan.FromSeconds(1);

  public bool SaveStream { get; init; } = true;

  public string? StreamDirectory { get; init; }

  public long SaveLimit { get; init; } = DefaultSaveLimit;

  public bool Help { get; init; }

  public bool Version { get; init; }
}
