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

public class DotNetNuGetBuilder : CommandBuilderOptions<DotNetNuGetBuilder>
{
  public DotNetNuGetPushBuilder Push(string packagePath)
  {
    return CopyStandardInput(new DotNetNuGetPushBuilder(packagePath, CommandOptions));
  }

  public DotNetNuGetLocalsBuilder Locals()
  {
    return CopyStandardInput(new DotNetNuGetLocalsBuilder(CommandOptions));
  }
}

public class DotNetNuGetPushBuilder : CommandBuilder<DotNetNuGetPushBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private readonly string PackagePath;

  public DotNetNuGetPushBuilder(string packagePath, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackagePath = packagePath ?? throw new ArgumentNullException(nameof(packagePath));
    CommandOptions = options;
  }

  public DotNetNuGetPushBuilder WithSource(string source) => DotNetArguments.Set(this, "--source", source);

  public DotNetNuGetPushBuilder WithSymbolSource(string symbolSource) => DotNetArguments.Set(this, "--symbol-source", symbolSource);

  public DotNetNuGetPushBuilder WithTimeout(int timeout) => DotNetArguments.Set(this, "--timeout", timeout.ToString(System.Globalization.CultureInfo.InvariantCulture));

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

  public DotNetNuGetPushBuilder WithDisableBuffering() => DotNetArguments.Flag(this, "--disable-buffering");

  public DotNetNuGetPushBuilder WithNoSymbols() => DotNetArguments.Flag(this, "--no-symbols");

  public DotNetNuGetPushBuilder WithNoServiceEndpoint() => DotNetArguments.Flag(this, "--no-service-endpoint");

  public DotNetNuGetPushBuilder WithInteractive() => DotNetArguments.Flag(this, "--interactive");

  public DotNetNuGetPushBuilder WithSkipDuplicate() => DotNetArguments.Flag(this, "--skip-duplicate");

  public DotNetNuGetPushBuilder WithConfigFile(string configFile) => DotNetArguments.Set(this, "--configfile", configFile);

  public override CommandResult Build()
  {
    return Shell.Run("dotnet", DotNetArguments.Build(["nuget", "push", PackagePath]), CommandOptions, StandardInput);
  }
}

public class DotNetNuGetLocalsBuilder : CommandBuilderOptions<DotNetNuGetLocalsBuilder>
{
  public DotNetNuGetLocalsBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetNuGetLocalsCommand Clear(NuGetCacheType nuGetCacheType) =>
    CopyStandardInput(new DotNetNuGetLocalsCommand(CommandOptions, GetCacheTypeString(nuGetCacheType), "--clear"));

  public DotNetNuGetLocalsCommand List(NuGetCacheType nuGetCacheType) =>
    CopyStandardInput(new DotNetNuGetLocalsCommand(CommandOptions, GetCacheTypeString(nuGetCacheType), "--list"));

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
}

public sealed class DotNetNuGetLocalsCommand : CommandBuilder<DotNetNuGetLocalsCommand>
{
  private readonly string Cache;
  private readonly string Action;

  internal DotNetNuGetLocalsCommand(CommandOptions commandOptions, string cache, string action)
  {
    CommandOptions = commandOptions;
    Cache = cache;
    Action = action;
  }

  public override CommandResult Build() =>
    Shell.Run("dotnet", ["nuget", "locals", Cache, Action], CommandOptions, StandardInput);
}
