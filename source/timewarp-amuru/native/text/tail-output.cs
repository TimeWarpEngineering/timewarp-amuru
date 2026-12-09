#region Purpose
// Byte-preserving result of a Tail run.
#endregion

#region Design
// CommandOutput splits on newlines and drops a trailing newline, so it cannot
// represent tail's stdout. Callers that need the slice unchanged read Stdout.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public sealed class TailOutput
{
  public TailOutput(
    ReadOnlyMemory<byte> stdout,
    ReadOnlyMemory<byte> stderr,
    int exitCode,
    string? savedPath,
    bool helpRequested,
    bool versionRequested)
  {
    Stdout = stdout;
    Stderr = stderr;
    ExitCode = exitCode;
    SavedPath = savedPath;
    HelpRequested = helpRequested;
    VersionRequested = versionRequested;
  }

  public ReadOnlyMemory<byte> Stdout { get; }

  public ReadOnlyMemory<byte> Stderr { get; }

  public int ExitCode { get; }

  public bool Success => ExitCode == 0;

  public string? SavedPath { get; }

  public bool HelpRequested { get; }

  public bool VersionRequested { get; }

  public string StdoutText => Encoding.UTF8.GetString(Stdout.Span);

  public string StderrText => Encoding.UTF8.GetString(Stderr.Span);
}
