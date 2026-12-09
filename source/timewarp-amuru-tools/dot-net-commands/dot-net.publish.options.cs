#region Purpose
// Publish-profile, source, property, and validation methods for the dotnet publish builder.
#endregion

#region Design
// Lives beside dot-net.publish.cs as a partial of DotNetPublishBuilder because that file is at its line limit (TWA0038).
#endregion

namespace TimeWarp.Amuru;

public partial class DotNetPublishBuilder
{
  public DotNetPublishBuilder WithSelfContained()
  {
    SelfContained = true;
    NoSelfContained = false;
    return this;
  }

  public DotNetPublishBuilder WithNoSelfContained()
  {
    NoSelfContained = true;
    SelfContained = false;
    return this;
  }

  public DotNetPublishBuilder WithForce()
  {
    Force = true;
    return this;
  }

  public DotNetPublishBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetPublishBuilder WithReadyToRun()
  {
    PublishReadyToRun = true;
    return this;
  }

  public DotNetPublishBuilder WithSingleFile()
  {
    PublishSingleFile = true;
    return this;
  }

  public DotNetPublishBuilder WithTrimmed()
  {
    PublishTrimmed = true;
    return this;
  }

  public DotNetPublishBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetPublishBuilder WithSources(params string[] sources)
  {
    Sources.AddRange(sources);
    return this;
  }

  public DotNetPublishBuilder WithProperty(string name, string value)
  {
    Properties[name] = value;
    return this;
  }

  public DotNetPublishBuilder WithProperties(Dictionary<string, string> properties)
  {
    ArgumentNullException.ThrowIfNull(properties);
    foreach (KeyValuePair<string, string> keyValuePair in properties)
    {
      Properties[keyValuePair.Key] = keyValuePair.Value;
    }

    return this;
  }

  public DotNetPublishBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetPublishBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetPublishBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetPublishBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }
}
