#region Purpose
// Per-file outcome of ReplaceInFiles: count, whether bytes changed, dry-run preview, backup path.
#endregion

#region Design
// Changed is false when the replacement leaves the file text identical, so callers can
// skip work. Preview is empty unless DryRun is set and the text would change.
// BackupPath is null when no .bak file was written.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public sealed class ReplaceResult
{
  public required string Path { get; init; }

  public required int ReplacementCount { get; init; }

  public required bool Changed { get; init; }

  public required IReadOnlyList<string> Preview { get; init; }

  public required string? BackupPath { get; init; }
}
