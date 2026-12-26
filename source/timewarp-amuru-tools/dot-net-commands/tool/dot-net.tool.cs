#region Purpose
// Entry point for `dotnet tool` that shares working directory and validation with the subcommand builders.
#endregion

#region Design
// This builder does not assemble arguments. Install, uninstall, run, and restore
// each return a dedicated builder that copies CommandOptions.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetToolBuilder Tool()
  {
    return new DotNetToolBuilder();
  }
}

public class DotNetToolBuilder
{
  private CommandOptions CommandOptions = new();

  public DotNetToolBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetToolBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetToolBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetToolBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetToolInstallBuilder Install(string packageId)
  {
    return new DotNetToolInstallBuilder(packageId, CommandOptions);
  }

  public DotNetToolUninstallBuilder Uninstall(string packageId)
  {
    return new DotNetToolUninstallBuilder(packageId, CommandOptions);
  }

  public DotNetToolRunBuilder Run(string commandName)
  {
    return new DotNetToolRunBuilder(commandName, CommandOptions);
  }

  public DotNetToolRestoreBuilder Restore()
  {
    return new DotNetToolRestoreBuilder(CommandOptions);
  }
}