#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for DotNet.UserSecrets() - validates the fluent API for managing user secrets
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: DotNet (the static class providing command builders)
// Action: UserSecrets (the method being tested)
// Tests verify command string generation for list operations
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace DotNet_
{
  [TestTag("DotNetCommands")]
  public class UserSecrets_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<UserSecrets_Given_>();

    public static async Task BasicBuilder_Should_CreateBuilder()
    {
      DotNetUserSecretsBuilder dotNetUserSecretsBuilder = DotNet.UserSecrets();

      dotNetUserSecretsBuilder.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task List_Should_BuildListCommand()
    {
      string command = DotNet.UserSecrets()
        .List()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet user-secrets list");

      await Task.CompletedTask;
    }

    public static async Task AllOptions_Should_IncludeAllOptions()
    {
      string command = DotNet.UserSecrets()
        .WithProject("MyApp.csproj")
        .WithId("my-app-secrets")
        .List()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet user-secrets list --project MyApp.csproj --id my-app-secrets");

      await Task.CompletedTask;
    }

    public static async Task WorkingDirectoryAndEnvVars_Should_NotAppearInCommandString()
    {
      string command = DotNet.UserSecrets()
        .WithWorkingDirectory("/tmp")
        .WithEnvironmentVariable("DOTNET_ENV", "test")
        .List()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet user-secrets list");

      await Task.CompletedTask;
    }

    public static async Task ListWithProject_Should_IncludeProjectOption()
    {
      string command = DotNet.UserSecrets()
        .WithProject("test.csproj")
        .List()
        .Build()
        .ToCommandString();

      command.ShouldBe("dotnet user-secrets list --project test.csproj");

      await Task.CompletedTask;
    }
  }
}
