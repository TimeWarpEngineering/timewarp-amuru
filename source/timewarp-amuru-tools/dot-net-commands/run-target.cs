#region Purpose
// Represent exactly one RunTarget choice in the dotnet argument list.
#endregion

namespace TimeWarp.Amuru;

public sealed class RunTarget
{
  private RunTarget(string flag, string value)
  {
    Flag = flag;
    Value = value;
  }

  internal string Flag { get; }
  internal string Value { get; }

  public static RunTarget Project(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    return new RunTarget("--project", path);
  }

  public static RunTarget File(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    return new RunTarget("--file", path);
  }
}
