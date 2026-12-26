#region Purpose
// Registers the shell builder analyzer tests and compiles their sample calls.
#endregion

#region Design
// Both runfiles include this partial class. The aggregate runner compiles it once.
// - References: The runfile output folder holds the TimeWarp.Amuru.dll this test was built against.
#endregion

namespace ShellBuilderAnalyzer_;

[TestTag("Analyzers")]
public partial class Diagnostics_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Diagnostics_Given_>();

  private static async Task<System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.Diagnostic>> AnalyzeAsync(
    string body,
    string members = "",
    string? editorConfig = null)
  {
    string directory = Path.Combine(Path.GetTempPath(), "timewarp-amuru-150-analyzer");
    string sourcePath = Path.Combine(directory, "sample.cs");
    string source = $$"""
      using TimeWarp.Amuru;

      public static class Sample
      {
        {{members}}

        public static void Go()
        {
          {{body}}
        }
      }
      """;

    Microsoft.CodeAnalysis.SyntaxTree syntaxTree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(
      source,
      new Microsoft.CodeAnalysis.CSharp.CSharpParseOptions(Microsoft.CodeAnalysis.CSharp.LanguageVersion.Preview),
      path: sourcePath);

    Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions cSharpCompilationOptions = new(Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: Microsoft.CodeAnalysis.NullableContextOptions.Enable);
    if (editorConfig is not null)
    {
      var analyzerConfig = Microsoft.CodeAnalysis.AnalyzerConfig.Parse(editorConfig, Path.Combine(directory, ".editorconfig"));
      Microsoft.CodeAnalysis.AnalyzerConfigOptionsResult analyzerConfigOptionsResult = Microsoft.CodeAnalysis.AnalyzerConfigSet.Create(System.Collections.Immutable.ImmutableArray.Create(analyzerConfig)).GetOptionsForSourcePath(sourcePath);
      cSharpCompilationOptions = cSharpCompilationOptions.WithSyntaxTreeOptionsProvider(new TreeOptions(analyzerConfigOptionsResult.TreeOptions));
    }

    var cSharpCompilation = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create(
      "AnalyzerSample",
      [syntaxTree],
      References(),
      cSharpCompilationOptions);

    System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.Diagnostic> compileErrors = [.. cSharpCompilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error)];
    compileErrors.ShouldBeEmpty(string.Join(Environment.NewLine, compileErrors));

    System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.Diagnostic> diagnostics = await Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzerExtensions
      .WithAnalyzers(cSharpCompilation, [new TimeWarp.Amuru.Analyzers.ShellBuilderAnalyzer()])
      .GetAnalyzerDiagnosticsAsync();

    return [.. diagnostics.OrderBy(diagnostic => diagnostic.Location.SourceSpan.Start)];
  }

  private static List<Microsoft.CodeAnalysis.MetadataReference> References()
  {
    string platform = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;
    List<Microsoft.CodeAnalysis.MetadataReference> references = [.. platform
      .Split(Path.PathSeparator)
      .Where(path => Path.GetFileName(path).StartsWith("System.", StringComparison.Ordinal) ||
        Path.GetFileName(path) is "mscorlib.dll" or "netstandard.dll")
      .Select(path => Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(path))];
    string amuru = $"{typeof(Shell).Assembly.GetName().Name}.dll";
    references.Add(Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(Path.Combine(AppContext.BaseDirectory, amuru)));
    return references;
  }

  private sealed class TreeOptions(System.Collections.Immutable.ImmutableDictionary<string, Microsoft.CodeAnalysis.ReportDiagnostic> severities) : Microsoft.CodeAnalysis.SyntaxTreeOptionsProvider
  {
    public override Microsoft.CodeAnalysis.GeneratedKind IsGenerated(Microsoft.CodeAnalysis.SyntaxTree tree, CancellationToken cancellationToken) =>
      Microsoft.CodeAnalysis.GeneratedKind.NotGenerated;

    public override bool TryGetDiagnosticValue(
      Microsoft.CodeAnalysis.SyntaxTree tree,
      string diagnosticId,
      CancellationToken cancellationToken,
      out Microsoft.CodeAnalysis.ReportDiagnostic severity) =>
      severities.TryGetValue(diagnosticId, out severity);

    public override bool TryGetGlobalDiagnosticValue(
      string diagnosticId,
      CancellationToken cancellationToken,
      out Microsoft.CodeAnalysis.ReportDiagnostic severity)
    {
      severity = Microsoft.CodeAnalysis.ReportDiagnostic.Default;
      return false;
    }
  }
}
