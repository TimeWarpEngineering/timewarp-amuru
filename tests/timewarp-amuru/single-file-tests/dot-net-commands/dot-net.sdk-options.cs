#!/usr/bin/env -S dotnet --

#region Purpose
// Executes dotnet builders against the SDK pinned by the repo global.json.
#endregion

#region Design
// Empty targets exercise MSBuild argument parsing without compiling or restoring a real project.
// Template install and NuGet push accept arbitrary package names, including unknown flags.
// dev-certs reports only a generic usage error. Check exact option names in SDK help too.
// ProbeAsync uses single-word tokens only and refuses quoted input before appending the probe.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace DotNet_
{
  [TestTag("DotNetCommands")]
  [TestTag("DotNetSdkOptions")]
  public class SdkOptions_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<SdkOptions_Given_>();

    private const string Project = "probe.csproj";
    private const string Unknown = "--amuru-unknown-option";

    [Timeout(180000)]
    public static async Task MSBuild_Should_AcceptBuilderOptions()
    {
      string directory = CreatePinnedEmptyDirectory();
      try
      {
        WriteProbeProject(directory);
        await ExpectSuccessAsync(DotNet.Build(Project).WithWorkingDirectory(directory)
          .WithConfiguration("Release").WithFramework("net11.0").WithRuntime("linux-x64")
          .WithOutput("out").WithVerbosity(Verbosity.Minimal).WithTerminalLogger(TerminalLoggerMode.Off)
          .WithNoRestore().WithNoDependencies().WithNoIncremental().WithNoLogo().WithForce()
          .WithInteractive().WithProperty("Probe", "true").Build());
        await ExpectSuccessAsync(DotNet.Build(Project).WithWorkingDirectory(directory)
          .WithArchitecture("x64").WithOperatingSystem("linux").WithArtifactsPath("artifacts").Build());
        await ExpectSuccessAsync(DotNet.Clean(Project).WithWorkingDirectory(directory)
          .WithConfiguration("Release").WithFramework("net11.0").WithRuntime("linux-x64")
          .WithOutput("out").WithVerbosity(Verbosity.Minimal).WithNoLogo().WithProperty("Probe", "true").Build());
        await ExpectSuccessAsync(DotNet.Restore(Project).WithWorkingDirectory(directory)
          .WithRuntime("linux-x64").WithVerbosity(Verbosity.Minimal).WithTerminalLogger(TerminalLoggerMode.Off)
          .WithPackagesDirectory("packages").WithLockFilePath("packages.lock.json").WithLockedMode()
          .WithNoCache().WithNoDependencies().WithInteractive().WithForce().WithSources("feed", "other")
          .WithProperty("Probe", "true").Build());
        await ExpectSuccessAsync(DotNet.Pack(Project).WithWorkingDirectory(directory)
          .WithConfiguration("Release").WithRuntime("linux-x64").WithOutput("out")
          .WithVerbosity(Verbosity.Minimal).WithTerminalLogger(TerminalLoggerMode.Off)
          .WithVersionSuffix("preview").WithNoRestore().WithNoBuild().WithNoDependencies().WithNoLogo()
          .IncludeSymbols().IncludeSource().WithForce().WithInteractive().WithServiceable()
          .WithSource("feed").WithProperty("Probe", "true").Build());
        await ExpectSuccessAsync(DotNet.Pack(Project).WithWorkingDirectory(directory).WithArtifactsPath("artifacts").Build());
        await ExpectSuccessAsync(DotNet.Publish(Project).WithWorkingDirectory(directory)
          .WithConfiguration("Release").WithFramework("net11.0").WithRuntime("linux-x64")
          .WithOutput("out").WithVerbosity(Verbosity.Minimal).WithTerminalLogger(TerminalLoggerMode.Off)
          .WithManifest("manifest.xml").WithNoRestore().WithNoBuild().WithNoDependencies().WithNoLogo()
          .WithSelfContained().WithForce().WithInteractive().WithReadyToRun().WithSingleFile().WithTrimmed()
          .WithSources("feed", "other").WithProperty("Probe", "true").Build());
        await ExpectSuccessAsync(DotNet.Publish(Project).WithWorkingDirectory(directory)
          .WithArchitecture("x64").WithOperatingSystem("linux").WithNoSelfContained().WithArtifactsPath("artifacts").Build());
        await ExpectSuccessAsync(DotNet.Test().WithProject(Project).WithWorkingDirectory(directory)
          .WithConfiguration("Release").WithFramework("net11.0").WithRuntime("linux-x64")
          .WithOutput("out").WithVerbosity(Verbosity.Minimal).WithTerminalLogger(TerminalLoggerMode.Off)
          .WithFilter("Name=Probe").WithTestAdapterPath("adapters").WithResultsDirectory("results")
          .WithSettings("probe.runsettings").WithLogger("console").WithNoRestore().WithNoBuild()
          .WithNoLogo().WithBlame().WithCollect("XPlat Code Coverage").WithProperty("Probe", "true").Build());
        await ExpectSuccessAsync(DotNet.Test().WithProject(Project).WithWorkingDirectory(directory)
          .WithArchitecture("x64").WithOperatingSystem("linux").WithArtifactsPath("artifacts").WithArguments("--list-tests").Build());
        await ExpectSuccessAsync(DotNet.MsBuild(Project).WithWorkingDirectory(directory)
          .WithTarget("Build").WithProperty("Probe", "true").WithGetProperty("Probe").WithGetItem("Compile")
          .WithGetTargetResult("Build").WithVerbosity(Verbosity.Minimal).WithRestore().WithNoLogo()
          .WithNodeReuse(false).WithBinaryLog("probe.binlog").Build());
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    [Timeout(180000)]
    public static async Task Run_Should_AcceptOptionsAndForwardOnlyApplicationArguments()
    {
      string directory = CreatePinnedEmptyDirectory();
      try
      {
        WriteProbeProject(directory);
        await ExpectSuccessAsync(DotNet.Run().WithWorkingDirectory(directory).WithTarget(RunTarget.Project(Project))
          .WithConfiguration("Release").WithFramework("net11.0").WithRuntime("linux-x64")
          .WithNoRestore().WithNoBuild().WithVerbosity(Verbosity.Minimal).WithNoLaunchProfile()
          .WithInteractive().WithTerminalLogger(TerminalLoggerMode.Off).WithArtifactsPath("artifacts")
          .WithProperty("Probe", "true").Build());

        WriteClearedNuGetConfig(directory, directory);
        await File.WriteAllTextAsync(Path.Combine(directory, "probe.cs"),
          """
          return args is ["--amuru-unknown-option"] && Environment.GetEnvironmentVariable("PROBE") == "yes" ? 0 : 1;
          """);
        await ExpectSuccessAsync(DotNet.Run().WithWorkingDirectory(directory).WithTarget(RunTarget.File("probe.cs"))
          .WithNoCache().WithProcessEnvironmentVariable("PROBE", "yes").WithArguments(Unknown).Build());
        await ExpectSuccessAsync(DotNet.Run().WithWorkingDirectory(directory).WithTarget(RunTarget.Project(Project))
          .WithArchitecture("x64").WithOperatingSystem("linux").WithLaunchProfile("Probe").Build());
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    private static void WriteProbeProject(string directory)
    {
      File.WriteAllText(Path.Combine(directory, Project),
        """
        <Project>
          <PropertyGroup>
            <TargetFramework>net11.0</TargetFramework>
            <RunCommand>dotnet</RunCommand>
            <RunArguments>--version</RunArguments>
          </PropertyGroup>
          <Target Name="Restore" />
          <Target Name="Build" />
          <Target Name="Rebuild" />
          <Target Name="Clean" />
          <Target Name="Pack" />
          <Target Name="Publish" />
          <Target Name="VSTest" />
          <Target Name="ComputeRunArguments" />
        </Project>
        """);
    }

    private static async Task ExpectSuccessAsync(CommandResult commandResult)
    {
      CommandOutput commandOutput = await commandResult.CaptureAsync();
      commandOutput.ExitCode.ShouldBe(0, $"{commandResult.ToCommandString()}\n{commandOutput.Combined}");
    }

    [Timeout(180000)]
    public static async Task Parsers_Should_RejectOnlyInventedOption()
    {
      string directory = CreatePinnedEmptyDirectory();
      try
      {
        WriteProbeProject(directory);
        WriteClearedNuGetConfig(directory, directory);
        CommandResult[] commands =
        [
          DotNet.AddPackage("Probe").WithProject(Project).WithFramework("net11.0").WithVersion("1.0.0")
            .WithPackageDirectory("packages").WithNoRestore().WithPrerelease().WithInteractive().WithSources("feed", "other").Build(),
          DotNet.Format(Project).WithSeverity("warn").WithExclude("obj").WithVerifyNoChanges().Build(),
          DotNet.New().List("console").Build(),
          DotNet.Tool().Install("Probe").WithLocation(ToolLocation.Local("manifest.json")).WithVersion("1.0.0")
            .WithConfigFile("nuget.config").WithPrerelease().WithIgnoreFailedSources().WithInteractive()
            .WithSource("feed").WithFramework("net11.0").WithArchitecture("x64").Build(),
          DotNet.Tool().Install("Probe").WithLocation(ToolLocation.Global()).Build(),
          DotNet.Tool().Install("Probe").WithLocation(ToolLocation.Path("tools")).Build(),
          DotNet.Tool().Uninstall("Probe").WithLocation(ToolLocation.Local("manifest.json")).Build(),
          DotNet.Tool().Uninstall("Probe").WithLocation(ToolLocation.Global()).Build(),
          DotNet.Tool().Uninstall("Probe").WithLocation(ToolLocation.Path("tools")).Build(),
          DotNet.Tool().Restore().WithConfigFile("nuget.config").WithToolManifest("manifest.json")
            .WithIgnoreFailedSources().WithInteractive().WithSource("feed").Build(),
          DotNet.NuGet().Locals().List(NuGetCacheType.All).Build(),
          DotNet.NuGet().Locals().Clear(NuGetCacheType.HttpCache).Build(),
          DotNet.UserSecrets().WithProject(Project).List().Build(),
          DotNet.UserSecrets().WithId("probe").List().Build(),
          DotNet.New("console").WithName("Probe").WithOutput("out").WithProject(Project)
            .WithVerbosity(Verbosity.Minimal).WithDryRun().WithForce().WithNoUpdateCheck()
            .WithDiagnostics().WithTemplateArgs("--framework", "net11.0").Build()
        ];
        foreach (CommandResult commandResult in commands)
        {
          CommandOutput commandOutput = await ProbeAsync(directory, commandResult, Unknown);
          string context = $"{commandResult.ToCommandString()}\n{commandOutput.Combined}";
          commandOutput.Success.ShouldBeFalse(context);
          string[] errors = commandOutput.Combined.Split('\n', StringSplitOptions.TrimEntries)
            .Where(line => line.StartsWith("Unrecognized", StringComparison.Ordinal)
              || line.Contains("is not a valid option", StringComparison.Ordinal))
            .Distinct().ToArray();
          errors.Length.ShouldBe(1, context);
          errors[0].ShouldContain($"'{Unknown}'");
        }
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    private static Task<CommandOutput> ProbeAsync(string directory, CommandResult commandResult, string option)
    {
      string text = commandResult.ToCommandString();
      text.ShouldStartWith("dotnet ");
      text.ShouldNotContain("\"");
      return DotNet.Builder().WithArguments(text.Split(' ')[1..]).WithArguments(option)
        .WithWorkingDirectory(directory).WithEnvironmentVariable("DOTNET_CLI_UI_LANGUAGE", "en")
        .WithEnvironmentVariable("DOTNET_CLI_HOME", directory)
        .WithEnvironmentVariable("DOTNET_NOLOGO", "1")
        .WithEnvironmentVariable("NUGET_HTTP_CACHE_PATH", Path.Combine(directory, "http-cache"))
        .Build().CaptureAsync();
    }

    [Timeout(120000)]
    public static async Task Host_Should_AcceptInformationFlags()
    {
      await ExpectSuccessAsync(DotNet.WithVersion().Build());
      await ExpectSuccessAsync(DotNet.WithInfo().Build());
      await ExpectSuccessAsync(DotNet.WithListSdks().Build());
      await ExpectSuccessAsync(DotNet.WithListRuntimes().Build());
    }

    [Timeout(180000)]
    public static async Task VariadicCommandsAndCertificates_Should_RecognizeBuilderOptions()
    {
      string directory = CreatePinnedEmptyDirectory();
      try
      {
        CommandResult[] commands =
        [
          DotNet.New().Install("Probe").Build(),
          DotNet.New().Uninstall("Probe").Build(),
          DotNet.NuGet().Push("probe.nupkg").WithSource("feed").WithSymbolSource("symbols")
            .WithTimeout(30).WithApiKey("probe").WithSymbolApiKey("probe").WithDisableBuffering()
            .WithNoSymbols().WithNoServiceEndpoint().WithInteractive().WithSkipDuplicate().WithConfigFile("nuget.config").Build(),
          DotNet.DevCerts().Https().WithCheck().WithClean().WithTrust().WithExportPath("probe.pem")
            .WithFormat("Pem").WithPassword("probe").WithNoPassword().WithVerbose().WithQuiet().Build()
        ];
        foreach (CommandResult commandResult in commands)
        {
          CommandOutput helpCommandOutput = await ProbeAsync(directory, commandResult, "--help");
          helpCommandOutput.ExitCode.ShouldBe(0, helpCommandOutput.Combined);
          string[] tokens = commandResult.ToCommandString().Split(' ');
          helpCommandOutput.Combined.ShouldContain(tokens[1] == "nuget" ? "XPlat push" : $"{tokens[1]} {tokens[2]}");
          string[] words = helpCommandOutput.Combined.Split([' ', '\t', '\r', '\n', ','], StringSplitOptions.RemoveEmptyEntries);
          foreach (string flag in tokens.Where(token => token.StartsWith("--", StringComparison.Ordinal)))
          {
            words.ShouldContain(flag);
          }

          words.ShouldNotContain(Unknown);
        }

        CommandOutput rejectedCommandOutput = await ProbeAsync(directory, commands[^1], Unknown);
        rejectedCommandOutput.Success.ShouldBeFalse();
        rejectedCommandOutput.Combined.ShouldContain("Specify --help");
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    [Timeout(60000)]
    public static async Task ToolRun_Should_ReportMissingCommand()
    {
      string directory = CreatePinnedEmptyDirectory();
      try
      {
        CommandResult commandResult = DotNet.Tool()
          .WithWorkingDirectory(directory)
          .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
          .WithEnvironmentVariable("DOTNET_NOLOGO", "1")
          .WithEnvironmentVariable("DOTNET_CLI_UI_LANGUAGE", "en")
          .Run("not-a-real-tool").WithArguments(Unknown)
          .Build();

        commandResult.ToCommandString().ShouldBe($"dotnet tool run not-a-real-tool -- {Unknown}");

        CommandOutput commandOutput = await commandResult.CaptureAsync();
        commandOutput.Success.ShouldBeFalse();
        commandOutput.Combined.ShouldContain("Cannot find a tool in the manifest file that has a command named 'not-a-real-tool'");
      }
      finally
      {
        Directory.Delete(directory, recursive: true);
      }
    }

    private static string CreatePinnedEmptyDirectory()
    {
      string directory = Directory.CreateTempSubdirectory("amuru-cli-smoke-").FullName;
      File.Copy(Path.Combine(FindRepoRoot(), "global.json"), Path.Combine(directory, "global.json"));
      return directory;
    }

    private static string WriteClearedNuGetConfig(string directory, string sourceDirectory)
    {
      string configPath = Path.Combine(directory, "nuget.config");
      File.WriteAllText(
        configPath,
        "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n"
        + "<configuration>\n"
        + "  <packageSources>\n"
        + "    <clear />\n"
        + "    <add key=\"local\" value=\"" + System.Security.SecurityElement.Escape(sourceDirectory) + "\" />\n"
        + "  </packageSources>\n"
        + "</configuration>\n");
      return configPath;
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
