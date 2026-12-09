#region Purpose
// Fluent builder for dotnet watch.
#endregion

#region Design
// Include, exclude, and property flags are omitted. dotnet watch does not define them and ignores those arguments.
// Run, test, and build builders forward validation to the parent. Build reads options after that update.
// The target framework method is WithFramework, matching the other dotnet builders.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetWatchBuilder Watch()
  {
    return new DotNetWatchBuilder();
  }
}

public class DotNetWatchBuilder
{
  private CommandOptions CommandOptions = new();
  private string? Project;
  private bool Quiet;
  private bool Verbose;
  private bool List;
  private bool NoRestore;
  private bool NoLaunchProfile;
  private bool NoHotReload;
  private bool NoBuild;
  private string? TargetFramework;
  private string? Configuration;
  private string? Runtime;
  private string? Verbosity;
  private string? LaunchProfile;
  private List<string> AdditionalArguments = new();

  public DotNetWatchBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetWatchBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetWatchBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetWatchBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetWatchBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetWatchBuilder WithQuiet()
  {
    Quiet = true;
    return this;
  }

  public DotNetWatchBuilder WithVerbose()
  {
    Verbose = true;
    return this;
  }

  public DotNetWatchBuilder WithList()
  {
    List = true;
    return this;
  }

  public DotNetWatchBuilder WithNoRestore()
  {
    NoRestore = true;
    return this;
  }

  public DotNetWatchBuilder WithNoLaunchProfile()
  {
    NoLaunchProfile = true;
    return this;
  }

  public DotNetWatchBuilder WithNoHotReload()
  {
    NoHotReload = true;
    return this;
  }

  public DotNetWatchBuilder WithNoBuild()
  {
    NoBuild = true;
    return this;
  }

  public DotNetWatchBuilder WithFramework(string framework)
  {
    TargetFramework = framework;
    return this;
  }

  public DotNetWatchBuilder WithConfiguration(string configuration)
  {
    Configuration = configuration;
    return this;
  }

  public DotNetWatchBuilder WithRuntime(string runtime)
  {
    Runtime = runtime;
    return this;
  }

  public DotNetWatchBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetWatchBuilder WithLaunchProfile(string launchProfile)
  {
    LaunchProfile = launchProfile;
    return this;
  }

  public DotNetWatchBuilder WithArguments(params string[] arguments)
  {
    AdditionalArguments.AddRange(arguments);
    return this;
  }

  public DotNetWatchBuilder WithArgument(string argument)
  {
    AdditionalArguments.Add(argument);
    return this;
  }

  public DotNetWatchRunBuilder Run()
  {
    return new DotNetWatchRunBuilder(this);
  }

  public DotNetWatchTestBuilder Test()
  {
    return new DotNetWatchTestBuilder(this);
  }

  public DotNetWatchBuildBuilder Build()
  {
    return new DotNetWatchBuildBuilder(this);
  }

  internal List<string> BuildBaseArguments()
  {
    List<string> arguments = new() { "watch" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    if (Quiet)
    {
      arguments.Add("--quiet");
    }

    if (Verbose)
    {
      arguments.Add("--verbose");
    }

    if (List)
    {
      arguments.Add("--list");
    }

    if (NoRestore)
    {
      arguments.Add("--no-restore");
    }

    if (NoLaunchProfile)
    {
      arguments.Add("--no-launch-profile");
    }

    if (NoHotReload)
    {
      arguments.Add("--no-hot-reload");
    }

    if (NoBuild)
    {
      arguments.Add("--no-build");
    }

    if (!string.IsNullOrWhiteSpace(TargetFramework))
    {
      arguments.Add("--framework");
      arguments.Add(TargetFramework);
    }

    if (!string.IsNullOrWhiteSpace(Configuration))
    {
      arguments.Add("--configuration");
      arguments.Add(Configuration);
    }

    if (!string.IsNullOrWhiteSpace(Runtime))
    {
      arguments.Add("--runtime");
      arguments.Add(Runtime);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    if (!string.IsNullOrWhiteSpace(LaunchProfile))
    {
      arguments.Add("--launch-profile");
      arguments.Add(LaunchProfile);
    }

    return arguments;
  }

  internal CommandOptions GetOptions() => CommandOptions;
  internal List<string> GetAdditionalArguments() => AdditionalArguments;
}

public class DotNetWatchRunBuilder
{
  private readonly DotNetWatchBuilder DotNetWatchBuilder;

  public DotNetWatchRunBuilder([TypeStemIdentifier("Shipped public API name")] DotNetWatchBuilder watchBuilder)
  {
    DotNetWatchBuilder = watchBuilder;
  }

  public DotNetWatchRunBuilder WithNoValidation()
  {
    DotNetWatchBuilder.WithNoValidation();
    return this;
  }

  public DotNetWatchRunBuilder WithZeroExitCodeValidation()
  {
    DotNetWatchBuilder.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = DotNetWatchBuilder.BuildBaseArguments();
    arguments.Add("run");
    arguments.AddRange(DotNetWatchBuilder.GetAdditionalArguments());

    return Shell.Run("dotnet", arguments.ToArray(), DotNetWatchBuilder.GetOptions());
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

public class DotNetWatchTestBuilder
{
  private readonly DotNetWatchBuilder DotNetWatchBuilder;

  public DotNetWatchTestBuilder([TypeStemIdentifier("Shipped public API name")] DotNetWatchBuilder watchBuilder)
  {
    DotNetWatchBuilder = watchBuilder;
  }

  public DotNetWatchTestBuilder WithNoValidation()
  {
    DotNetWatchBuilder.WithNoValidation();
    return this;
  }

  public DotNetWatchTestBuilder WithZeroExitCodeValidation()
  {
    DotNetWatchBuilder.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = DotNetWatchBuilder.BuildBaseArguments();
    arguments.Add("test");
    arguments.AddRange(DotNetWatchBuilder.GetAdditionalArguments());

    return Shell.Run("dotnet", arguments.ToArray(), DotNetWatchBuilder.GetOptions());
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

public class DotNetWatchBuildBuilder
{
  private readonly DotNetWatchBuilder DotNetWatchBuilder;

  public DotNetWatchBuildBuilder([TypeStemIdentifier("Shipped public API name")] DotNetWatchBuilder watchBuilder)
  {
    DotNetWatchBuilder = watchBuilder;
  }

  public DotNetWatchBuildBuilder WithNoValidation()
  {
    DotNetWatchBuilder.WithNoValidation();
    return this;
  }

  public DotNetWatchBuildBuilder WithZeroExitCodeValidation()
  {
    DotNetWatchBuilder.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = DotNetWatchBuilder.BuildBaseArguments();
    arguments.Add("build");
    arguments.AddRange(DotNetWatchBuilder.GetAdditionalArguments());

    return Shell.Run("dotnet", arguments.ToArray(), DotNetWatchBuilder.GetOptions());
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
