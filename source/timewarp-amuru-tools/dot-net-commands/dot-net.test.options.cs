#region Purpose
// Blame, property, validation, extra-argument, and timeout methods for the dotnet test builder.
#endregion

#region Design
// Lives beside dot-net.test.cs as a partial of DotNetTestBuilder because that file is at its line limit (TWA0038).
#endregion

namespace TimeWarp.Amuru;

public partial class DotNetTestBuilder
{
  public DotNetTestBuilder WithBlame()
  {
    Blame = true;
    return this;
  }

  public DotNetTestBuilder WithCollect(string dataCollector)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(dataCollector);
    Collect = dataCollector;
    return this;
  }

  public DotNetTestBuilder WithProperty(string name, string value)
  {
    Properties[name] = value;
    return this;
  }

  public DotNetTestBuilder WithProperties(Dictionary<string, string> properties)
  {
    ArgumentNullException.ThrowIfNull(properties);
    foreach (KeyValuePair<string, string> keyValuePair in properties)
    {
      Properties[keyValuePair.Key] = keyValuePair.Value;
    }

    return this;
  }

  public DotNetTestBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetTestBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetTestBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetTestBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetTestBuilder WithArguments(params string[]? arguments)
  {
    if (arguments is null)
    {
      return this;
    }

    foreach (string argument in arguments)
    {
      ArgumentException.ThrowIfNullOrWhiteSpace(argument);
      ExtraArguments.Add(argument);
    }

    return this;
  }

  public DotNetTestBuilder WithTimeout(TimeSpan timeout)
  {
    CommandOptions = CommandOptions.WithTimeout(timeout);
    return this;
  }

  public DotNetTestBuilder WithTimeoutGracePeriod(TimeSpan gracePeriod)
  {
    CommandOptions = CommandOptions.WithTimeoutGracePeriod(gracePeriod);
    return this;
  }
}
