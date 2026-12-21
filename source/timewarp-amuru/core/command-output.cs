#region Purpose
// Represents the complete output from a command execution with lazy-computed views
// Provides thread-safe access to stdout, stderr, and combined output
#endregion

#region Design
// - Lazy-computed string properties (Stdout, Stderr, Combined) with double-checked locking
// - Thread-safe: uses lock(syncLock) for lazy initialization
// - Stores raw OutputLine list for flexible processing and line-level access
// - Factory method Empty() for creating empty outputs (failed commands, tests)
// - Two constructors: one from OutputLine list (streaming), one from strings (reconstruction)
// - String constructor uses SplitLines so interior blanks (including whitespace-only) match CaptureAsync
// - Convenience methods GetLines/GetStdoutLines/GetStderrLines for line-array access
// - TimedOut is independent of Success. Success stays ExitCode == 0. A grace-period kill reports exit 124, so Success is false.
//   A child that exits during the grace period keeps its own code and TimedOut stays false.
#endregion

namespace TimeWarp.Amuru;

public class CommandOutput
{
  private readonly List<OutputLine> lines;
  private readonly object syncLock = new();

  private string? stdout;
  private string? stderr;
  private string? combined;

  public int ExitCode { get; }

  public bool Success => ExitCode == 0;

  public bool TimedOut { get; init; }

  public TimeSpan RunTime { get; init; }

  public string Stdout
  {
    get
    {
      if (stdout == null)
      {
        lock (syncLock)
        {
          stdout ??= string.Join("\n",
            lines.Where(outputLine => !outputLine.IsError).Select(outputLine => outputLine.Text));
        }
      }

      return stdout;
    }
  }

  public string Stderr
  {
    get
    {
      if (stderr == null)
      {
        lock (syncLock)
        {
          stderr ??= string.Join("\n",
            lines.Where(outputLine => outputLine.IsError).Select(outputLine => outputLine.Text));
        }
      }

      return stderr;
    }
  }

  public string Combined
  {
    get
    {
      if (combined == null)
      {
        lock (syncLock)
        {
          combined ??= string.Join("\n",
            lines.Select(outputLine => outputLine.Text));
        }
      }

      return combined;
    }
  }

  public IReadOnlyList<OutputLine> OutputLines => lines.AsReadOnly();

  public string[] GetLines() => SplitLines(Combined);

  public string[] GetStdoutLines() => SplitLines(Stdout);

  public string[] GetStderrLines() => SplitLines(Stderr);

  internal static string[] SplitLines(string text)
  {
    if (string.IsNullOrEmpty(text))
    {
      return [];
    }

    string[] result = text.TrimEnd('\n').Split('\n');
    for (int i = 0; i < result.Length; i++)
    {
      result[i] = result[i].TrimEnd('\r');
    }

    return result;
  }

  public CommandOutput(IReadOnlyList<OutputLine> outputLines, int exitCode)
  {
    lines = outputLines != null ? new List<OutputLine>(outputLines) : new List<OutputLine>();
    ExitCode = exitCode;
  }

  public CommandOutput(string stdoutText, string stderrText, int exitCode)
  {
    lines = new List<OutputLine>();

    if (!string.IsNullOrEmpty(stdoutText))
    {
      foreach (string line in SplitLines(stdoutText))
      {
        lines.Add(new OutputLine(line, false));
      }
    }

    if (!string.IsNullOrEmpty(stderrText))
    {
      foreach (string line in SplitLines(stderrText))
      {
        lines.Add(new OutputLine(line, true));
      }
    }

    ExitCode = exitCode;
  }

  public static CommandOutput Empty(int exitCode = 0)
  {
    return new CommandOutput(new List<OutputLine>(), exitCode);
  }

  public override string ToString()
  {
    string status = Success ? "Success" : "Failed";
    return $"[{status}] Exit: {ExitCode}, Runtime: {RunTime.TotalSeconds:F2}s";
  }

  public string ToSummary() =>
    $"Exit: {ExitCode} | Runtime: {RunTime.TotalSeconds:F2}s | Output: {Stdout.Length} chars";

  public string ToDetailedString()
  {
    StringBuilder stringBuilder = new();
    stringBuilder.AppendLine("=== Execution Result ===");
    stringBuilder.AppendLine(CultureInfo.InvariantCulture, $"Status: {(Success ? "SUCCESS" : "FAILED")}");
    stringBuilder.AppendLine(CultureInfo.InvariantCulture, $"Exit Code: {ExitCode}");
    stringBuilder.AppendLine(CultureInfo.InvariantCulture, $"Runtime: {RunTime}");
    if (TimedOut)
    {
      stringBuilder.AppendLine("Timed out: yes");
    }

    if (!string.IsNullOrEmpty(Stdout))
    {
      stringBuilder.AppendLine("\nStandard Output:");
      stringBuilder.AppendLine(Stdout);
    }

    if (!string.IsNullOrEmpty(Stderr))
    {
      stringBuilder.AppendLine("\nStandard Error:");
      stringBuilder.AppendLine(Stderr);
    }

    return stringBuilder.ToString();
  }

  public void WriteToConsole()
  {
    string status = Success ? "SUCCESS".Green() : "FAILED".Red();
    TimeWarpTerminal.Default.WriteLine($"[{status}] Exit Code: {ExitCode}");

    if (!string.IsNullOrEmpty(Stdout))
    {
      TimeWarpTerminal.Default.WriteLine(Stdout);
    }

    if (!string.IsNullOrEmpty(Stderr))
    {
      TimeWarpTerminal.Default.WriteErrorLine(Stderr.Yellow());
    }
  }
}