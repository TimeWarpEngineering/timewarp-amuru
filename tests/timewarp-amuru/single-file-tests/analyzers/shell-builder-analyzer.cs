#!/usr/bin/env -S dotnet --
#:package Microsoft.CodeAnalysis.CSharp
#:project $(SourceDirectory)timewarp-amuru-analyzers/timewarp-amuru-analyzers.csproj
#:include shell-builder-analyzer.shared.cs

#region Purpose
// Proves AMURU0001-0003: which Shell.Builder and Shell.Run calls report, at what severity, with
// what message. typed-builder-table.cs checks the verb tables against the public surface.
#endregion

#region Design
// Each case compiles against the built Amuru assembly. CompilationWithAnalyzers drops suppressed diagnostics.
// The editorconfig case applies tree options from AnalyzerConfigSet to reproduce compiler severity overrides.
// - GhRowShapes_Should_EachNameTheirBuilder: Each GhRows shape needs a call here and a builder on Gh.
// - GhSubVerbLaterInTheLine_Should_MatchOnlyTheSecondArgument: Only argument two is the sub-verb.
// - PragmaDisable_Should_SuppressTheError: The directive is sample source compiled by AnalyzeAsync, not a
//   suppression in this file. It is assembled from PragmaWarning so the repo's suppression audit does not
//   count it.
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
    public static async Task LiteralDotNetRun_Should_ReportErrorNamingDotNetRun()
    {
      Diagnostic diagnostic = (await AnalyzeAsync("""Shell.Builder("dotnet").WithArguments("run", "--project", "x.csproj").Build();""")).ShouldHaveSingleItem();

      diagnostic.Id.ShouldBe("AMURU0001");
      diagnostic.Severity.ShouldBe(DiagnosticSeverity.Error);
      diagnostic.GetMessage(CultureInfo.InvariantCulture)
        .ShouldBe("""Use DotNet.Run() (TimeWarp.Amuru.Tools) instead of Shell.Builder("dotnet") with "run" """.TrimEnd());
    }

    public static async Task ConstExecutable_Should_ReportLikeALiteral()
    {
      Diagnostic diagnostic = (await AnalyzeAsync(
        """Shell.Builder(DotNetName).WithArguments("build").Build();""",
        """const string DotNetName = "dotnet";""")).ShouldHaveSingleItem();

      diagnostic.Id.ShouldBe("AMURU0001");
      diagnostic.GetMessage(CultureInfo.InvariantCulture).ShouldContain("Use DotNet.Build() (TimeWarp.Amuru.Tools)");
    }

    public static async Task NoArguments_Should_ReportTheDotNetEntryPoint()
    {
      Diagnostic diagnostic = (await AnalyzeAsync("""Shell.Builder("dotnet").WithNoValidation().Build();""")).ShouldHaveSingleItem();

      diagnostic.Id.ShouldBe("AMURU0001");
      diagnostic.GetMessage(CultureInfo.InvariantCulture)
        .ShouldBe("""Use the DotNet.* builders (TimeWarp.Amuru.Tools) instead of Shell.Builder("dotnet")""");
    }

    public static async Task NonConstantFirstArgument_Should_ReportTheDotNetEntryPoint()
    {
      Diagnostic diagnostic = (await AnalyzeAsync(
        """Shell.Builder("dotnet").WithArguments(Verb()).Build();""",
        """static string Verb() => "run";""")).ShouldHaveSingleItem();

      diagnostic.Id.ShouldBe("AMURU0001");
      diagnostic.GetMessage(CultureInfo.InvariantCulture).ShouldContain("the DotNet.* builders");
    }

    public static async Task ProjectBeforeSubVerb_Should_FindAddPackage()
    {
      Diagnostic diagnostic = (await AnalyzeAsync(
        """Shell.Builder("dotnet").WithArguments("add", "app.csproj", "package", "Shouldly").Build();""")).ShouldHaveSingleItem();

      diagnostic.GetMessage(CultureInfo.InvariantCulture).ShouldContain("Use DotNet.AddPackage()");
      diagnostic.GetMessage(CultureInfo.InvariantCulture).ShouldContain("""with "add package" """.TrimEnd());
    }

    public static async Task VersionFlag_Should_ReportWithVersion()
    {
      Diagnostic diagnostic = (await AnalyzeAsync("""Shell.Builder("dotnet").WithArguments("--version").Build();""")).ShouldHaveSingleItem();

      diagnostic.Id.ShouldBe("AMURU0001");
      diagnostic.GetMessage(CultureInfo.InvariantCulture).ShouldContain("Use DotNet.WithVersion()");
    }

    public static async Task MsBuildAndNuGetPush_Should_ReportTypedBuilders()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("dotnet").WithArguments("msbuild", "app.csproj", "-getProperty:Version").Build();
        Shell.Builder("dotnet").WithArguments("nuget", "push", "a.nupkg").Build();
        Shell.Builder("dotnet").WithArguments("format", "app.slnx", "--verify-no-changes").Build();
        """);

      diagnostics.Length.ShouldBe(3);
      diagnostics.ShouldAllBe(diagnostic => diagnostic.Id == "AMURU0001");
      diagnostics[0].GetMessage(CultureInfo.InvariantCulture).ShouldContain("DotNet.MsBuild()");
      diagnostics[1].GetMessage(CultureInfo.InvariantCulture).ShouldContain("DotNet.NuGet()");
      diagnostics[2].GetMessage(CultureInfo.InvariantCulture).ShouldContain("DotNet.Format()");
    }

    public static async Task RemovedBuilders_Should_RecommendGenericBuilder()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("dotnet").WithArguments("workload", "list").Build();
        Shell.Builder("dotnet").WithArguments("watch").Build();
        Shell.Builder("dotnet").WithArguments("sln", "list").Build();
        Shell.Builder("dotnet").WithArguments("solution", "list").Build();
        Shell.Builder("dotnet").WithArguments("reference", "add").Build();
        Shell.Builder("dotnet").WithArguments("list", "package").Build();
        Shell.Builder("dotnet").WithArguments("remove", "package").Build();
        """);

      diagnostics.Length.ShouldBe(7);
      diagnostics.ShouldAllBe(diagnostic => diagnostic.Id == "AMURU0002");
      foreach (Diagnostic diagnostic in diagnostics)
      {
        string message = diagnostic.GetMessage(CultureInfo.InvariantCulture);
        message.ShouldContain("DotNet.Builder()");
        message.ShouldNotContain("DotNet.Tool()");
      }
    }

    public static async Task ExecAndDll_Should_ReportTheSameGap()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("dotnet").WithArguments("exec", "app.dll").Build();
        Shell.Builder("dotnet").WithArguments("bin/app.DLL").Build();
        """);
      diagnostics.Length.ShouldBe(2);
      diagnostics.ShouldAllBe(diagnostic => diagnostic.Id == "AMURU0002" && diagnostic.Severity == DiagnosticSeverity.Warning);
      diagnostics[0].GetMessage(CultureInfo.InvariantCulture)
        .ShouldBe("""Shell.Builder("dotnet") with "exec" has no typed builder: use DotNet.Builder() until a typed builder exists and file a task in timewarp-amuru for one""");
      diagnostics[1].GetMessage(CultureInfo.InvariantCulture).ShouldBe(diagnostics[0].GetMessage(CultureInfo.InvariantCulture));
    }

    public static async Task UnknownSubVerbAndTool_Should_RecommendDotNetBuilder()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("dotnet").WithArguments("nuget", "verify").Build();
        Shell.Builder("dotnet").WithArguments("fixie").Build();
        """);
      diagnostics.Length.ShouldBe(2);
      diagnostics[0].Id.ShouldBe("AMURU0001");
      diagnostics[1].Id.ShouldBe("AMURU0002");
      diagnostics.ShouldAllBe(diagnostic => diagnostic.GetMessage(CultureInfo.InvariantCulture).Contains("DotNet.Builder() until a typed builder exists", StringComparison.Ordinal));
      diagnostics[1].GetMessage(CultureInfo.InvariantCulture).ShouldContain("""DotNet.Tool().Run("fixie")""");
    }

    public static async Task NonConstantExecutable_Should_NotReport()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """Shell.Builder(Tool()).WithArguments("run").Build();""",
        """static string Tool() => "dotnet";""");

      diagnostics.ShouldBeEmpty();
    }

    public static async Task OtherExecutable_Should_NotReport()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync("""Shell.Builder("docker").WithArguments("ps").Build();""");

      diagnostics.ShouldBeEmpty();
    }

    public static async Task GhCoveredVerbs_Should_ReportTheGhBuilder()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("gh").WithArguments("run", "list", "--limit", "5").Build();
        Shell.Builder("gh").WithArguments("api", "repos/o/r/dispatches").Build();
        Shell.Run("gh", ["auth", "token"], new CommandOptions());
        Shell.Builder("gh.exe").WithArguments("pr", "view", "42").Build();
        """);

      diagnostics.Length.ShouldBe(4);
      diagnostics.ShouldAllBe(diagnostic => diagnostic.Id == "AMURU0001" && diagnostic.Severity == DiagnosticSeverity.Error);
      diagnostics[0].GetMessage(CultureInfo.InvariantCulture)
        .ShouldBe("""Use Gh.Run().List() (TimeWarp.Amuru.Tools) instead of Shell.Builder("gh") with "run list" """.TrimEnd());
      diagnostics[1].GetMessage(CultureInfo.InvariantCulture).ShouldContain("""Use Gh.Api() (TimeWarp.Amuru.Tools) instead of Shell.Builder("gh") with "api" """.TrimEnd());
      diagnostics[2].GetMessage(CultureInfo.InvariantCulture).ShouldContain("Use Gh.Auth().Token()");
      diagnostics[3].GetMessage(CultureInfo.InvariantCulture).ShouldContain("Use Gh.Pr().View()");
    }

    public static async Task GhRowShapes_Should_EachNameTheirBuilder()
    {
      string body = string.Join(
        Environment.NewLine,
        TypedBuilderTable.GhRows.Select(typedBuilderRow => typedBuilderRow.SubVerb is null
          ? $$"""Shell.Builder("gh").WithArguments("{{typedBuilderRow.Verb}}", "x").Build();"""
          : $$"""Shell.Builder("gh").WithArguments("{{typedBuilderRow.Verb}}", "{{typedBuilderRow.SubVerb}}").Build();"""));

      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(body);

      diagnostics.Length.ShouldBe(TypedBuilderTable.GhRows.Length);
      for (int index = 0; index < diagnostics.Length; index++)
      {
        diagnostics[index].GetMessage(CultureInfo.InvariantCulture).ShouldStartWith($"Use {TypedBuilderTable.GhRows[index].Replacement} ");
      }
    }

    public static async Task GhUncoveredOrUnreadable_Should_NotReport()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("gh").WithArguments("pr", "checks").Build();
        Shell.Builder("gh").WithArguments("release", "list").Build();
        Shell.Builder("gh").WithArguments("run", "view", "1", "--log").Build();
        Shell.Builder("gh").WithArguments("repo", "view").Build();
        Shell.Builder("gh").WithArguments("auth", "login").Build();
        Shell.Builder("gh").Build();
        Shell.Builder("gh").WithArguments(Verb(), "list").Build();
        Shell.Builder("gh").WithArguments("run", Verb()).Build();
        """,
        """static string Verb() => "run";""");

      diagnostics.ShouldBeEmpty();
    }

    public static async Task GhSubVerbLaterInTheLine_Should_MatchOnlyTheSecondArgument()
    {
      Diagnostic diagnostic = (await AnalyzeAsync(
        """Shell.Builder("gh").WithArguments("issue", "create", "--title", "list").Build();""")).ShouldHaveSingleItem();

      diagnostic.GetMessage(CultureInfo.InvariantCulture).ShouldContain("Use Gh.Issue().Create()");
    }

    public static async Task ShellRunWithArrayLiterals_Should_ReportTheVerb()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Run("dotnet", ["test", "--no-build"], new CommandOptions());
        Shell.Run("dotnet", new[] { "pack" }, new CommandOptions(), null);
        Shell.Run("dotnet.exe", new string[] { "user-secrets", "list" }, new CommandOptions());
        """);

      diagnostics.Length.ShouldBe(3);
      diagnostics.ShouldAllBe(diagnostic => diagnostic.Id == "AMURU0001");
      diagnostics[0].GetMessage(CultureInfo.InvariantCulture)
        .ShouldBe("""Use DotNet.Test() (TimeWarp.Amuru.Tools) instead of Shell.Run("dotnet") with "test" """.TrimEnd());
      diagnostics[1].GetMessage(CultureInfo.InvariantCulture).ShouldContain("DotNet.Pack()");
      diagnostics[2].GetMessage(CultureInfo.InvariantCulture).ShouldContain("DotNet.UserSecrets()");
    }

    public static async Task ShellRunWithArrayVariable_Should_ReportTheDotNetEntryPoint()
    {
      Diagnostic diagnostic = (await AnalyzeAsync(
        """
        string[] arguments = ["run"];
        Shell.Run("dotnet", arguments, new CommandOptions());
        """)).ShouldHaveSingleItem();

      diagnostic.Id.ShouldBe("AMURU0001");
      diagnostic.GetMessage(CultureInfo.InvariantCulture).ShouldContain("the DotNet.* builders");
    }

    public static async Task EditorConfigSeverity_Should_OverrideTheDefaults()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        """
        Shell.Builder("dotnet").WithArguments("run").Build();
        Shell.Builder("git").WithArguments("fetch", "origin").Build();
        """,
        editorConfig: """
        root = true

        [*.cs]
        dotnet_diagnostic.AMURU0001.severity = none
        dotnet_diagnostic.AMURU0003.severity = warning
        """);

      Diagnostic diagnostic = diagnostics.ShouldHaveSingleItem();
      diagnostic.Id.ShouldBe("AMURU0003");
      diagnostic.Severity.ShouldBe(DiagnosticSeverity.Warning);
    }

    public static async Task PragmaDisable_Should_SuppressTheError()
    {
      ImmutableArray<Diagnostic> diagnostics = await AnalyzeAsync(
        $"""
        // A raw dotnet shell is the point of this call.
        {PragmaWarning} disable AMURU0001
        Shell.Builder("dotnet").WithArguments("run").Build();
        {PragmaWarning} restore AMURU0001
        """);

      diagnostics.ShouldBeEmpty();
    }

    private const string PragmaWarning = "#" + "pragma warning";
  }
}
