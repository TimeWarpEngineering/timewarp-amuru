#region Purpose
// Escape-hatch builder for a raw `dotnet` invocation and the SDK info flags.
#endregion

#region Design
// WithListSdks, WithListRuntimes, WithVersion, and WithInfo return a DotNetBuilder
// that already holds that flag. WithArguments appends further tokens; it does not replace them.
// WithStandardInput is passed to Shell.Run. It is not a command-line token.
// Null is rejected. An empty string is immediate EOF.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetBuilder Builder()
  {
    return new DotNetBuilder();
  }

  public static DotNetBuilder WithListSdks()
  {
    return new DotNetBuilder().WithArguments("--list-sdks");
  }

  public static DotNetBuilder WithListRuntimes()
  {
    return new DotNetBuilder().WithArguments("--list-runtimes");
  }

  public static DotNetBuilder WithVersion()
  {
    return new DotNetBuilder().WithArguments("--version");
  }

  public static DotNetBuilder WithInfo()
  {
    return new DotNetBuilder().WithArguments("--info");
  }
}

public class DotNetBuilder : CommandBuilder<DotNetBuilder>
{
  private readonly List<string> Arguments = new();

  public DotNetBuilder WithArguments(params string[] arguments)
  {
    if (arguments != null)
    {
      Arguments.AddRange(arguments);
    }

    return this;
  }

  public override CommandResult Build()
  {
    return Shell.Run("dotnet", Arguments.ToArray(), CommandOptions, StandardInput);
  }
}