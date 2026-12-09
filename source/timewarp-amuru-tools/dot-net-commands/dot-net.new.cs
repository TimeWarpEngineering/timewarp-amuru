#region Purpose
// Fluent builders for `dotnet new` and its list, search, install, uninstall, and update subcommands.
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

public class DotNetNewBuilder : ICommandBuilder<DotNetNewBuilder>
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
  private CommandOptions CommandOptions = new();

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

  public DotNetNewBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetNewBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetNewBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNewBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetNewListBuilder List(string? templateName = null)
  {
    return new DotNetNewListBuilder(templateName, CommandOptions);
  }

  public DotNetNewSearchBuilder Search(string templateName)
  {
    return new DotNetNewSearchBuilder(templateName, CommandOptions);
  }

  public DotNetNewInstallBuilder Install(string packageName)
  {
    return new DotNetNewInstallBuilder(packageName, CommandOptions);
  }

  public DotNetNewUninstallBuilder Uninstall(string packageName)
  {
    return new DotNetNewUninstallBuilder(packageName, CommandOptions);
  }

  public DotNetNewUpdateBuilder Update()
  {
    return new DotNetNewUpdateBuilder(CommandOptions);
  }

  public CommandResult Build()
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

public class DotNetNewListBuilder
{
  private readonly string? TemplateName;
  private CommandOptions CommandOptions;

  public DotNetNewListBuilder(string? templateName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    TemplateName = templateName;
    CommandOptions = options;
  }

  public DotNetNewListBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNewListBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "new", "list" };

    if (!string.IsNullOrWhiteSpace(TemplateName))
    {
      arguments.Add(TemplateName);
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

public class DotNetNewSearchBuilder
{
  private readonly string TemplateName;
  private CommandOptions CommandOptions;

  public DotNetNewSearchBuilder(string templateName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    TemplateName = templateName ?? throw new ArgumentNullException(nameof(templateName));
    CommandOptions = options;
  }

  public DotNetNewSearchBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNewSearchBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "new", "search", TemplateName };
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

public class DotNetNewInstallBuilder
{
  private readonly string PackageName;
  private CommandOptions CommandOptions;

  public DotNetNewInstallBuilder(string packageName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
    CommandOptions = options;
  }

  public DotNetNewInstallBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNewInstallBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "new", "install", PackageName };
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

public class DotNetNewUninstallBuilder
{
  private readonly string PackageName;
  private CommandOptions CommandOptions;

  public DotNetNewUninstallBuilder(string packageName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    PackageName = packageName ?? throw new ArgumentNullException(nameof(packageName));
    CommandOptions = options;
  }

  public DotNetNewUninstallBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNewUninstallBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "new", "uninstall", PackageName };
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

public class DotNetNewUpdateBuilder
{
  private CommandOptions CommandOptions;

  public DotNetNewUpdateBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetNewUpdateBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetNewUpdateBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "new", "update" };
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
