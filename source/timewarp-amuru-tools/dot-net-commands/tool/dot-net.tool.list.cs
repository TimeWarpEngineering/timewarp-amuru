#region Purpose
// Fluent builder for `dotnet tool list`.
#endregion

#region Design
// No location flag means the CLI lists the local manifest. Global and tool-path are opt-ins;
// the builder does not store a default location.
#endregion

namespace TimeWarp.Amuru;

public class DotNetToolListBuilder
{
  private CommandOptions CommandOptions;
  private bool IsGlobal;
  private bool IsLocal;
  private string? ToolPath;

  public DotNetToolListBuilder([TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandOptions = options;
  }

  public DotNetToolListBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetToolListBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public DotNetToolListBuilder Global()
  {
    IsGlobal = true;
    IsLocal = false;
    return this;
  }

  public DotNetToolListBuilder Local()
  {
    IsLocal = true;
    IsGlobal = false;
    return this;
  }

  public DotNetToolListBuilder WithToolPath(string toolPath)
  {
    ToolPath = toolPath;
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = new() { "tool", "list" };

    if (IsGlobal)
    {
      arguments.Add("--global");
    }

    if (IsLocal)
    {
      arguments.Add("--local");
    }

    if (!string.IsNullOrWhiteSpace(ToolPath))
    {
      arguments.Add("--tool-path");
      arguments.Add(ToolPath);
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
