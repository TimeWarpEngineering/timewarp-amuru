#region Purpose
// Fluent builder for dotnet dev-certs.
#endregion

#region Design
// HTTPS export is --export-path. There is no --export switch. WithExport requires WithExportPath.
// Validation methods replace the options instance. Child builders keep a writable copy so a later call still applies.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetDevCertsBuilder DevCerts()
  {
    return new DotNetDevCertsBuilder();
  }
}

public class DotNetDevCertsBuilder : CommandBuilderOptions<DotNetDevCertsBuilder>
{
  public DotNetDevCertsHttpsBuilder Https()
  {
    return CopyStandardInput(new DotNetDevCertsHttpsBuilder(CommandOptions));
  }
}

public class DotNetDevCertsHttpsBuilder : CommandBuilder<DotNetDevCertsHttpsBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private bool Export;

  public DotNetDevCertsHttpsBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetDevCertsHttpsBuilder WithCheck() => DotNetArguments.Flag(this, "--check");

  public DotNetDevCertsHttpsBuilder WithClean() => DotNetArguments.Flag(this, "--clean");

  public DotNetDevCertsHttpsBuilder WithExport()
  {
    Export = true;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithTrust() => DotNetArguments.Flag(this, "--trust");

  public DotNetDevCertsHttpsBuilder WithExportPath(string exportPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(exportPath);
    return DotNetArguments.Set(this, "--export-path", exportPath);
  }

  public DotNetDevCertsHttpsBuilder WithPassword(string password) => DotNetArguments.Set(this, "--password", password);

  public DotNetDevCertsHttpsBuilder WithFormat(string format) => DotNetArguments.Set(this, "--format", format);

  public DotNetDevCertsHttpsBuilder WithNoPassword() => DotNetArguments.Flag(this, "--no-password");

  public DotNetDevCertsHttpsBuilder WithVerbose() => DotNetArguments.Flag(this, "--verbose");

  public DotNetDevCertsHttpsBuilder WithQuiet() => DotNetArguments.Flag(this, "--quiet");

  public override CommandResult Build()
  {
    if (Export && !DotNetArguments.Has("--export-path"))
    {
      throw new InvalidOperationException(
        "WithExport requires WithExportPath. dotnet dev-certs https exports with --export-path.");
    }

    return Shell.Run("dotnet", DotNetArguments.Build(["dev-certs", "https"]), CommandOptions, StandardInput);
  }
}
