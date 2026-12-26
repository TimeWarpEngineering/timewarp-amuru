#!/usr/bin/env -S dotnet --

#region Purpose
// Proves each newly covered dotnet builder reports a failing command by default and throws under WithZeroExitCodeValidation.
#endregion

#region Design
// Each case is a read-only SDK failure in an empty directory that copies global.json.
// Strict validation is set on the leaf builder so a copied options instance must be replaceable.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace DotNet_
{
  [TestTag("DotNetCommands")]
  public class Validation_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Validation_Given_>();

    [Timeout(60000)]
    public static async Task BaseBuilder_Should_ReportFailureUnlessZeroExitValidation()
    {
      await AssertValidationAsync(static (directory, strict) =>
      {
        DotNetBuilder dotNetBuilder = DotNet.Builder()
          .WithArguments("not-a-command")
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
          .WithEnvironmentVariable("DOTNET_NOLOGO", "1");
        if (strict)
        {
          dotNetBuilder = dotNetBuilder.WithZeroExitCodeValidation();
        }

        return dotNetBuilder.Build();
      });
    }

    [Timeout(60000)]
    public static async Task DevCerts_Should_ReportFailureUnlessZeroExitValidation()
    {
      await AssertValidationAsync(static (directory, strict) =>
      {
        DotNetDevCertsHttpsBuilder dotNetDevCertsHttpsBuilder = DotNet.DevCerts()
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
          .WithEnvironmentVariable("DOTNET_NOLOGO", "1")
          .Https()
          .WithFormat("nope");
        if (strict)
        {
          dotNetDevCertsHttpsBuilder = dotNetDevCertsHttpsBuilder.WithZeroExitCodeValidation();
        }

        return dotNetDevCertsHttpsBuilder.Build();
      });
    }

    [Timeout(60000)]
    public static async Task NuGet_Should_ReportFailureUnlessZeroExitValidation()
    {
      await AssertValidationAsync(static (directory, strict) =>
      {
        DotNetNuGetPushBuilder dotNetNuGetPushBuilder = DotNet.NuGet()
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
          .WithEnvironmentVariable("DOTNET_NOLOGO", "1")
          .Push("missing.nupkg")
          .WithSource(directory);
        if (strict)
        {
          dotNetNuGetPushBuilder = dotNetNuGetPushBuilder.WithZeroExitCodeValidation();
        }

        return dotNetNuGetPushBuilder.Build();
      });
    }

    [Timeout(60000)]
    public static async Task UserSecrets_Should_ReportFailureUnlessZeroExitValidation()
    {
      await AssertValidationAsync(static (directory, strict) =>
      {
        DotNetUserSecretsListBuilder dotNetUserSecretsListBuilder = DotNet.UserSecrets()
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
          .WithEnvironmentVariable("DOTNET_NOLOGO", "1")
          .List();
        if (strict)
        {
          dotNetUserSecretsListBuilder = dotNetUserSecretsListBuilder.WithZeroExitCodeValidation();
        }

        return dotNetUserSecretsListBuilder.Build();
      });
    }

    [Timeout(120000)]
    public static async Task New_Should_ReportFailureUnlessZeroExitValidation()
    {
      await AssertValidationAsync(static (directory, strict) =>
      {
        DotNetNewListBuilder dotNetNewListBuilder = DotNet.New()
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
          .WithEnvironmentVariable("DOTNET_NOLOGO", "1")
          .List("NotARealTemplateXYZ");
        if (strict)
        {
          dotNetNewListBuilder = dotNetNewListBuilder.WithZeroExitCodeValidation();
        }

        return dotNetNewListBuilder.Build();
      });
    }

    [Timeout(60000)]
    public static async Task Tool_Should_ReportFailureUnlessZeroExitValidation()
    {
      await AssertValidationAsync(static (directory, strict) =>
      {
        DotNetToolRunBuilder dotNetToolRunBuilder = DotNet.Tool()
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
          .WithEnvironmentVariable("DOTNET_NOLOGO", "1")
          .Run("missing-tool-185");
        if (strict)
        {
          dotNetToolRunBuilder = dotNetToolRunBuilder.WithZeroExitCodeValidation();
        }

        return dotNetToolRunBuilder.Build();
      });
    }

    [Timeout(60000)]
    public static async Task UserSecretsParent_Should_PassValidationToChildCreatedAfterIt()
    {
      await AssertValidationAsync(static (directory, strict) =>
      {
        DotNetUserSecretsBuilder dotNetUserSecretsBuilder = DotNet.UserSecrets()
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
          .WithEnvironmentVariable("DOTNET_NOLOGO", "1");
        if (strict)
        {
          dotNetUserSecretsBuilder = dotNetUserSecretsBuilder.WithZeroExitCodeValidation();
        }

        return dotNetUserSecretsBuilder.List().Build();
      });
    }

    [Timeout(60000)]
    public static async Task NoValidationAfterStrict_Should_RestoreReportedFailure()
    {
      string directory = CreatePinnedEmptyDirectory();
      try
      {
        CommandOutput commandOutput = await DotNet.UserSecrets()
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
          .WithEnvironmentVariable("DOTNET_NOLOGO", "1")
          .List()
          .WithZeroExitCodeValidation()
          .WithNoValidation()
          .Build()
          .CaptureAsync();

        commandOutput.Success.ShouldBeFalse();
        commandOutput.ExitCode.ShouldNotBe(0);
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    private static async Task AssertValidationAsync(Func<string, bool, CommandResult> create)
    {
      ArgumentNullException.ThrowIfNull(create);
      string directory = CreatePinnedEmptyDirectory();
      try
      {
        CommandOutput commandOutput = await create(directory, false).CaptureAsync();
        commandOutput.Success.ShouldBeFalse();
        commandOutput.ExitCode.ShouldNotBe(0);

        await Should.ThrowAsync<CliWrap.Exceptions.CommandExecutionException>(async () =>
          await create(directory, true).CaptureAsync());
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    private static string CreatePinnedEmptyDirectory()
    {
      string directory = Directory.CreateTempSubdirectory("amuru-validation-").FullName;
      File.Copy(Path.Combine(FindRepoRoot(), "global.json"), Path.Combine(directory, "global.json"));
      return directory;
    }

    private static string FindRepoRoot()
    {
      DirectoryInfo? directoryInfo = new(Directory.GetCurrentDirectory());
      while (directoryInfo is not null)
      {
        if (File.Exists(Path.Combine(directoryInfo.FullName, "global.json"))
          && File.Exists(Path.Combine(directoryInfo.FullName, "timewarp-amuru.slnx")))
        {
          return directoryInfo.FullName;
        }

        directoryInfo = directoryInfo.Parent;
      }

      throw new InvalidOperationException(
        "The repo root (global.json and timewarp-amuru.slnx) was not found above the working directory.");
    }
  }
}
