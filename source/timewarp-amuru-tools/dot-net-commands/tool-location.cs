#region Purpose
// Represent exactly one ToolLocation choice in the dotnet argument list.
#endregion

namespace TimeWarp.Amuru;

public sealed class ToolLocation
{
  private ToolLocation(string flag, string? value)
  {
    Flag = flag;
    Value = value;
  }

  internal string Flag { get; }
  internal string? Value { get; }

  public static ToolLocation Global() => new ToolLocation("--global", null);

  public static ToolLocation Local() => new ToolLocation("--local", null);

  public static ToolLocation Path(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    return new ToolLocation("--tool-path", path);
  }
}
