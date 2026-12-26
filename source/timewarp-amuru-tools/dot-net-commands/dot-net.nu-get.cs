#region Purpose
// Fluent builders for dotnet nuget subcommands.
#endregion

#region Design
// The SDK reads NUGET_API_KEY and NUGET_SYMBOL_API_KEY from the child environment so keys stay out of process listings.
#endregion

namespace TimeWarp.Amuru;

public enum NuGetCacheType
{
  All,

  HttpCache,

  GlobalPackages,

  Temp
}

public static partial class DotNet
{
  public static DotNetNuGetBuilder NuGet()
  {
    return new DotNetNuGetBuilder();
  }
}

public class DotNetNuGetBuilder
{
  private CommandOptions CommandOptions = new();

  public DotNetNuGetBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetNuGetBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetNuGetBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetPushBuilder Push(string packagePath)
  {
    return new DotNetNuGetPushBuilder(packagePath, CommandOptions);
  }

  public DotNetNuGetLocalsBuilder Locals()
  {
    return new DotNetNuGetLocalsBuilder(CommandOptions);
  }
}

public class DotNetNuGetPushBuilder
{
  private readonly string PackagePath;
  private CommandOptions CommandOptions;
  private string? Source;
  private string? SymbolSource;
  private int? Timeout;
  private bool DisableBuffering;
  private bool NoSymbols;
  private bool NoServiceEndpoint;
  private bool Interactive;
  private bool SkipDuplicate;
  private string? ConfigFile;

  public DotNetNuGetPushBuilder(string packagePath, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackagePath = packagePath ?? throw new ArgumentNullException(nameof(packagePath));
    CommandOptions = options;
  }

  public DotNetNuGetPushBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetPushBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetPushBuilder WithSource(string source)
  {
    Source = source;
    return this;
  }

  public DotNetNuGetPushBuilder WithSymbolSource(string symbolSource)
  {
    SymbolSource = symbolSource;
    return this;
  }

  public DotNetNuGetPushBuilder WithTimeout(int timeout)
  {
    Timeout = timeout;
    return this;
  }

  public DotNetNuGetPushBuilder WithApiKey(string apiKey)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable("NUGET_API_KEY", apiKey);
    return this;
  }

  public DotNetNuGetPushBuilder WithSymbolApiKey(string symbolApiKey)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable("NUGET_SYMBOL_API_KEY", symbolApiKey);
    return this;
  }

  public DotNetNuGetPushBuilder WithDisableBuffering()
  {
    DisableBuffering = true;
    return this;
  }

  public DotNetNuGetPushBuilder WithNoSymbols()
  {
    NoSymbols = true;
    return this;
  }

  public DotNetNuGetPushBuilder WithNoServiceEndpoint()
  {
    NoServiceEndpoint = true;
    return this;
  }

  public DotNetNuGetPushBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetNuGetPushBuilder WithSkipDuplicate()
  {
    SkipDuplicate = true;
    return this;
  }

  public DotNetNuGetPushBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "push", PackagePath };

    if (!string.IsNullOrWhiteSpace(Source))
    {
      arguments.Add("--source");
      arguments.Add(Source);
    }

    if (!string.IsNullOrWhiteSpace(SymbolSource))
    {
      arguments.Add("--symbol-source");
      arguments.Add(SymbolSource);
    }

    if (Timeout.HasValue)
    {
      arguments.Add("--timeout");
      arguments.Add(Timeout.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
    }

    if (DisableBuffering)
    {
      arguments.Add("--disable-buffering");
    }

    if (NoSymbols)
    {
      arguments.Add("--no-symbols");
    }

    if (NoServiceEndpoint)
    {
      arguments.Add("--no-service-endpoint");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    if (SkipDuplicate)
    {
      arguments.Add("--skip-duplicate");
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

public class DotNetNuGetLocalsBuilder
{
  private CommandOptions CommandOptions;
  private NuGetCacheType? ClearCacheTypeNuGetCacheType;
  private NuGetCacheType? ListCacheTypeNuGetCacheType;

  public DotNetNuGetLocalsBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetNuGetLocalsBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetLocalsBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetLocalsBuilder Clear([TypeStemIdentifier("Shipped public API name")] NuGetCacheType cacheType)
  {
    ClearCacheTypeNuGetCacheType = cacheType;
    return this;
  }

  public DotNetNuGetLocalsBuilder List([TypeStemIdentifier("Shipped public API name")] NuGetCacheType cacheType)
  {
    ListCacheTypeNuGetCacheType = cacheType;
    return this;
  }

  private static string GetCacheTypeString(NuGetCacheType nuGetCacheType)
  {
    return nuGetCacheType switch
    {
      NuGetCacheType.All => "all",
      NuGetCacheType.HttpCache => "http-cache",
      NuGetCacheType.GlobalPackages => "global-packages",
      NuGetCacheType.Temp => "temp",
      _ => throw new ArgumentOutOfRangeException(nameof(nuGetCacheType), nuGetCacheType, null)
    };
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "locals" };

    if (ClearCacheTypeNuGetCacheType.HasValue)
    {
      arguments.Add(GetCacheTypeString(ClearCacheTypeNuGetCacheType.Value));
      arguments.Add("--clear");
    }
    else if (ListCacheTypeNuGetCacheType.HasValue)
    {
      arguments.Add(GetCacheTypeString(ListCacheTypeNuGetCacheType.Value));
      arguments.Add("--list");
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
