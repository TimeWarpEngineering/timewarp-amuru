#region Purpose
// Selection, mouse, bind, and scroll options for the fzf builder.
#endregion

#region Design
// WithMulti() emits bare `--multi`. WithMulti(int) emits `--multi=N`.
// Bindings stay one `--bind=` string so the caller controls fzf's action list.
#endregion

namespace TimeWarp.Amuru;

public partial class FzfBuilder
{
  public FzfBuilder WithMulti()
  {
    Arguments.Add("--multi");
    return this;
  }

  public FzfBuilder WithMulti(int max)
  {
    Arguments.Add($"--multi={max}");
    return this;
  }

  public FzfBuilder WithNoMouse()
  {
    Arguments.Add("--no-mouse");
    return this;
  }

  public FzfBuilder WithBind(string bindings)
  {
    Arguments.Add($"--bind={bindings}");
    return this;
  }

  public FzfBuilder WithCycle()
  {
    Arguments.Add("--cycle");
    return this;
  }

  public FzfBuilder WithKeepRight()
  {
    Arguments.Add("--keep-right");
    return this;
  }

  public FzfBuilder WithScrollOff(int lines)
  {
    Arguments.Add($"--scroll-off={lines}");
    return this;
  }

  public FzfBuilder WithNoHScroll()
  {
    Arguments.Add("--no-hscroll");
    return this;
  }

  public FzfBuilder WithHScrollOff(int cols)
  {
    Arguments.Add($"--hscroll-off={cols}");
    return this;
  }

  public FzfBuilder WithFilepathWord()
  {
    Arguments.Add("--filepath-word");
    return this;
  }

  public FzfBuilder WithJumpLabels(string chars)
  {
    Arguments.Add($"--jump-labels={chars}");
    return this;
  }
}