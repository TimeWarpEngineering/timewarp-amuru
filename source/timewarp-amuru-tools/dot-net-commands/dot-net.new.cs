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
  private readonly string? TemplateName;
  private string? Output;
  private string? Name;
  private string? Project;
  private string? Verbosity;
  private bool DryRun;
  private bool Force;
  private bool NoUpdateCheck;
  private bool Diagnostics;
  private List<string> TemplateArgs = new();

  public DotNetNewBuilder(string? templateName = null)
  {
    TemplateName = templateName;
  }

  public DotNetNewBuilder WithOutput(string output)
  {
    Output = output;
    return this;
  }

  public DotNetNewBuilder WithName(string name)
  {
    Name = name;
    return this;
  }

  public DotNetNewBuilder WithProject(string project)
  {
    Project = project;
    return this;
  }

  public DotNetNewBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetNewBuilder WithDryRun()
  {
    DryRun = true;
    return this;
  }

  public DotNetNewBuilder WithForce()
  {
    Force = true;
    return this;
  }

  public DotNetNewBuilder WithNoUpdateCheck()
  {
    NoUpdateCheck = true;
    return this;
  }

  public DotNetNewBuilder WithDiagnostics()
  {
    Diagnostics = true;
    return this;
  }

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

    if (!string.IsNullOrWhiteSpace(Output))
    {
      arguments.Add("--output");
      arguments.Add(Output);
    }

    if (!string.IsNullOrWhiteSpace(Name))
    {
      arguments.Add("--name");
      arguments.Add(Name);
    }

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add("--project");
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    if (DryRun)
    {
      arguments.Add("--dry-run");
    }

    if (Force)
    {
      arguments.Add("--force");
    }

    if (NoUpdateCheck)
    {
      arguments.Add("--no-update-check");
    }

    if (Diagnostics)
    {
      arguments.Add("--diagnostics");
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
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
