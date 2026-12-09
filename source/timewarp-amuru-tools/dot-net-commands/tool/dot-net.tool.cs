#region Purpose
// Entry point for `dotnet tool` that shares working directory and validation with the subcommand builders.
#endregion

#region Design
// This builder does not assemble arguments. Install, uninstall, update, list, run, search, and restore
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

  public DotNetToolUpdateBuilder Update(string packageId)
  {
    return new DotNetToolUpdateBuilder(packageId, CommandOptions);
  }

  public DotNetToolListBuilder List()
  {
    return new DotNetToolListBuilder(CommandOptions);
  }

  public DotNetToolRunBuilder Run(string commandName)
  {
    return new DotNetToolRunBuilder(commandName, CommandOptions);
  }

  public DotNetToolSearchBuilder Search(string searchTerm)
  {
    return new DotNetToolSearchBuilder(searchTerm, CommandOptions);
  }

  public DotNetToolRestoreBuilder Restore()
  {
    return new DotNetToolRestoreBuilder(CommandOptions);
  }
}