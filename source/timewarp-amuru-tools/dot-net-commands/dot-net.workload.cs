#region Purpose
// Fluent builders for the `dotnet workload` verbs and the info and version flags.
#endregion

#region Design
// `workload --info` and `workload --version` are flags on `workload`, not subcommands,
// so those builders emit no verb after `workload`. Install and uninstall take workload ids
// as positionals before any option.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetWorkloadBuilder Workload()
  {
    return new DotNetWorkloadBuilder();
  }
}

public class DotNetWorkloadBuilder
{
  private CommandOptions CommandOptions = new();

  public DotNetWorkloadBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetWorkloadBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetWorkloadBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWorkloadInfoBuilder Info()
  {
    return new DotNetWorkloadInfoBuilder(CommandOptions);
  }

  public DotNetWorkloadVersionBuilder Version()
  {
    return new DotNetWorkloadVersionBuilder(CommandOptions);
  }

  public DotNetWorkloadInstallBuilder Install(params string[] workloadIds)
  {
    return new DotNetWorkloadInstallBuilder(workloadIds, CommandOptions);
  }

  public DotNetWorkloadListBuilder List()
  {
    return new DotNetWorkloadListBuilder(CommandOptions);
  }

  public DotNetWorkloadSearchBuilder Search()
  {
    return new DotNetWorkloadSearchBuilder(null, CommandOptions);
  }

  public DotNetWorkloadSearchBuilder Search(string searchString)
  {
    return new DotNetWorkloadSearchBuilder(searchString, CommandOptions);
  }

  public DotNetWorkloadUninstallBuilder Uninstall(params string[] workloadIds)
  {
    return new DotNetWorkloadUninstallBuilder(workloadIds, CommandOptions);
  }

  public DotNetWorkloadUpdateBuilder Update()
  {
    return new DotNetWorkloadUpdateBuilder(CommandOptions);
  }

  public DotNetWorkloadRepairBuilder Repair()
  {
    return new DotNetWorkloadRepairBuilder(CommandOptions);
  }

  public DotNetWorkloadCleanBuilder Clean()
  {
    return new DotNetWorkloadCleanBuilder(CommandOptions);
  }

  public DotNetWorkloadRestoreBuilder Restore()
  {
    return new DotNetWorkloadRestoreBuilder(null, CommandOptions);
  }

  public DotNetWorkloadRestoreBuilder Restore(string projectOrSolution)
  {
    return new DotNetWorkloadRestoreBuilder(projectOrSolution, CommandOptions);
  }

  public DotNetWorkloadConfigBuilder Config()
  {
    return new DotNetWorkloadConfigBuilder(CommandOptions);
  }
}

public class DotNetWorkloadInfoBuilder
{
  private CommandOptions CommandOptions;

  public DotNetWorkloadInfoBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetWorkloadInfoBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadInfoBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "--info" };
    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadVersionBuilder
{
  private CommandOptions CommandOptions;

  public DotNetWorkloadVersionBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetWorkloadVersionBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadVersionBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "--version" };
    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadInstallBuilder
{
  private readonly string[] WorkloadIds;
  private CommandOptions CommandOptions;
  private string? ConfigFile;
  private bool IncludePreview;
  private bool SkipManifestUpdate;
  private List<string> Sources = new();
  private string? Version;

  public DotNetWorkloadInstallBuilder(string[] workloadIds, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    WorkloadIds = workloadIds ?? throw new ArgumentNullException(nameof(workloadIds));
    CommandOptions = options;
  }

  public DotNetWorkloadInstallBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadInstallBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWorkloadInstallBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public DotNetWorkloadInstallBuilder WithIncludePreview()
  {
    IncludePreview = true;
    return this;
  }

  public DotNetWorkloadInstallBuilder WithSkipManifestUpdate()
  {
    SkipManifestUpdate = true;
    return this;
  }

  public DotNetWorkloadInstallBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetWorkloadInstallBuilder WithVersion(string version)
  {
    Version = version;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "install" };
    arguments.AddRange(WorkloadIds);

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
    }

    if (IncludePreview)
    {
      arguments.Add("--include-previews");
    }

    if (SkipManifestUpdate)
    {
      arguments.Add("--skip-manifest-update");
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
    }

    if (!string.IsNullOrWhiteSpace(Version))
    {
      arguments.Add("--version");
      arguments.Add(Version);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadListBuilder
{
  private CommandOptions CommandOptions;
  private string? Verbosity;

  public DotNetWorkloadListBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetWorkloadListBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadListBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWorkloadListBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "list" };

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadSearchBuilder
{
  private readonly string? SearchString;
  private CommandOptions CommandOptions;
  private string? Verbosity;

  public DotNetWorkloadSearchBuilder(string? searchString, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    SearchString = searchString;
    CommandOptions = options;
  }

  public DotNetWorkloadSearchBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadSearchBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWorkloadSearchBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "search" };

    if (!string.IsNullOrWhiteSpace(SearchString))
    {
      arguments.Add(SearchString);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadUninstallBuilder
{
  private readonly string[] WorkloadIds;
  private CommandOptions CommandOptions;

  public DotNetWorkloadUninstallBuilder(string[] workloadIds, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    WorkloadIds = workloadIds ?? throw new ArgumentNullException(nameof(workloadIds));
    CommandOptions = options;
  }

  public DotNetWorkloadUninstallBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadUninstallBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "uninstall" };
    arguments.AddRange(WorkloadIds);

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadUpdateBuilder
{
  private CommandOptions CommandOptions;
  private bool AdvertisingManifestsOnly;
  private string? ConfigFile;
  private bool DisableParallel;
  private bool FromPreviousSdk;
  private bool IncludePreview;
  private bool Interactive;
  private bool NoCache;
  private List<string> Sources = new();
  private string? TempDir;
  private string? Verbosity;

  public DotNetWorkloadUpdateBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetWorkloadUpdateBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithAdvertisingManifestsOnly()
  {
    AdvertisingManifestsOnly = true;
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithDisableParallel()
  {
    DisableParallel = true;
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithFromPreviousSdk()
  {
    FromPreviousSdk = true;
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithIncludePreview()
  {
    IncludePreview = true;
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithNoCache()
  {
    NoCache = true;
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithTempDir(string tempDir)
  {
    TempDir = tempDir;
    return this;
  }

  public DotNetWorkloadUpdateBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "update" };

    if (AdvertisingManifestsOnly)
    {
      arguments.Add("--advertising-manifests-only");
    }

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
    }

    if (DisableParallel)
    {
      arguments.Add("--disable-parallel");
    }

    if (FromPreviousSdk)
    {
      arguments.Add("--from-previous-sdk");
    }

    if (IncludePreview)
    {
      arguments.Add("--include-previews");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    if (NoCache)
    {
      arguments.Add("--no-cache");
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
    }

    if (!string.IsNullOrWhiteSpace(TempDir))
    {
      arguments.Add("--temp-dir");
      arguments.Add(TempDir);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadRepairBuilder
{
  private CommandOptions CommandOptions;
  private string? ConfigFile;
  private bool DisableParallel;
  private bool IgnoreFailedSources;
  private bool Interactive;
  private bool NoCache;
  private List<string> Sources = new();
  private string? TempDir;
  private string? Verbosity;

  public DotNetWorkloadRepairBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetWorkloadRepairBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadRepairBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWorkloadRepairBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public DotNetWorkloadRepairBuilder WithDisableParallel()
  {
    DisableParallel = true;
    return this;
  }

  public DotNetWorkloadRepairBuilder WithIgnoreFailedSources()
  {
    IgnoreFailedSources = true;
    return this;
  }

  public DotNetWorkloadRepairBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetWorkloadRepairBuilder WithNoCache()
  {
    NoCache = true;
    return this;
  }

  public DotNetWorkloadRepairBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetWorkloadRepairBuilder WithTempDir(string tempDir)
  {
    TempDir = tempDir;
    return this;
  }

  public DotNetWorkloadRepairBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "repair" };

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
    }

    if (DisableParallel)
    {
      arguments.Add("--disable-parallel");
    }

    if (IgnoreFailedSources)
    {
      arguments.Add("--ignore-failed-sources");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    if (NoCache)
    {
      arguments.Add("--no-cache");
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
    }

    if (!string.IsNullOrWhiteSpace(TempDir))
    {
      arguments.Add("--temp-dir");
      arguments.Add(TempDir);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadCleanBuilder
{
  private CommandOptions CommandOptions;
  private bool All;

  public DotNetWorkloadCleanBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetWorkloadCleanBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadCleanBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWorkloadCleanBuilder WithAll()
  {
    All = true;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "clean" };

    if (All)
    {
      arguments.Add("--all");
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadRestoreBuilder
{
  private readonly string? ProjectOrSolution;
  private CommandOptions CommandOptions;
  private string? ConfigFile;
  private bool DisableParallel;
  private bool IncludePreview;
  private bool Interactive;
  private bool NoCache;
  private List<string> Sources = new();
  private string? TempDir;
  private string? Verbosity;
  private string? Version;

  public DotNetWorkloadRestoreBuilder(string? projectOrSolution, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    ProjectOrSolution = projectOrSolution;
    CommandOptions = options;
  }

  public DotNetWorkloadRestoreBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithDisableParallel()
  {
    DisableParallel = true;
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithIncludePreview()
  {
    IncludePreview = true;
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithNoCache()
  {
    NoCache = true;
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithTempDir(string tempDir)
  {
    TempDir = tempDir;
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetWorkloadRestoreBuilder WithVersion(string version)
  {
    Version = version;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "restore" };

    if (!string.IsNullOrWhiteSpace(ProjectOrSolution))
    {
      arguments.Add(ProjectOrSolution);
    }

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
    }

    if (DisableParallel)
    {
      arguments.Add("--disable-parallel");
    }

    if (IncludePreview)
    {
      arguments.Add("--include-previews");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    if (NoCache)
    {
      arguments.Add("--no-cache");
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
    }

    if (!string.IsNullOrWhiteSpace(TempDir))
    {
      arguments.Add("--temp-dir");
      arguments.Add(TempDir);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    if (!string.IsNullOrWhiteSpace(Version))
    {
      arguments.Add("--version");
      arguments.Add(Version);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}

public class DotNetWorkloadConfigBuilder
{
  private CommandOptions CommandOptions;
  private string? UpdateMode;

  public DotNetWorkloadConfigBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetWorkloadConfigBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWorkloadConfigBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWorkloadConfigBuilder WithUpdateModeWorkloadSet()
  {
    UpdateMode = "workload-set";
    return this;
  }

  public DotNetWorkloadConfigBuilder WithUpdateModeManifests()
  {
    UpdateMode = "manifests";
    return this;
  }

  public DotNetWorkloadConfigBuilder WithUpdateMode(string updateMode)
  {
    UpdateMode = updateMode;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "workload", "config" };

    if (!string.IsNullOrWhiteSpace(UpdateMode))
    {
      arguments.Add("--update-mode");
      arguments.Add(UpdateMode);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions);
  }

  public async Task<int> RunAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> CaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().CaptureAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> PassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().PassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<CommandOutput> TtyPassthroughAsync(CancellationToken cancellationToken = default)
  {
    return await Build().TtyPassthroughAsync(cancellationToken).ConfigureAwait(false);
  }

  public async Task<string> SelectAsync(CancellationToken cancellationToken = default)
  {
    return await Build().SelectAsync(cancellationToken).ConfigureAwait(false);
  }
}
