#region Purpose
// Fluent builder for `gh auth status`, with a typed signed-in result. Task 152.
#endregion

#region Design
// GetStatusAsync runs `gh auth status --json hosts`, which exits zero whatever the auth state and
// holds no token. SignedIn is true when the active account on the chosen host has state "success".
// The host is the --hostname value when set, otherwise the first host with an active account,
// otherwise the first host gh lists. The text form (no --json) is left to CaptureAsync.
// --show-token is not modeled; WithArgument can still pass it, and the output then holds the token.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhAuthStatusBuilder : GhCommandBuilder<GhAuthStatusBuilder>
{
  private const string SuccessState = "success";

  private string? Hostname;
  private bool Active;
  private bool Json;

  internal GhAuthStatusBuilder(string command) : base(command)
  {
  }

  public GhAuthStatusBuilder WithHostname(string hostname)
  {
    Hostname = hostname;
    return this;
  }

  public GhAuthStatusBuilder WithActive()
  {
    Active = true;
    return this;
  }

  public async Task<GhAuthStatus> GetStatusAsync(CancellationToken cancellationToken = default)
  {
    Json = true;
    CommandOutput commandOutput = await CaptureAsync(cancellationToken).ConfigureAwait(false);
    if (!commandOutput.Success)
    {
      return new GhAuthStatus(false, Hostname, null, commandOutput);
    }

    GhAuthStatusDocument? ghAuthStatusDocument = GhJson.Deserialize(commandOutput.Stdout, GhJsonContext.Default.GhAuthStatusDocument);
    return Read(ghAuthStatusDocument, Hostname, commandOutput);
  }

  private protected override void AppendArguments(List<string> arguments)
  {
    AddOption(arguments, "--hostname", Hostname);
    AddFlag(arguments, "--active", Active);
    if (Json)
    {
      arguments.Add("--json");
      arguments.Add("hosts");
    }
  }

  private static GhAuthStatus Read(GhAuthStatusDocument? ghAuthStatusDocument, string? hostname, CommandOutput commandOutput)
  {
    Dictionary<string, List<GhAuthAccount>> hosts = ghAuthStatusDocument?.Hosts ?? [];
    string? host = hostname;
    if (host is null)
    {
      foreach (KeyValuePair<string, List<GhAuthAccount>> entryKeyValuePair in hosts)
      {
        if (entryKeyValuePair.Value.Exists(ghAuthAccount => ghAuthAccount.Active))
        {
          host = entryKeyValuePair.Key;
          break;
        }
      }

      host ??= hosts.Keys.FirstOrDefault();
    }

    if (host is null || !hosts.TryGetValue(host, out List<GhAuthAccount>? accounts))
    {
      return new GhAuthStatus(false, host, null, commandOutput);
    }

    GhAuthAccount? activeGhAuthAccount = accounts.Find(ghAuthAccount => ghAuthAccount.Active);
    bool signedIn = activeGhAuthAccount is not null && string.Equals(activeGhAuthAccount.State, SuccessState, StringComparison.OrdinalIgnoreCase);
    return new GhAuthStatus(signedIn, host, activeGhAuthAccount?.Login, commandOutput);
  }
}
