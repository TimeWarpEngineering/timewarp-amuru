#region Purpose
// Target, launch, property, validation, artifacts-path, and timeout methods for the dotnet run builder.
#endregion

#region Design
// Lives beside dot-net.run.cs as a partial of DotNetRunBuilder because that file is at its line limit (TWA0038).
// WithStandardInput writes the StandardInput field declared on the other partial.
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

  public DotNetRunBuilder WithForce()
  {
    Force = true;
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

  public DotNetRunBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetRunBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetRunBuilder WithArtifactsPath(string artifactsPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(artifactsPath);
    ArtifactsPath = artifactsPath;
    return this;
  }

  public DotNetRunBuilder WithTimeout(TimeSpan timeout)
  {
    CommandOptions = CommandOptions.WithTimeout(timeout);
    return this;
  }

  public DotNetRunBuilder WithTimeoutGracePeriod(TimeSpan gracePeriod)
  {
    CommandOptions = CommandOptions.WithTimeoutGracePeriod(gracePeriod);
    return this;
  }

  public DotNetRunBuilder WithStandardInput(string input)
  {
    ArgumentNullException.ThrowIfNull(input);
    StandardInput = input;
    return this;
  }
}
