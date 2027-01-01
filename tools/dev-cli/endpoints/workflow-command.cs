#region Purpose
// Dev CLI command for the TimeWarp.Amuru CI/CD pipeline
#endregion
#region Design
// Orchestrates the full CI/CD pipeline with mode detection (CiModeDetector from
// TimeWarp.Nuru.DevCli): explicit --mode wins, else GITHUB_EVENT_NAME maps
// pull_request -> pr, push -> merge, release -> release, workflow_dispatch -> merge
// (a manual dispatch never publishes by default; break-glass release requires the
// explicit --mode release that workflow.yml wires behind a confirm input).
//
// Modes:
//   pr/merge:  classify -> clean -> build -> verify-samples -> test
//              Classify is PullRequestBuildClassifier (TimeWarp.Nuru.DevCli,
//              timewarp-nuru 595). On a pull request whose diff touches only
//              non-build paths (kanban, documentation, ...) it prints its message
//              and the run exits 0 without building. Push, dispatch, and a local
//              run always build. workflow.yml has no paths filter on pull_request,
//              so every pull request reports CI. This repo's additions to the rule
//              (packed readme.md and assets/logo.png, samples/) live in
//              .tools/timewarp/dev-cli/dev.jsonc under pullRequestBuild; the rule is not copied here.
//   release:   DevCli.ReleasePipeline promotes the tested CI artifact to its default
//              NuGet.org feed and calls NotifySoftwareSiteAsync after publication.
//
// The timewarp-software rebuild dispatch after a successful push is best-effort: a
// failure must never fail a release that already reached NuGet (the site rebuilds
// nightly). Cross-repo repository_dispatch cannot use the default GITHUB_TOKEN, so
// workflow.yml mints a short-lived GitHub App installation token and passes it as
// REBUILD_DISPATCH_TOKEN; GH_TOKEN stays the job token so locate-run and
// download-artifact can read this repo's Actions artifacts.
// - Handler constructor: Public so the mediator can activate this internal handler. The DevCli parameter
//   types are internal.
#endregion

[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage(
  "Performance",
  "CA1812",
  Justification = "Activated by the Nuru mediator. Declared in TimeWarp.Nuru.DevCli content, which this repo cannot edit.",
  Scope = "type",
  Target = "~T:DevCli.ReleaseCommand.Handler")]
[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage(
  "Performance",
  "CA1812",
  Justification = "Activated by the Nuru mediator. Declared in TimeWarp.Nuru.DevCli content, which this repo cannot edit.",
  Scope = "type",
  Target = "~T:DevCli.SelfInstallCommand.Handler")]

namespace DevCli;

[NuruRoute("workflow", Description = "Run full CI/CD pipeline")]
public sealed class WorkflowCommand : ICommand<Unit>
{
  [Option("mode", "m", Description = "CI mode: pr, merge, or release (auto-detected from GITHUB_EVENT_NAME if not specified)")]
  public string? Mode { get; set; }

  [Option("api-key", Description = "NuGet API key for publishing (from OIDC Trusted Publishing)")]
  public string? ApiKey { get; set; }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Performance",
    "CA1812",
    Justification = "Activated by the Nuru mediator")]
  internal sealed class Handler : IRequestHandler<WorkflowCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private readonly IRepoCleanService RepoCleanService;
    private readonly NuGetVersionService NuGetVersionService;
    private readonly IRepoConfigService RepoConfigService;
    private readonly IPackableProjectService PackableProjectService;

    public Handler
    (
      ITerminal terminal,
      IRepoCleanService repoCleanService,
      NuGetVersionService nuGetVersionService,
      IRepoConfigService repoConfigService,
      IPackableProjectService packableProjectService
    )
    {
      Terminal = terminal;
      RepoCleanService = repoCleanService;
      NuGetVersionService = nuGetVersionService;
      RepoConfigService = repoConfigService;
      PackableProjectService = packableProjectService;
    }

    public async ValueTask<Unit> Handle(WorkflowCommand command, CancellationToken cancellationToken)
    {
      ArgumentNullException.ThrowIfNull(command);

      string? eventName = Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME");
      CiMode ciMode = CiModeDetector.DetermineMode(command.Mode, eventName);

      if (string.IsNullOrEmpty(command.Mode))
      {
        string displayEventName = eventName ?? "(not set)";
        Terminal.WriteLine($"Detected GITHUB_EVENT_NAME: {displayEventName} -> Mode: {ciMode}");
      }

      Terminal.WriteLine("===============================================================================");
      Terminal.WriteLine($"  CI/CD Pipeline - Mode: {ciMode}");
      Terminal.WriteLine("===============================================================================");
      Terminal.WriteLine("");

      string? repoRoot = Git.FindRoot();
      if (repoRoot is null)
      {
        Terminal.WriteErrorLine("Could not find the git repository root.");
        Environment.ExitCode = 1;
        return Unit.Value;
      }

      Environment.ExitCode = 0;
      if (ciMode == CiMode.Release)
      {
        ReleasePipeline releasePipeline = new(
          Terminal, NuGetVersionService, RepoConfigService, PackableProjectService,
          notifyAsync: (_, version) => NotifySoftwareSiteAsync(repoRoot, version));
        await releasePipeline.RunAsync(repoRoot, command.ApiKey, cliAttestationMode: null);
      }
      else
      {
        await RunPrWorkflowAsync(repoRoot, cancellationToken);
      }

      return Unit.Value;
    }

    private async Task RunPrWorkflowAsync(string repoRoot, CancellationToken cancellationToken)
    {
      PullRequestBuildDecision pullRequestBuildDecision = await PullRequestBuildClassifier.DecideAsync(repoRoot, cancellationToken);
      Terminal.WriteLine(pullRequestBuildDecision.Message);
      if (!pullRequestBuildDecision.RequiresBuild)
      {
        return;
      }

      Terminal.WriteLine("Pipeline: clean -> build -> verify-samples -> test");
      Terminal.WriteLine("");

      WriteStepBanner("Step 1/4: Clean");
      CleanCommand.Handler cleanHandler = new(Terminal, RepoCleanService);
      await cleanHandler.Handle(new CleanCommand(), cancellationToken);

      if (StopOnFailure("Clean"))
      {
        return;
      }

      WriteStepBanner("Step 2/4: Build");
      BuildCommand.Handler buildHandler = new();
      await buildHandler.Handle(new BuildCommand(), cancellationToken);

      if (StopOnFailure("Build"))
      {
        return;
      }

      WriteStepBanner("Step 3/4: Verify Samples");
      VerifySamplesCommand.Handler verifySamplesHandler = new(Terminal);
      await verifySamplesHandler.Handle(new VerifySamplesCommand(), cancellationToken);

      if (StopOnFailure("Verify Samples"))
      {
        return;
      }

      WriteStepBanner("Step 4/4: Test");
      TestCommand.Handler testHandler = new();
      await testHandler.Handle(new TestCommand(), cancellationToken);

      if (StopOnFailure("Test"))
      {
        return;
      }

      Terminal.WriteLine("");
      Terminal.WriteLine("===============================================================================");
      Terminal.WriteLine("  Pipeline SUCCEEDED");
      Terminal.WriteLine("===============================================================================");
    }

    private async Task NotifySoftwareSiteAsync(string repoRoot, string coreVersion)
    {
      Terminal.WriteLine("\nNotifying timewarp-software to rebuild the site...");

      string? rebuildToken = Environment.GetEnvironmentVariable("REBUILD_DISPATCH_TOKEN");

      GhApiBuilder dispatchGhApiBuilder = Gh.Api("repos/TimeWarpEngineering/timewarp-software/dispatches")
        .WithRawField("event_type", "rebuild")
        .WithRawField("client_payload[package]", "TimeWarp.Amuru")
        .WithRawField("client_payload[version]", coreVersion)
        .WithWorkingDirectory(repoRoot)
        .WithNoValidation();

      if (!string.IsNullOrEmpty(rebuildToken))
      {
        dispatchGhApiBuilder = dispatchGhApiBuilder.WithEnvironmentVariable("GH_TOKEN", rebuildToken);
      }

      int exitCode = await dispatchGhApiBuilder.RunAsync();

      if (exitCode == 0)
      {
        Terminal.WriteLine("timewarp-software rebuild dispatched".Green());
      }
      else
      {
        Terminal.WriteLine("Could not dispatch timewarp-software rebuild (non-fatal; the site rebuilds nightly)".Yellow());
      }
    }

    private void WriteStepBanner(string title)
    {
      Terminal.WriteLine("");
      Terminal.WriteLine("===============================================================================");
      Terminal.WriteLine($"  {title}");
      Terminal.WriteLine("===============================================================================");
    }

    private bool StopOnFailure(string stepName)
    {
      if (Environment.ExitCode == 0)
      {
        return false;
      }

      Terminal.WriteErrorLine("");
      Terminal.WriteErrorLine("===============================================================================");
      Terminal.WriteErrorLine($"  Pipeline FAILED - {stepName} failed");
      Terminal.WriteErrorLine("===============================================================================");
      return true;
    }
  }
}
