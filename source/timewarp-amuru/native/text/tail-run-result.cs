#region Purpose
// Exit code and saved path from Direct.Tail, which writes the bytes itself.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public readonly record struct TailRunResult(int ExitCode, string? SavedPath);
