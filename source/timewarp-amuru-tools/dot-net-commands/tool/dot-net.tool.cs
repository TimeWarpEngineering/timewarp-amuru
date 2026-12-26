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

public class DotNetToolBuilder : CommandBuilderOptions<DotNetToolBuilder>
{
  public DotNetToolInstallBuilder Install(string packageId)
  {
    return CopyStandardInput(new DotNetToolInstallBuilder(packageId, CommandOptions));
  }

  public DotNetToolUninstallBuilder Uninstall(string packageId)
  {
    return CopyStandardInput(new DotNetToolUninstallBuilder(packageId, CommandOptions));
  }

  public DotNetToolRunBuilder Run(string commandName)
  {
    return CopyStandardInput(new DotNetToolRunBuilder(commandName, CommandOptions));
  }

  public DotNetToolRestoreBuilder Restore()
  {
    return CopyStandardInput(new DotNetToolRestoreBuilder(CommandOptions));
  }
}