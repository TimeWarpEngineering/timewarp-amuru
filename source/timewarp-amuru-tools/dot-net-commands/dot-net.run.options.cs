#region Purpose
// Target, launch, property, and artifacts-path methods for the dotnet run builder.
#endregion

#region Design
// Lives beside dot-net.run.cs as a partial of DotNetRunBuilder because that file is at its line limit (TWA0038).
#endregion

namespace TimeWarp.Amuru;

public partial class DotNetRunBuilder
{
  public DotNetRunBuilder WithArchitecture(string architecture)
  {
    Architecture = architecture;
    return this;
  }

  public DotNetRunBuilder WithOperatingSystem(string operatingSystem)
  {
    OperatingSystem = operatingSystem;
    return this;
  }

  public DotNetRunBuilder WithLaunchProfile(string profileName)
  {
    LaunchProfile = profileName;
    return this;
  }

  public DotNetRunBuilder WithNoLaunchProfile()
  {
    NoLaunchProfile = true;
    return this;
  }

  public DotNetRunBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetRunBuilder WithTerminalLogger(string mode)
  {
    TerminalLogger = mode;
    return this;
  }

  public DotNetRunBuilder WithProperty(string name, string value)
  {
    Properties[name] = value;
    return this;
  }

  public DotNetRunBuilder WithProperties(Dictionary<string, string> properties)
  {
    ArgumentNullException.ThrowIfNull(properties);
    foreach (KeyValuePair<string, string> keyValuePair in properties)
    {
      Properties[keyValuePair.Key] = keyValuePair.Value;
    }

    return this;
  }

  public DotNetRunBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    ArtifactsPath = artifactsPath;
    return this;
  }
}
