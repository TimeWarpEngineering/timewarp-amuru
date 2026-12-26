#region Purpose
// Build command - builds the TimeWarp.Amuru project
#endregion

#region Design
// - Handle: DotNet.Build tags this command span with build.command and build.configuration.
#endregion

namespace DevCli;

[NuruRoute("build", Description = "Build the TimeWarp.Amuru project")]
public sealed class BuildCommand : ICommand<Unit>
{
  public sealed class Handler : IRequestHandler<BuildCommand, Unit>
  {
    public async ValueTask<Unit> Handle(BuildCommand command, CancellationToken cancellationToken)
    {
      await TimeWarpTerminal.Default.WriteLineAsync("Building TimeWarp.Amuru...");

      string? repoRoot = Git.FindRoot();
      if (repoRoot == null)
      {
        await TimeWarpTerminal.Default.WriteLineAsync("❌ Not in a git repository");
        Environment.ExitCode = 1;
        return Unit.Value;
      }

      string solutionPath = Path.Combine(repoRoot, "timewarp-amuru.slnx");

      if (!File.Exists(solutionPath))
      {
        await TimeWarpTerminal.Default.WriteLineAsync($"❌ Solution not found: {solutionPath}");
        Environment.ExitCode = 1;
        return Unit.Value;
      }

      int exitCode = await DotNet.Build(solutionPath)
        .WithConfiguration("Release")
        .WithVerbosity(Verbosity.Minimal)
        .WithNoValidation()
        .RunAsync(cancellationToken);

      if (exitCode != 0)
      {
        await TimeWarpTerminal.Default.WriteLineAsync($"❌ Build failed with exit code {exitCode}");
        Environment.ExitCode = 1;
        return Unit.Value;
      }

      await TimeWarpTerminal.Default.WriteLineAsync("✅ Build completed successfully!");

      return Unit.Value;
    }
  }
}
