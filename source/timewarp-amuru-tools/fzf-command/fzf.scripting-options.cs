#region Purpose
// Non-interactive filter and HTTP listen options for the fzf builder.
#endregion

#region Design
// WithFilter makes fzf print matches and exit, so it belongs with the scripting partial.
// WithListen has three overloads: bare `--listen`, a port, and an address string.
#endregion

namespace TimeWarp.Amuru;

public partial class FzfBuilder
{
  public FzfBuilder WithQuery(string query)
  {
    Arguments.Add($"--query={query}");
    return this;
  }

  public FzfBuilder WithSelect1()
  {
    Arguments.Add("--select-1");
    return this;
  }

  public FzfBuilder WithExit0()
  {
    Arguments.Add("--exit-0");
    return this;
  }

  public FzfBuilder WithFilter(string filter)
  {
    Arguments.Add($"--filter={filter}");
    return this;
  }

  public FzfBuilder WithPrintQuery()
  {
    Arguments.Add("--print-query");
    return this;
  }

  public FzfBuilder WithExpect(string keys)
  {
    Arguments.Add($"--expect={keys}");
    return this;
  }

  public FzfBuilder WithRead0()
  {
    Arguments.Add("--read0");
    return this;
  }

  public FzfBuilder WithPrint0()
  {
    Arguments.Add("--print0");
    return this;
  }

  public FzfBuilder WithSync()
  {
    Arguments.Add("--sync");
    return this;
  }

  public FzfBuilder WithListen()
  {
    Arguments.Add("--listen");
    return this;
  }

  public FzfBuilder WithListen(int port)
  {
    Arguments.Add($"--listen={port}");
    return this;
  }

  public FzfBuilder WithListen(string address)
  {
    Arguments.Add($"--listen={address}");
    return this;
  }
}