#region Purpose
// Layout, border, and prompt options for the fzf builder.
#endregion

#region Design
// --border-label-pos accepts the same N[:top|bottom] text as --preview-label-pos.
// The string overload is the fzf form; the int overload is a column shorthand.
#endregion

namespace TimeWarp.Amuru;

public partial class FzfBuilder
{
  public FzfBuilder WithHeight(int height)
  {
    Arguments.Add($"--height={height}");
    return this;
  }

  public FzfBuilder WithHeightPercent(int heightPercent)
  {
    Arguments.Add($"--height={heightPercent}%");
    return this;
  }

  public FzfBuilder WithMinHeight(int minHeight)
  {
    Arguments.Add($"--min-height={minHeight}");
    return this;
  }

  public FzfBuilder WithLayout(string layout)
  {
    Arguments.Add($"--layout={layout}");
    return this;
  }

  public FzfBuilder WithBorder()
  {
    Arguments.Add("--border");
    return this;
  }

  public FzfBuilder WithBorder(string style)
  {
    Arguments.Add($"--border={style}");
    return this;
  }

  public FzfBuilder WithBorderLabel(string label)
  {
    Arguments.Add($"--border-label={label}");
    return this;
  }

  public FzfBuilder WithBorderLabelPos(string position)
  {
    Arguments.Add($"--border-label-pos={position}");
    return this;
  }

  public FzfBuilder WithBorderLabelPos(int position)
  {
    return WithBorderLabelPos(position.ToString(CultureInfo.InvariantCulture));
  }

  public FzfBuilder WithMargin(string margin)
  {
    Arguments.Add($"--margin={margin}");
    return this;
  }

  public FzfBuilder WithPadding(string padding)
  {
    Arguments.Add($"--padding={padding}");
    return this;
  }

  public FzfBuilder WithInfo(string style)
  {
    Arguments.Add($"--info={style}");
    return this;
  }

  public FzfBuilder WithSeparator(string separator)
  {
    Arguments.Add($"--separator={separator}");
    return this;
  }

  public FzfBuilder WithNoSeparator()
  {
    Arguments.Add("--no-separator");
    return this;
  }

  public FzfBuilder WithScrollbar()
  {
    Arguments.Add("--scrollbar");
    return this;
  }

  public FzfBuilder WithScrollbar(string chars)
  {
    Arguments.Add($"--scrollbar={chars}");
    return this;
  }

  public FzfBuilder WithNoScrollbar()
  {
    Arguments.Add("--no-scrollbar");
    return this;
  }

  public FzfBuilder WithPrompt(string prompt)
  {
    Arguments.Add($"--prompt={prompt}");
    return this;
  }

  public FzfBuilder WithPointer(string pointerString)
  {
    Arguments.Add($"--pointer={pointerString}");
    return this;
  }

  public FzfBuilder WithMarker(string marker)
  {
    Arguments.Add($"--marker={marker}");
    return this;
  }

  public FzfBuilder WithHeader(string header)
  {
    Arguments.Add($"--header={header}");
    return this;
  }

  public FzfBuilder WithHeaderLines(int lines)
  {
    Arguments.Add($"--header-lines={lines}");
    return this;
  }

  public FzfBuilder WithHeaderFirst()
  {
    Arguments.Add("--header-first");
    return this;
  }

  public FzfBuilder WithEllipsis(string ellipsis)
  {
    Arguments.Add($"--ellipsis={ellipsis}");
    return this;
  }
}