#region Purpose
// Fluent builder for dotnet format. Task 154.
#endregion

#region Design
// The project or solution path is a positional argument, the same shape as `dotnet format <path>`.
// --severity is one pair of tokens. A later WithSeverity replaces the level.
// Each WithExclude adds its own --exclude <path>, in call order. dotnet format treats the value
// as a relative file, folder, or glob.
// --verify-no-changes is a flag. The execution methods match DotNet.MsBuild.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
  public static DotNetFormatBuilder Format()
  {
    return new DotNetFormatBuilder();
  }

  public static DotNetFormatBuilder Format(string projectOrSolution)
  {
    return new DotNetFormatBuilder().WithProject(projectOrSolution);
  }
}

public class DotNetFormatBuilder : ICommandBuilder<DotNetFormatBuilder>
{
  private readonly List<string> Excludes = [];
  private string? Project;
  private string? Severity;
  private bool VerifyNoChanges;
  private CommandOptions CommandOptions = new();

  public DotNetFormatBuilder WithProject(string projectOrSolution)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(projectOrSolution);
    Project = projectOrSolution;
    return this;
  }

  public DotNetFormatBuilder WithSeverity(string severity)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(severity);
    Severity = severity;
    return this;
  }

  public DotNetFormatBuilder WithExclude(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    Excludes.Add(path);
    return this;
  }

  public DotNetFormatBuilder WithVerifyNoChanges()
  {
    VerifyNoChanges = true;
    return this;
  }

  public DotNetFormatBuilder WithWorkingDirectory(string directory)
  {
    CommandOptions = CommandOptions.WithWorkingDirectory(directory);
    return this;
  }

  public DotNetFormatBuilder WithEnvironmentVariable(string key, string? value)
  {
    CommandOptions = CommandOptions.WithEnvironmentVariable(key, value);
    return this;
  }

  public DotNetFormatBuilder WithNoValidation()
  {
    CommandOptions = CommandOptions.WithNoValidation();
    return this;
  }

  public DotNetFormatBuilder WithZeroExitCodeValidation()
  {
    CommandOptions = CommandOptions.WithZeroExitCodeValidation();
    return this;
  }

  public CommandResult Build()
  {
    List<string> arguments = ["format"];

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    if (!string.IsNullOrWhiteSpace(Severity))
    {
      arguments.Add("--severity");
      arguments.Add(Severity);
    }

    foreach (string path in Excludes)
    {
      arguments.Add("--exclude");
      arguments.Add(path);
    }

    if (VerifyNoChanges)
    {
      arguments.Add("--verify-no-changes");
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

  public async Task<CommandOutput> RunAndCaptureAsync(CancellationToken cancellationToken = default)
  {
    return await Build().RunAndCaptureAsync(cancellationToken).ConfigureAwait(false);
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
