#region Purpose
// Direct API for changing the process working directory.
#endregion

#region Design
// Assigns Environment.CurrentDirectory, which is process-global. Concurrent callers
// (parallel tests or tasks) that resolve relative paths race on this shared value.
// Behavior is intentional and unchanged; prefer ScriptContext for scoped directory work.
// - SetLocation: Mutates process-global Environment.CurrentDirectory. Concurrent callers that resolve
//   relative paths race on this process-wide value.
#endregion

namespace TimeWarp.Amuru.Native.FileSystem;

public static partial class Direct
{
  public static void SetLocation(string path)
  {
    Environment.CurrentDirectory = path;
  }

  public static void Cd(string path) => SetLocation(path);
}
