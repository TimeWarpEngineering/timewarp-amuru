#region Purpose
// Fluent builder for `dotnet package search`.
#endregion

#region Design
// Take and Skip are formatted with the invariant culture so a non-en-US host does not emit a localized integer.
// An empty search term is omitted, which leaves the query unfiltered.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetPackageSearchBuilder PackageSearch(string searchTerm)
  {
    return new DotNetPackageSearchBuilder(searchTerm);
  }

  public static DotNetPackageSearchBuilder PackageSearch()
  {
    return new DotNetPackageSearchBuilder();
  }
}

public class DotNetPackageSearchBuilder : ICommandBuilder<DotNetPackageSearchBuilder>
{
  private readonly string? SearchTerm;
  private List<string> Sources = new();
  private int? Take;
  private int? Skip;
  private bool ExactMatch;
  private bool Interactive;
  private bool Prerelease;
  private string? ConfigFile;
  private string? Format;
  private string? Verbosity;
  private CommandOptions CommandOptions = new();

  public DotNetPackageSearchBuilder(string? searchTerm = null)
  {
    SearchTerm = searchTerm;
  }

  public DotNetPackageSearchBuilder WithSource(string source)
  {
    Sources.Add(source);
    return this;
  }

  public DotNetPackageSearchBuilder WithSources(params string[] sources)
  {
    Sources.AddRange(sources);
    return this;
  }

  public DotNetPackageSearchBuilder WithTake(int take)
  {
    Take = take;
    return this;
  }

  public DotNetPackageSearchBuilder WithSkip(int skip)
  {
    Skip = skip;
    return this;
  }

  public DotNetPackageSearchBuilder WithExactMatch()
  {
    ExactMatch = true;
    return this;
  }

  public DotNetPackageSearchBuilder WithInteractive()
  {
    Interactive = true;
    return this;
  }

  public DotNetPackageSearchBuilder WithPrerelease()
  {
    Prerelease = true;
    return this;
  }

  public DotNetPackageSearchBuilder WithConfigFile(string configFile)
  {
    ConfigFile = configFile;
    return this;
  }

  public DotNetPackageSearchBuilder WithFormat(string format)
  {
    Format = format;
    return this;
  }

  public DotNetPackageSearchBuilder WithVerbosity(string verbosity)
  {
    Verbosity = verbosity;
    return this;
  }

  public DotNetPackageSearchBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetPackageSearchBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetPackageSearchBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetPackageSearchBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "package", "search" };

    if (!string.IsNullOrWhiteSpace(SearchTerm))
    {
      arguments.Add(SearchTerm);
    }

    foreach (string source in Sources)
    {
      arguments.Add("--source");
      arguments.Add(source);
    }

    if (Take.HasValue)
    {
      arguments.Add("--take");
      arguments.Add(Take.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    if (Skip.HasValue)
    {
      arguments.Add("--skip");
      arguments.Add(Skip.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    if (!string.IsNullOrWhiteSpace(ConfigFile))
    {
      arguments.Add("--configfile");
      arguments.Add(ConfigFile);
    }

    if (!string.IsNullOrWhiteSpace(Format))
    {
      arguments.Add("--format");
      arguments.Add(Format);
    }

    if (!string.IsNullOrWhiteSpace(Verbosity))
    {
      arguments.Add("--verbosity");
      arguments.Add(Verbosity);
    }

    if (ExactMatch)
    {
      arguments.Add("--exact-match");
    }

    if (Interactive)
    {
      arguments.Add("--interactive");
    }

    if (Prerelease)
    {
      arguments.Add("--prerelease");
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
