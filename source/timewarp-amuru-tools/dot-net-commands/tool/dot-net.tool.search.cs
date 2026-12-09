#region Purpose
// Fluent builder for `dotnet tool search`.
#endregion

#region Design
// The search term stays positional. Skip and Take are invariant-culture integers so the
// tokens do not pick up the host culture.
#endregion

namespace TimeWarp.Amuru;

public class DotNetToolSearchBuilder
{
  private readonly string SearchTerm;
  private CommandOptions CommandOptions;
  private bool Detail;
  private int? Skip;
  private int? Take;
  private bool Prerelease;

  public DotNetToolSearchBuilder(string searchTerm, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    SearchTerm = searchTerm ?? throw new ArgumentNullException(nameof(searchTerm));
    CommandOptions = options;
  }

  public DotNetToolSearchBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetToolSearchBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetToolSearchBuilder WithDetail()
  {
    Detail = true;
    return this;
  }

  public DotNetToolSearchBuilder WithSkip(int skip)
  {
    Skip = skip;
    return this;
  }

  public DotNetToolSearchBuilder WithTake(int take)
  {
    Take = take;
    return this;
  }

  public DotNetToolSearchBuilder WithPrerelease()
  {
    Prerelease = true;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "tool", "search", SearchTerm };

    if (Detail)
    {
      arguments.Add("--detail");
    }

    if (Skip.HasValue)
    {
      arguments.Add("--skip");
      arguments.Add(Skip.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    if (Take.HasValue)
    {
      arguments.Add("--take");
      arguments.Add(Take.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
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
