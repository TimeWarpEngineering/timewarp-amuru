#region Purpose
// History file and history size options for the fzf builder.
#endregion

#region Design
// The history path is passed through as `--history=` with no extra quoting. The caller supplies the path fzf opens.
#endregion

namespace TimeWarp.Amuru;

public partial class FzfBuilder
{
  public FzfBuilder WithHistory(string file)
  {
    Arguments.Add($"--history={file}");
    return this;
  }

  public FzfBuilder WithHistorySize(int size)
  {
    Arguments.Add($"--history-size={size}");
    return this;
  }
}