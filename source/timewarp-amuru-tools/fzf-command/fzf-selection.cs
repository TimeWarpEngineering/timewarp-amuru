#region Purpose
// Distinguish a successful selection from a filter miss, a user abort and an execution failure.
#endregion

#region Design
// Only Selected carries items. Failed carries stderr or the startup error.
// A cancelled caller token still propagates as OperationCanceledException.
#endregion

namespace TimeWarp.Amuru;

public enum FzfSelectionStatus
{
  Selected,
  NoMatch,
  Cancelled,
  Failed
}

public sealed class FzfSelection
{
  internal FzfSelection(FzfSelectionStatus fzfSelectionStatus, string[] items, string? error = null)
  {
    FzfSelectionStatus = fzfSelectionStatus;
    Items = items;
    Error = error;
  }

  public FzfSelectionStatus FzfSelectionStatus { get; }
  public IReadOnlyList<string> Items { get; }
  public string? Error { get; }
}
