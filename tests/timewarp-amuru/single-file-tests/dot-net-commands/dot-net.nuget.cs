#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for DotNet.NuGet() - validates the fluent API for NuGet operations
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: DotNet (the static class providing command builders)
// Action: NuGet (the method being tested)
// Tests verify command string generation for NuGet push and locals
// A stand-in dotnet checks the exact keys in the child so dropping them cannot satisfy the leak guards.
// The push api key test starts its own Activity and checks no tag or event on it carries either key (task 151).
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace DotNet_
{
  [TestTag("DotNetCommands")]
  public class NuGet_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<NuGet_Given_>();

    public static async Task BasicBuilder_Should_CreateBuilder()
    {
      DotNetNuGetBuilder nugetBuilderDotNetNuGetBuilder = DotNet.NuGet();

      nugetBuilderDotNetNuGetBuilder.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Push_Should_BuildPushCommand()
    {
      string command = DotNet.NuGet()
        .Push("package.nupkg")
        .WithSource("https://api.nuget.org/v3/index.json")
        .WithApiKey("test-key")
        .WithTimeout(300)
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet nuget push package.nupkg --source https://api.nuget.org/v3/index.json --timeout 300");

      await Task.CompletedTask;
    }

    public static async Task Locals_Should_BuildLocalsCommands()
    {
      DotNetNuGetLocalsBuilder dotNetNuGetLocalsBuilder = DotNet.NuGet().Locals();
      DotNetNuGetLocalsCommand dotNetNuGetLocalsCommand = dotNetNuGetLocalsBuilder.Clear(NuGetCacheType.HttpCache);
      string listCommand = dotNetNuGetLocalsBuilder.List(NuGetCacheType.GlobalPackages).Build().ToCommandString();

      dotNetNuGetLocalsCommand.Build().ToCommandString().ShouldBe("dotnet nuget locals http-cache --clear");
      listCommand.ShouldBe("dotnet nuget locals global-packages --list");

      await Task.CompletedTask;
    }

    public static async Task WorkingDirectoryAndEnvVars_Should_NotAppearInCommandString()
    {
      string command = DotNet.NuGet()
        .WithWorkingDirectory("/tmp")
        .WithEnvironmentVariable("NUGET_ENV", "test")
        .Locals().List(NuGetCacheType.All)
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet nuget locals all --list");

      await Task.CompletedTask;
    }

    public static async Task Push_Should_PassBothKeysToChild()
    {
      await CheckChildKeysAsync(() => DotNet.NuGet()
        .Push("package.nupkg")
        .WithApiKey(PushApiKey)
        .WithSymbolApiKey(SymbolApiKey)
        .Build());
    }

    private static async Task CheckChildKeysAsync(Func<CommandResult> build)
    {
      DirectoryInfo directoryInfo = Directory.CreateTempSubdirectory();
      string path = Path.Combine(directoryInfo.FullName, OperatingSystem.IsWindows() ? "dotnet.cmd" : "dotnet");
      try
      {
        string script = OperatingSystem.IsWindows()
          ? $"""
            @echo off
            if not "%NUGET_API_KEY%"=="{PushApiKey}" exit /b 1
            if "%2"=="push" if not "%NUGET_SYMBOL_API_KEY%"=="{SymbolApiKey}" exit /b 2
            echo matched
            """
          : $"""
            #!/bin/sh
            [ "$NUGET_API_KEY" = "{PushApiKey}" ] || exit 1
            [ "$2" != push ] || [ "$NUGET_SYMBOL_API_KEY" = "{SymbolApiKey}" ] || exit 2
            echo matched
            """;
        await File.WriteAllTextAsync(path, script);
        if (!OperatingSystem.IsWindows())
        {
          File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        }

        CliConfiguration.SetCommandPath("dotnet", path);
        CommandOutput commandOutput = await build().CaptureAsync();
        commandOutput.ExitCode.ShouldBe(0);
        commandOutput.Stdout.Trim().ShouldBe("matched");
      }
      finally
      {
        CliConfiguration.ClearCommandPath("dotnet");
        directoryInfo.Delete(true);
      }
    }

    public static async Task PushApiKeys_Should_NotAppearInAnyActivityTag()
    {
      using Activity activity = new("nuget-push-telemetry-test");
      activity.Start();

      CommandResult commandResult = DotNet.NuGet()
        .Push("package.nupkg")
        .WithSource("https://api.nuget.org/v3/index.json")
        .WithApiKey(PushApiKey)
        .WithSymbolApiKey(SymbolApiKey)
        .Build();

      commandResult.ToCommandString().ShouldNotContain(PushApiKey);
      commandResult.ToCommandString().ShouldNotContain(SymbolApiKey);

      foreach (KeyValuePair<string, object?> tagKeyValuePair in activity.TagObjects)
      {
        string text = tagKeyValuePair.Key + "=" + (tagKeyValuePair.Value?.ToString() ?? string.Empty);
        text.ShouldNotContain(PushApiKey);
        text.ShouldNotContain(SymbolApiKey);
      }

      foreach (ActivityEvent activityEvent in activity.Events)
      {
        foreach (KeyValuePair<string, object?> tagKeyValuePair in activityEvent.Tags)
        {
          string text = tagKeyValuePair.Key + "=" + (tagKeyValuePair.Value?.ToString() ?? string.Empty);
          text.ShouldNotContain(PushApiKey);
          text.ShouldNotContain(SymbolApiKey);
        }
      }

      activity.DisplayName.ShouldNotContain(PushApiKey);

      await Task.CompletedTask;
    }

    private const string PushApiKey = "oy2-push-key-must-not-leak";
    private const string SymbolApiKey = "oy2-symbol-key-must-not-leak";
  }
}
