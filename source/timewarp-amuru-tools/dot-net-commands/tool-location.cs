#region Purpose
// Represent exactly one ToolLocation choice in the dotnet argument list.
#endregion

namespace TimeWarp.Amuru;

public sealed class ToolLocation
{
  private ToolLocation(string flag, string? value, string? manifest = null)
  {
    Flag = flag;
    Value = value;
    Manifest = manifest;
  }

  private string Flag { get; }
  private string? Value { get; }
  private string? Manifest { get; }

  internal T Apply<T>(T builder, DotNetArguments dotNetArguments)
  {
    dotNetArguments.Choice(builder, "scope", Flag, Value);
    return dotNetArguments.Set(builder, "--tool-manifest", Manifest);
  }

  public static ToolLocation Global() => new ToolLocation("--global", null);

  public static ToolLocation Local(string? manifest = null)
  {
    if (manifest is not null)
    {
      ArgumentException.ThrowIfNullOrWhiteSpace(manifest);
    }

    return new ToolLocation("--local", null, manifest);
  }

  public static ToolLocation Path(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    return new ToolLocation("--tool-path", path);
  }
}
