#region Purpose
// Fluent builder for dotnet nuget verify, and the DotNet.NuGet().Verify(...) entry point. Task 151.
#endregion

#region Design
// Lives beside dot-net.nu-get.cs as a partial of DotNetNuGetBuilder because that file is at its line limit (TWA0038).
// Each certificate fingerprint is its own --certificate-fingerprint pair, in call order.
// Like every nuget sub-builder it does not tag Activity.Current.
#endregion

namespace TimeWarp.Amuru;

public partial class DotNetNuGetBuilder
{
  public DotNetNuGetVerifyBuilder Verify(string packagePath)
  {
    return new DotNetNuGetVerifyBuilder(packagePath, CommandOptions);
  }
}

public class DotNetNuGetVerifyBuilder
{
  private readonly string PackagePath;
  private readonly List<string> CertificateFingerprints = [];
  private CommandOptions CommandOptions;
  private bool All;
  private string? Verbosity;
  private string? ConfigFile;

  public DotNetNuGetVerifyBuilder(string packagePath, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackagePath = packagePath ?? throw new ArgumentNullException(nameof(packagePath));
    CommandOptions = options;
  }

  public DotNetNuGetVerifyBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNuGetVerifyBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNuGetVerifyBuilder WithAll()
  {
    All = true;
    return this;
  }

  public DotNetNuGetVerifyBuilder WithCertificateFingerprint(string fingerprint)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(fingerprint);
    CertificateFingerprints.Add(fingerprint);
    return this;
  }

  public DotNetNuGetVerifyBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetNuGetVerifyBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = ["nuget", "verify", PackagePath];

    if (All)
    {
      arguments.Add("--all");
    }

    foreach (string fingerprint in CertificateFingerprints)
    {
      arguments.Add("--certificate-fingerprint");
      arguments.Add(fingerprint);
    }

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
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
