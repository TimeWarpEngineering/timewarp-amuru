#region Purpose
// Entry point for the GitHub CLI builders. Each verb group lives in its own partial file.
#endregion

#region Design
// Every public member needs a caller in the org. Use Gh.Command and WithArgument for everything else.
// gh emits no OpenTelemetry of its own. Every Gh builder execution opens a span on the
// ActivitySource named ActivitySourceName, so an app that subscribes to that name sees each gh call
// as a child of its own span. TRACEPARENT reaches gh from CommandResult (task 149) and points at
// that span.
// - Command: Only fixed command words belong in the span name. Pass all data and flags via WithArgument.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public const string ActivitySourceName = "TimeWarp.Amuru.Gh";

  internal const string Executable = "gh";

  public static GhCommandBuilder Command(params string[] words)
  {
    ArgumentNullException.ThrowIfNull(words);
    if (words.Length == 0)
    {
      throw new ArgumentException("Supply at least one gh command word.", nameof(words));
    }

    foreach (string word in words)
    {
      ArgumentException.ThrowIfNullOrEmpty(word, nameof(words));
      if (!char.IsAsciiLetterLower(word[0]) || word.Any(character => !char.IsAsciiLetterLower(character) && !char.IsAsciiDigit(character) && character != '-'))
      {
        throw new ArgumentException("Use fixed gh command words. Pass flags and values through WithArgument.", nameof(words));
      }
    }

    return new(string.Join(' ', words));
  }
}
