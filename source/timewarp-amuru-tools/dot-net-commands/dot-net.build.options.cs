#region Purpose
// Working-directory, environment, validation, and timeout methods for the dotnet build builder.
#endregion

#region Design
// Lives beside dot-net.build.cs as a partial of DotNetBuildBuilder because that file is at its line limit (TWA0038).
#endregion

namespace TimeWarp.Amuru;

public partial class DotNetBuildBuilder
{
  public DotNetBuildBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetBuildBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetBuildBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetBuildBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetBuildBuilder WithTimeout(TimeSpan timeout)
  {
    CommandOptions = CommandOptions.WithTimeout(timeout);
    return this;
  }

  public DotNetBuildBuilder WithTimeoutGracePeriod(TimeSpan gracePeriod)
  {
    CommandOptions = CommandOptions.WithTimeoutGracePeriod(gracePeriod);
    return this;
  }
}
