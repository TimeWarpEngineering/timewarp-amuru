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

public class DotNetFormatBuilder : CommandBuilder<DotNetFormatBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private string? Project;

  public DotNetFormatBuilder WithProject(string projectOrSolution)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(projectOrSolution);
    Project = projectOrSolution;
    return this;
  }

  public DotNetFormatBuilder WithSeverity(string severity)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(severity);
    return DotNetArguments.Set(this, "--severity", severity);
  }

  public DotNetFormatBuilder WithExclude(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    return DotNetArguments.Add(this, "--exclude", path);
  }

  public DotNetFormatBuilder WithVerifyNoChanges() => DotNetArguments.Flag(this, "--verify-no-changes");

  public override CommandResult Build()
  {
    List<string> arguments = ["format"];

    if (!string.IsNullOrWhiteSpace(Project))
    {
      arguments.Add(Project);
    }

    return Shell.Run("dotnet", DotNetArguments.Build(arguments), CommandOptions, StandardInput);
  }
}
