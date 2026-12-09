#region Purpose
// Matching, field, and sort options for the fzf builder.
#endregion

#region Design
// WithNth maps to `--nth` (fields that are searched). WithWithNth maps to `--with-nth` (fields that are displayed).
// Case folding uses fzf's `-i` and `+i` short forms.
#endregion

namespace TimeWarp.Amuru;

public partial class FzfBuilder
{
  public FzfBuilder WithExtended()
  {
    Arguments.Add("--extended");
    return this;
  }

  public FzfBuilder WithNoExtended()
  {
    Arguments.Add("--no-extended");
    return this;
  }

  public FzfBuilder WithExact()
  {
    Arguments.Add("--exact");
    return this;
  }

  public FzfBuilder WithCaseInsensitive()
  {
    Arguments.Add("-i");
    return this;
  }

  public FzfBuilder WithCaseSensitive()
  {
    Arguments.Add("+i");
    return this;
  }

  public FzfBuilder WithScheme(string scheme)
  {
    Arguments.Add($"--scheme={scheme}");
    return this;
  }

  public FzfBuilder WithLiteral()
  {
    Arguments.Add("--literal");
    return this;
  }

  public FzfBuilder WithNth(string nth)
  {
    Arguments.Add($"--nth={nth}");
    return this;
  }

  public FzfBuilder WithWithNth(string withNth)
  {
    Arguments.Add($"--with-nth={withNth}");
    return this;
  }

  public FzfBuilder WithDelimiter(string delimiter)
  {
    Arguments.Add($"--delimiter={delimiter}");
    return this;
  }

  public FzfBuilder WithNoSort()
  {
    Arguments.Add("--no-sort");
    return this;
  }

  public FzfBuilder WithTrack()
  {
    Arguments.Add("--track");
    return this;
  }

  public FzfBuilder WithTac()
  {
    Arguments.Add("--tac");
    return this;
  }

  public FzfBuilder WithDisabled()
  {
    Arguments.Add("--disabled");
    return this;
  }

  public FzfBuilder WithTiebreak(string tiebreak)
  {
    Arguments.Add($"--tiebreak={tiebreak}");
    return this;
  }
}