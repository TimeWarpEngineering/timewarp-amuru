#region Purpose
// Fluent builders for dotnet nuget subcommands.
#endregion

#region Design
// nuget why takes the project as a positional argument before the package id.
// nuget delete does not accept --configfile. WithNonInteractive emits --non-interactive so a captured delete does not wait on the confirmation prompt.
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

public partial class DotNetNuGetBuilder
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

  public DotNetNuGetDeleteBuilder Delete(string packageName, string version)
  {
    return new DotNetNuGetDeleteBuilder(packageName, version, CommandOptions);
  }

  public DotNetNuGetListSourceBuilder ListSources()
  {
    return new DotNetNuGetListSourceBuilder(CommandOptions);
  }

  public DotNetNuGetAddSourceBuilder AddSource(string source)
  {
    return new DotNetNuGetAddSourceBuilder(source, CommandOptions);
  }

  public DotNetNuGetRemoveSourceBuilder RemoveSource(string name)
  {
    return new DotNetNuGetRemoveSourceBuilder(name, CommandOptions);
  }

  public DotNetNuGetUpdateSourceBuilder UpdateSource(string name)
  {
    return new DotNetNuGetUpdateSourceBuilder(name, CommandOptions);
  }

  public DotNetNuGetEnableSourceBuilder EnableSource(string name)
  {
    return new DotNetNuGetEnableSourceBuilder(name, CommandOptions);
  }

  public DotNetNuGetDisableSourceBuilder DisableSource(string name)
  {
    return new DotNetNuGetDisableSourceBuilder(name, CommandOptions);
  }

  public DotNetNuGetLocalsBuilder Locals()
  {
    return new DotNetNuGetLocalsBuilder(CommandOptions);
  }

  public DotNetNuGetWhyBuilder Why(string packageName)
  {
    return new DotNetNuGetWhyBuilder(packageName, CommandOptions);
  }
}

public class DotNetNuGetPushBuilder
{
  private readonly string PackagePath;
  private CommandOptions CommandOptions;
  private string? Source;
  private string? SymbolSource;
  private int? Timeout;
  private string? ApiKey;
  private string? SymbolApiKey;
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
    ApiKey = apiKey;
    return this;
  }

  public DotNetNuGetPushBuilder WithSymbolApiKey(string symbolApiKey)
  {
    SymbolApiKey = symbolApiKey;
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

    if (!string.IsNullOrWhiteSpace(ApiKey))
    {
      arguments.Add("--api-key");
      arguments.Add(ApiKey);
    }

    if (!string.IsNullOrWhiteSpace(SymbolApiKey))
    {
      arguments.Add("--symbol-api-key");
      arguments.Add(SymbolApiKey);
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

public class DotNetNuGetDeleteBuilder
{
  private readonly string PackageName;
  private readonly string Version;
  private CommandOptions CommandOptions;
  private string? Source;
  private string? ApiKey;
  private bool Interactive;
  private bool NonInteractive;

  public DotNetNuGetDeleteBuilder(string packageName, string version, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
    Version = version ?? throw new ArgumentNullException(nameof(version));
    CommandOptions = options;
  }

  public DotNetNuGetDeleteBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetDeleteBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetDeleteBuilder WithSource(string source)
  {
    Source = source;
    return this;
  }

  public DotNetNuGetDeleteBuilder WithApiKey(string apiKey)
  {
    ApiKey = apiKey;
    return this;
  }

  public DotNetNuGetDeleteBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetNuGetDeleteBuilder WithNonInteractive()
  {
    NonInteractive = true;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "delete", PackageName, Version };

    if (!string.IsNullOrWhiteSpace(Source))
    {
      arguments.Add("--source");
      arguments.Add(Source);
    }

    if (!string.IsNullOrWhiteSpace(ApiKey))
    {
      arguments.Add("--api-key");
      arguments.Add(ApiKey);
    }

    if (Interactive && NonInteractive)
    {
      throw new InvalidOperationException(
        "WithInteractive and WithNonInteractive cannot be used together.");
    }

    if (NonInteractive)
    {
      arguments.Add("--non-interactive");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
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

public class DotNetNuGetListSourceBuilder
{
  private CommandOptions CommandOptions;
  private string? Format;
  private string? ConfigFile;

  public DotNetNuGetListSourceBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetNuGetListSourceBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetListSourceBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetListSourceBuilder WithFormat(string format)
  {
    Format = format;
    return this;
  }

  public DotNetNuGetListSourceBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "list", "source" };

    if (!string.IsNullOrWhiteSpace(Format))
    {
      arguments.Add("--format");
      arguments.Add(Format);
    }

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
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

public class DotNetNuGetAddSourceBuilder
{
  private readonly string Source;
  private CommandOptions CommandOptions;
  private string? Name;
  private string? Username;
  private string? Password;
  private string? ConfigFile;

  public DotNetNuGetAddSourceBuilder(string source, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Source = source ?? throw new ArgumentNullException(nameof(source));
    CommandOptions = options;
  }

  public DotNetNuGetAddSourceBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetAddSourceBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetAddSourceBuilder WithName(string name)
  {
    Name = name;
    return this;
  }

  public DotNetNuGetAddSourceBuilder WithUsername(string username)
  {
    Username = username;
    return this;
  }

  public DotNetNuGetAddSourceBuilder WithPassword(string password)
  {
    Password = password;
    return this;
  }

  public DotNetNuGetAddSourceBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "add", "source", Source };

    if (!string.IsNullOrWhiteSpace(Name))
    {
      arguments.Add("--name");
      arguments.Add(Name);
    }

    if (!string.IsNullOrWhiteSpace(Username))
    {
      arguments.Add("--username");
      arguments.Add(Username);
    }

    if (!string.IsNullOrWhiteSpace(Password))
    {
      arguments.Add("--password");
      arguments.Add(Password);
    }

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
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

public class DotNetNuGetRemoveSourceBuilder
{
  private readonly string Name;
  private CommandOptions CommandOptions;
  private string? ConfigFile;

  public DotNetNuGetRemoveSourceBuilder(string name, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Name = name ?? throw new ArgumentNullException(nameof(name));
    CommandOptions = options;
  }

  public DotNetNuGetRemoveSourceBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetRemoveSourceBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetRemoveSourceBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "remove", "source", Name };

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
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

public class DotNetNuGetUpdateSourceBuilder
{
  private readonly string Name;
  private CommandOptions CommandOptions;
  private string? Source;
  private string? Username;
  private string? Password;
  private string? ConfigFile;

  public DotNetNuGetUpdateSourceBuilder(string name, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Name = name ?? throw new ArgumentNullException(nameof(name));
    CommandOptions = options;
  }

  public DotNetNuGetUpdateSourceBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetUpdateSourceBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetUpdateSourceBuilder WithSource(string source)
  {
    Source = source;
    return this;
  }

  public DotNetNuGetUpdateSourceBuilder WithUsername(string username)
  {
    Username = username;
    return this;
  }

  public DotNetNuGetUpdateSourceBuilder WithPassword(string password)
  {
    Password = password;
    return this;
  }

  public DotNetNuGetUpdateSourceBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "update", "source", Name };

    if (!string.IsNullOrWhiteSpace(Source))
    {
      arguments.Add("--source");
      arguments.Add(Source);
    }

    if (!string.IsNullOrWhiteSpace(Username))
    {
      arguments.Add("--username");
      arguments.Add(Username);
    }

    if (!string.IsNullOrWhiteSpace(Password))
    {
      arguments.Add("--password");
      arguments.Add(Password);
    }

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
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

public class DotNetNuGetEnableSourceBuilder
{
  private readonly string Name;
  private CommandOptions CommandOptions;
  private string? ConfigFile;

  public DotNetNuGetEnableSourceBuilder(string name, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Name = name ?? throw new ArgumentNullException(nameof(name));
    CommandOptions = options;
  }

  public DotNetNuGetEnableSourceBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetEnableSourceBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetEnableSourceBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "enable", "source", Name };

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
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

public class DotNetNuGetDisableSourceBuilder
{
  private readonly string Name;
  private CommandOptions CommandOptions;
  private string? ConfigFile;

  public DotNetNuGetDisableSourceBuilder(string name, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    Name = name ?? throw new ArgumentNullException(nameof(name));
    CommandOptions = options;
  }

  public DotNetNuGetDisableSourceBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetDisableSourceBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetDisableSourceBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "disable", "source", Name };

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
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

public class DotNetNuGetWhyBuilder
{
  private readonly string PackageName;
  private CommandOptions CommandOptions;
  private string? Project;
  private string? Framework;

  public DotNetNuGetWhyBuilder(string packageName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
    CommandOptions = options;
  }

  public DotNetNuGetWhyBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetWhyBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetWhyBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetNuGetWhyBuilder WithFramework(string framework)
  {
    Framework = framework;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "nuget", "why" };

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    arguments.Add(PackageName);

    if (!string.IsNullOrWhiteSpace(Framework))
    {
      arguments.Add("--framework");
      arguments.Add(Framework);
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
