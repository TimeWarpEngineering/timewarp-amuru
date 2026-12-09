#region Purpose
// Options for ReplaceInFiles (sed -i): dry run, backup, limits, and regex flags.
#endregion

#region Design
// DryRun reports ReplaceResult and writes nothing, including no .bak file.
// Backup appends ".bak" beside a file only when that file's content changes.
// Multiline and Singleline map to RegexOptions and apply to the whole file.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public sealed class ReplaceInFilesOptions
{
  public bool SimpleMatch { get; init; }

  public bool DryRun { get; init; }

  public bool Backup { get; init; }

  public int? MaxReplacements { get; init; }

  public bool CaseInsensitive { get; init; }

  public bool Multiline { get; init; }

  public bool Singleline { get; init; }

  public string? Include { get; init; }

  public string? Exclude { get; init; }
}
