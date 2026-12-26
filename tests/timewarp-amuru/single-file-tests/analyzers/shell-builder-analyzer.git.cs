#!/usr/bin/env -S dotnet --
#:package Microsoft.CodeAnalysis.CSharp
#:project $(SourceDirectory)timewarp-amuru-analyzers/timewarp-amuru-analyzers.csproj
#:include shell-builder-analyzer.shared.cs

#region Purpose
// Checks when AMURU0003 recommends a Git helper and which helper it names.
#endregion

#region Design
// - GitHelperShapes_Should_EachNameTheirHelper: One call per Git helper, in the shape that helper runs
//   (git.*.cs in TimeWarp.Amuru.Tools), then constant forms of the SetUpstreamAsync and
//   GetCommitsAheadAsync argv.
// - GitOtherOperations_Should_NotReport: each line is a git call whose operation the named helper does
//   not run.
// - GitNearHelperShapes_Should_NotReport: argv shapes close to a helper's that the helper does not run.
// - GitIncompleteArguments_Should_NotReport: Arguments the analyzer cannot see in full: a spread, an array
//   variable, a builder kept for later, or a later WithArguments that extends the call.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ShellBuilderAnalyzer_
{
  using System.Collections.Immutable;
  using System.Globalization;
  using Microsoft.CodeAnalysis;
  using TimeWarp.Amuru.Analyzers;

  public partial class Diagnostics_Given_
  {
    public static async Task GitWithHelper_Should_ReportInfo()
    {
      Diagnostic diagnostic = (await AnalyzeAsync(
        """
        Shell.Builder("git").WithArguments("worktree", "add", "../wt", "main").Build();
        Shell.Builder("git").WithArguments("status").Build();
        """)).ShouldHaveSingleItem();

      diagnostic.Id.ShouldBe("AMURU0003");
      diagnostic.Severity.ShouldBe(DiagnosticSeverity.Info);
      diagnostic.GetMessage(CultureInfo.InvariantCulture)
        .ShouldBe("""Use Git.WorktreeAddAsync() (TimeWarp.Amuru.Tools) instead of Shell.Builder("git") with "worktree add <path> <branch>" """.TrimEnd());
    }

    public static async Task GitHelperShapes_Should_EachNameTheirHelper()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", $"{remote}/{branch}", branch).Build();
        Shell.Builder("git").WithArguments("clone", "--bare", "https://x/y.git", path).Build();
        Shell.Builder("git").WithArguments("config", "remote.origin.fetch", "+refs/heads/*:refs/remotes/origin/*").Build();
        Shell.Builder("git").WithArguments("fetch", remote).Build();
        Shell.Builder("git").WithArguments("remote", "set-head", "origin", "--auto").Build();
        Shell.Builder("git").WithArguments("rev-list", "--count", $"{branch}..HEAD").Build();
        Shell.Builder("git").WithArguments("show-ref", "--verify", "--quiet", "refs/heads/" + branch).Build();
        Shell.Builder("git").WithArguments("symbolic-ref", "refs/remotes/origin/HEAD", "--short").Build();
        Shell.Builder("git").WithArguments("worktree", "add", path, branch).Build();
        Shell.Builder("git").WithArguments("worktree", "add", "-b", branch, path, "origin/main").Build();
        Shell.Builder("git").WithArguments("worktree", "add", "--no-track", "-b", branch, path).Build();
        Shell.Builder("git").WithArguments("worktree", "add", "--no-track", "-b", branch, path, "origin/main").Build();
        Shell.Builder("git").WithArguments("worktree", "list", "--porcelain").Build();
        Shell.Builder("git").WithArguments("worktree", "remove", "--force", path).Build();
        Shell.Run("git", ["fetch", "origin"], new CommandOptions());
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", "origin/main", "main").Build();
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", $"origin/{branch}", branch).Build();
        Shell.Builder("git").WithArguments("rev-list", "--count", "main..HEAD").Build();
        """,
        """static string remote = "origin"; static string branch = "main"; static string path = "../wt";""");

      string[] expected =
      [
        "SetUpstreamAsync", "CloneBareAsync", "ConfigureFetchRefspecAsync", "FetchAsync", "SetRemoteHeadAutoAsync",
        "GetCommitsAheadAsync", "BranchExistsAsync", "GetDefaultBranchAsync", "WorktreeAddAsync",
        "WorktreeAddNewBranchAsync", "WorktreeAddNewBranchAsync", "WorktreeAddNewBranchAsync",
        "WorktreeListPorcelainAsync", "WorktreeRemoveAsync", "FetchAsync",
        "SetUpstreamAsync", "SetUpstreamAsync", "GetCommitsAheadAsync",
      ];
      diagnostics.Length.ShouldBe(expected.Length, string.Join(Environment.NewLine, diagnostics));
      diagnostics.ShouldAllBe(diagnostic => diagnostic.Id == "AMURU0003");
      for (int index = 0; index < expected.Length; index++)
      {
        diagnostics[index].GetMessage(CultureInfo.InvariantCulture).ShouldStartWith($"Use Git.{expected[index]}() ");
      }

      GitHelperTable.Rows.Select(gitHelperRow => gitHelperRow.Method).ShouldBe(expected.Distinct(), ignoreOrder: true);
    }

    public static async Task GitOtherOperations_Should_NotReport()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("git").WithArguments("show-ref", "--verify", "refs/tags/v1").Build();
        Shell.Builder("git").WithArguments("show-ref", "--verify", "--quiet", "refs/tags/v1").Build();
        Shell.Builder("git").WithArguments("show-ref", "--verify", "--quiet", name).Build();
        Shell.Builder("git").WithArguments("rev-list", "--count", "HEAD").Build();
        Shell.Builder("git").WithArguments("rev-list", "--count", name).Build();
        Shell.Builder("git").WithArguments("remote", "get-url", "upstream").Build();
        Shell.Builder("git").WithArguments("remote", "get-url", "origin").Build();
        Shell.Builder("git").WithArguments("remote", "set-head", "origin", "main").Build();
        Shell.Builder("git").WithArguments("remote", "set-head", "upstream", "--auto").Build();
        Shell.Builder("git").WithArguments("config", "remote.origin.fetch").Build();
        Shell.Builder("git").WithArguments("config", "remote.origin.fetch", "+refs/heads/main:refs/remotes/origin/main").Build();
        Shell.Builder("git").WithArguments("fetch", "--all").Build();
        Shell.Builder("git").WithArguments("fetch", "origin", "main").Build();
        Shell.Builder("git").WithArguments("fetch").Build();
        Shell.Builder("git").WithArguments("symbolic-ref", "refs/remotes/origin/HEAD", "refs/remotes/origin/main").Build();
        Shell.Builder("git").WithArguments("rev-parse", "--show-toplevel").Build();
        Shell.Builder("git").WithArguments("worktree", "add", "--detach", "../wt").Build();
        Shell.Builder("git").WithArguments("worktree", "add", "-b", "new").Build();
        Shell.Builder("git").WithArguments("worktree", "list").Build();
        Shell.Builder("git").WithArguments("worktree", "remove", "../wt", "--force").Build();
        Shell.Builder("git").WithArguments("fetch", "--", "origin").Build();
        """,
        """static string name = "main";""");

      diagnostics.ShouldBeEmpty(string.Join(Environment.NewLine, diagnostics));
    }

    public static async Task GitNearHelperShapes_Should_NotReport()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("git").WithArguments("symbolic-ref", "refs/remotes/origin/HEAD").Build();
        Shell.Builder("git").WithArguments("symbolic-ref", "--short", "refs/remotes/origin/HEAD").Build();
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", "origin/main", "feature").Build();
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", "origin", "main").Build();
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", "/main", "main").Build();
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", $"{remote}/{branch}", other).Build();
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", $"/{branch}", branch).Build();
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", $"{remote}-{branch}", branch).Build();
        Shell.Builder("git").WithArguments("branch", "--set-upstream-to", remote, branch).Build();
        Shell.Builder("git").WithArguments("rev-list", "--count", "main...HEAD").Build();
        Shell.Builder("git").WithArguments("rev-list", "--count", $"{branch}...HEAD").Build();
        """,
        """static string remote = "origin"; static string branch = "main"; static string other = "dev";""");

      diagnostics.ShouldBeEmpty(string.Join(Environment.NewLine, diagnostics));
    }

    public static async Task GitIncompleteArguments_Should_NotReport()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        string[] extra = ["main"];
        Shell.Builder("git").WithArguments(["fetch", .. extra]).Build();
        Shell.Run("git", extra, new CommandOptions());
        ShellBuilder kept = Shell.Builder("git").WithArguments("fetch", "origin");
        kept.WithArguments("main").Build();
        Shell.Builder("git").WithArguments("fetch", "origin").WithArguments("main").Build();
        """);

      diagnostics.ShouldBeEmpty(string.Join(Environment.NewLine, diagnostics));
    }
  }
}
