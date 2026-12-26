#region Purpose
// Test command - runs the integration test suite
#endregion

#region Design
// - Handle: DotNet.Run carries the dotnet command span and TRACEPARENT into the suite.
#endregion

namespace DevCli;

[NuruRoute("test", Description = "Run the integration test suite")]
public sealed class TestCommand : ICommand<Unit>
{
  public sealed class Handler : IRequestHandler<TestCommand, Unit>
  {
    public async ValueTask<Unit> Handle(TestCommand command, CancellationToken cancellationToken)
    {
      await TimeWarpTerminal.Default.WriteLineAsync("🧪 Running TimeWarp.Amuru Test Suite...");

      string? repoRoot = Git.FindRoot();
      if (repoRoot == null)
      {
        await TimeWarpTerminal.Default.WriteLineAsync("❌ Not in a git repository");
        Environment.ExitCode = 1;
        return Unit.Value;
      }

      string testsDir = Path.Combine(repoRoot, "tests", "timewarp-amuru", "multi-file-runners");
      string runTestsPath = Path.Combine(testsDir, "run-tests.cs");

      if (!File.Exists(runTestsPath))
      {
        await TimeWarpTerminal.Default.WriteLineAsync($"❌ run-tests.cs not found: {runTestsPath}");
        Environment.ExitCode = 1;
        return Unit.Value;
      }

      await TimeWarpTerminal.Default.WriteLineAsync($"Working from: {testsDir}");

      string originalDirectory = Directory.GetCurrentDirectory();
      try
      {
        Directory.SetCurrentDirectory(testsDir);
        int exitCode = await DotNet.Run()
          .WithTarget(RunTarget.File(runTestsPath))
          .WithConfiguration("Release")
          .WithNoValidation()
          .RunAsync(cancellationToken);

        if (exitCode != 0)
        {
          await TimeWarpTerminal.Default.WriteLineAsync($"❌ Tests failed with exit code {exitCode}");
          Environment.ExitCode = 1;
          return Unit.Value;
        }

        await TimeWarpTerminal.Default.WriteLineAsync("✅ All tests passed!");
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDirectory);
      }

      return Unit.Value;
    }
  }
}
