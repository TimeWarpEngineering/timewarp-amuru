#region Purpose
// Preview-window options for the fzf builder.
#endregion

#region Design
// --preview-label-pos accepts the same N[:top|bottom] text as --border-label-pos.
// The int overload is a column shorthand; the string overload carries the anchor.
#endregion

namespace TimeWarp.Amuru;

public partial class FzfBuilder
{
  public FzfBuilder WithPreview(string command)
  {
    Arguments.Add($"--preview={command}");
    return this;
  }

  public FzfBuilder WithPreviewWindow(string options)
  {
    Arguments.Add($"--preview-window={options}");
    return this;
  }

  public FzfBuilder WithPreviewLabel(string label)
  {
    Arguments.Add($"--preview-label={label}");
    return this;
  }

  public FzfBuilder WithPreviewLabelPos(string position)
  {
    Arguments.Add($"--preview-label-pos={position}");
    return this;
  }

  public FzfBuilder WithPreviewLabelPos(int position)
  {
    return WithPreviewLabelPos(position.ToString(CultureInfo.InvariantCulture));
  }
}