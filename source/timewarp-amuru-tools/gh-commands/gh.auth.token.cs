#region Purpose
// Fluent builder for `gh auth token`. Task 152.
#endregion

#region Design
// The token is stdout. The span records only the command, exit code, and elapsed time; the
// CommandOutput goes back to the caller and nowhere else.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhAuthTokenBuilder : GhCommandBuilder<GhAuthTokenBuilder>
{
  private string? Hostname;
  private string? User;

  internal GhAuthTokenBuilder(string command) : base(command)
  {
  }

  public GhAuthTokenBuilder WithHostname(string hostname)
  {
    Hostname = hostname;
    return this;
  }

  public GhAuthTokenBuilder WithUser(string user)
  {
    User = user;
    return this;
  }

  private protected override void AppendArguments(List<string> arguments)
  {
    AddOption(arguments, "--hostname", Hostname);
    AddOption(arguments, "--user", User);
  }
}
