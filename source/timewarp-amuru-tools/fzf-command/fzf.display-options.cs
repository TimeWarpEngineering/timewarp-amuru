#region Purpose
// ANSI, tab stop, color, and bold options for the fzf builder.
#endregion

#region Design
// Color is one `--color=` spec string. The builder does not split a palette into repeated flags.
#endregion

namespace TimeWarp.Amuru;

public partial class FzfBuilder
{
  public FzfBuilder WithAnsi()
  {
    Arguments.Add("--ansi");
    return this;
  }

  public FzfBuilder WithTabstop(int spaces)
  {
    Arguments.Add($"--tabstop={spaces}");
    return this;
  }

  public FzfBuilder WithColor(string colors)
  {
    Arguments.Add($"--color={colors}");
    return this;
  }

  public FzfBuilder WithNoBold()
  {
    Arguments.Add("--no-bold");
    return this;
  }
}