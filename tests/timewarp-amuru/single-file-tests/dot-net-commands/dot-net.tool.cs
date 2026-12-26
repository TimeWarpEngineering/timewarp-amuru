#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for DotNet.Tool() - validates the fluent API for dotnet tool commands.
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: DotNet (the static class providing command builders)
// Action: Tool (install, restore, run, uninstall)
// Tests verify command string generation. The real SDK is exercised in dot-net.cli-smoke.cs.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace DotNet_
{
  [TestTag("DotNetCommands")]
  public class Tool_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Tool_Given_>();

    public static async Task BasicBuilder_Should_CreateSubcommandBuilders()
    {
      DotNetToolBuilder dotNetToolBuilder = DotNet.Tool();

      dotNetToolBuilder.ShouldNotBeNull();
      dotNetToolBuilder.Install("Some.Package").ShouldNotBeNull();
      dotNetToolBuilder.Restore().ShouldNotBeNull();
      dotNetToolBuilder.Run("my-tool").ShouldNotBeNull();
      dotNetToolBuilder.Uninstall("Some.Package").ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Install_Should_BuildBasicCommand()
    {
      string command = DotNet.Tool()
        .Install("Some.Package")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool install Some.Package");

      await Task.CompletedTask;
    }

    public static async Task InstallFluentConfiguration_Should_BuildCompleteCommand()
    {
      string command = DotNet.Tool()
        .Install("Some.Package")
        .WithLocation(ToolLocation.Local("./dotnet-tools.json"))
        .WithLocation(ToolLocation.Path("./tools"))
        .WithVersion("1.2.3")
        .WithConfigFile("./nuget.config")
        .WithFramework("net11.0")
        .WithArchitecture("x64")
        .WithSource("https://example.test/v3/index.json")
        .WithSource("https://example.test/extra.json")
        .WithPrerelease()
        .WithIgnoreFailedSources()
        .WithInteractive()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool install Some.Package --tool-path ./tools --version 1.2.3 --configfile ./nuget.config --framework net11.0 --arch x64 --add-source https://example.test/v3/index.json --add-source https://example.test/extra.json --prerelease --ignore-failed-sources --interactive");

      await Task.CompletedTask;
    }

    public static async Task InstallLocalAfterGlobal_Should_EmitLocalOnly()
    {
      string command = DotNet.Tool()
        .Install("Some.Package")
        .WithLocation(ToolLocation.Global())
        .WithLocation(ToolLocation.Local())
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool install Some.Package --local");

      await Task.CompletedTask;
    }

    public static async Task LocalBlankManifest_Should_ThrowArgumentException()
    {
      Should.Throw<ArgumentException>(() => ToolLocation.Local(" "));
      await Task.CompletedTask;
    }

    public static async Task InstallBlankOptionalValues_Should_OmitFlags()
    {
      string command = DotNet.Tool()
        .Install("Some.Package")
        .WithVersion("")
        .WithConfigFile("   ")
        .WithFramework("")
        .WithArchitecture(" ")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool install Some.Package");

      await Task.CompletedTask;
    }

    public static async Task InstallNullPackageId_Should_ThrowArgumentNullException()
    {
      ArgumentNullException argumentNullException = Should.Throw<ArgumentNullException>(() => DotNet.Tool().Install(null!));
      argumentNullException.ParamName.ShouldBe("packageId");

      await Task.CompletedTask;
    }

    public static async Task Restore_Should_BuildBasicCommand()
    {
      string command = DotNet.Tool()
        .Restore()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool restore");

      await Task.CompletedTask;
    }

    public static async Task RestoreFluentConfiguration_Should_BuildCompleteCommand()
    {
      string command = DotNet.Tool()
        .Restore()
        .WithConfigFile("./nuget.config")
        .WithToolManifest("./dotnet-tools.json")
        .WithSource("https://example.test/v3/index.json")
        .WithSource("https://example.test/extra.json")
        .WithIgnoreFailedSources()
        .WithInteractive()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool restore --configfile ./nuget.config --tool-manifest ./dotnet-tools.json --add-source https://example.test/v3/index.json --add-source https://example.test/extra.json --ignore-failed-sources --interactive");

      await Task.CompletedTask;
    }

    public static async Task RestoreBlankOptionalValues_Should_OmitFlags()
    {
      string command = DotNet.Tool()
        .Restore()
        .WithConfigFile(" ")
        .WithToolManifest("")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool restore");

      await Task.CompletedTask;
    }

    public static async Task Run_Should_BuildBasicCommand()
    {
      string command = DotNet.Tool()
        .Run("my-tool")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool run my-tool");

      await Task.CompletedTask;
    }

    public static async Task RunWithArguments_Should_AppendToolArguments()
    {
      string command = DotNet.Tool()
        .Run("my-tool")
        .WithArguments("--version", "--help")
        .WithArgument("extra")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool run my-tool -- --version --help extra");

      await Task.CompletedTask;
    }

    public static async Task RunNullCommandName_Should_ThrowArgumentNullException()
    {
      ArgumentNullException argumentNullException = Should.Throw<ArgumentNullException>(() => DotNet.Tool().Run(null!));
      argumentNullException.ParamName.ShouldBe("commandName");

      await Task.CompletedTask;
    }

    public static async Task Uninstall_Should_BuildBasicCommand()
    {
      string command = DotNet.Tool()
        .Uninstall("Some.Package")
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool uninstall Some.Package");

      await Task.CompletedTask;
    }

    public static async Task UninstallFluentConfiguration_Should_BuildCompleteCommand()
    {
      string command = DotNet.Tool()
        .Uninstall("Some.Package")
        .WithLocation(ToolLocation.Path("./tools"))
        .WithLocation(ToolLocation.Local("./dotnet-tools.json"))
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool uninstall Some.Package --local --tool-manifest ./dotnet-tools.json");

      await Task.CompletedTask;
    }

    public static async Task UninstallGlobalAfterLocal_Should_EmitGlobalOnly()
    {
      string command = DotNet.Tool()
        .Uninstall("Some.Package")
        .WithLocation(ToolLocation.Local("./dotnet-tools.json"))
        .WithLocation(ToolLocation.Global())
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool uninstall Some.Package --global");

      await Task.CompletedTask;
    }

    public static async Task UninstallNullPackageId_Should_ThrowArgumentNullException()
    {
      ArgumentNullException argumentNullException = Should.Throw<ArgumentNullException>(() => DotNet.Tool().Uninstall(null!));
      argumentNullException.ParamName.ShouldBe("packageId");

      await Task.CompletedTask;
    }

    public static async Task WorkingDirectoryAndEnvVars_Should_NotAppearInCommandString()
    {
      string command = DotNet.Tool()
        .WithWorkingDirectory("/tmp")
        .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
        .WithNoValidation()
        .Restore()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet tool restore");

      await Task.CompletedTask;
    }
  }
}
