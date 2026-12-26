#region Purpose
// Fluent builders for `dotnet new` and its list, install, and uninstall subcommands.
#endregion

#region Design
// Template arguments are appended before the named options so a template's own tokens
// stay with the template. Each subcommand is a separate builder that receives the parent CommandOptions.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetNewBuilder New(string templateName)
  {
    return new DotNetNewBuilder(templateName);
  }

  public static DotNetNewBuilder New()
  {
    return new DotNetNewBuilder();
  }
}

public class DotNetNewBuilder : CommandBuilder<DotNetNewBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private readonly string? TemplateName;
  private List<string> TemplateArgs = new();

  public DotNetNewBuilder(string? templateName = null)
  {
    TemplateName = templateName;
  }

  public DotNetNewBuilder WithOutput(string output) => DotNetArguments.Set(this, "--output", output);

  public DotNetNewBuilder WithName(string name) => DotNetArguments.Set(this, "--name", name);

  public DotNetNewBuilder WithProject(string project) => DotNetArguments.Set(this, "--project", project);

  public DotNetNewBuilder WithVerbosity(Verbosity verbosity) => DotNetArguments.SetMode(this, "--verbosity", verbosity);

  public DotNetNewBuilder WithDryRun() => DotNetArguments.Flag(this, "--dry-run");

  public DotNetNewBuilder WithForce() => DotNetArguments.Flag(this, "--force");

  public DotNetNewBuilder WithNoUpdateCheck() => DotNetArguments.Flag(this, "--no-update-check");

  public DotNetNewBuilder WithDiagnostics() => DotNetArguments.Flag(this, "--diagnostics");

  public DotNetNewBuilder WithTemplateArg(string templateArg)
  {
    TemplateArgs.Add(templateArg);
    return this;
  }

  public DotNetNewBuilder WithTemplateArgs(params string[] templateArgs)
  {
    TemplateArgs.AddRange(templateArgs);
    return this;
  }

  public DotNetNewListBuilder List(string? templateName = null)
  {
    return CopyStandardInput(new DotNetNewListBuilder(templateName, CommandOptions));
  }

  public DotNetNewInstallBuilder Install(string packageName)
  {
    return CopyStandardInput(new DotNetNewInstallBuilder(packageName, CommandOptions));
  }

  public DotNetNewUninstallBuilder Uninstall(string packageName)
  {
    return CopyStandardInput(new DotNetNewUninstallBuilder(packageName, CommandOptions));
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "new" };

    if (!string.IsNullOrWhiteSpace(TemplateName))
    {
      arguments.Add(TemplateName);
    }

    arguments.AddRange(TemplateArgs);
    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}

public class DotNetNewListBuilder : CommandBuilder<DotNetNewListBuilder>
{
  private readonly string? TemplateName;

  public DotNetNewListBuilder(string? templateName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    TemplateName = templateName;
    CommandOptions = options;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "new", "list" };

    if (!string.IsNullOrWhiteSpace(TemplateName))
    {
      arguments.Add(TemplateName);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}

public class DotNetNewInstallBuilder : CommandBuilder<DotNetNewInstallBuilder>
{
  private readonly string PackageName;

  public DotNetNewInstallBuilder(string packageName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
    CommandOptions = options;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "new", "install", PackageName };
    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}

public class DotNetNewUninstallBuilder : CommandBuilder<DotNetNewUninstallBuilder>
{
  private readonly string PackageName;

  public DotNetNewUninstallBuilder(string packageName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
    CommandOptions = options;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "new", "uninstall", PackageName };
    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}
