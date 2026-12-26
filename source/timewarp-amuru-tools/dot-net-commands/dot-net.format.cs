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
  private readonly List<string> Excludes = [];
  private string? Project;
  private string? Severity;
  private bool VerifyNoChanges;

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

  public override CommandResult Build()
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

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}
