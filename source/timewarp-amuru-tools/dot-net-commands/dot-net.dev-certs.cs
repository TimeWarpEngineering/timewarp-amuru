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
  private bool Check;
  private bool Clean;
  private bool Export;
  private bool Trust;
  private string? ExportPath;
  private string? Password;
  private string? Format;
  private bool NoPassword;
  private bool Verbose;
  private bool Quiet;

  public DotNetDevCertsHttpsBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetDevCertsHttpsBuilder WithCheck()
  {
    Check = true;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithClean()
  {
    Clean = true;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithExport()
  {
    Export = true;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithTrust()
  {
    Trust = true;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithExportPath(string exportPath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(exportPath);
    ExportPath = exportPath;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithPassword(string password)
  {
    Password = password;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithFormat(string format)
  {
    Format = format;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithNoPassword()
  {
    NoPassword = true;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithVerbose()
  {
    Verbose = true;
    return this;
  }

  public DotNetDevCertsHttpsBuilder WithQuiet()
  {
    Quiet = true;
    return this;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "dev-certs", "https" };

    if (Check)
    {
      arguments.Add("--check");
    }

    if (Clean)
    {
      arguments.Add("--clean");
    }

    if (Export && string.IsNullOrWhiteSpace(ExportPath))
    {
      throw new InvalidOperationException(
        "WithExport requires WithExportPath. dotnet dev-certs https exports with --export-path.");
    }

    if (Trust)
    {
      arguments.Add("--trust");
    }

    if (!string.IsNullOrWhiteSpace(ExportPath))
    {
      arguments.Add("--export-path");
      arguments.Add(ExportPath);
    }

    if (!string.IsNullOrWhiteSpace(Password))
    {
      arguments.Add("--password");
      arguments.Add(Password);
    }

    if (!string.IsNullOrWhiteSpace(Format))
    {
      arguments.Add("--format");
      arguments.Add(Format);
    }

    if (NoPassword)
    {
      arguments.Add("--no-password");
    }

    if (Verbose)
    {
      arguments.Add("--verbose");
    }

    if (Quiet)
    {
      arguments.Add("--quiet");
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}
