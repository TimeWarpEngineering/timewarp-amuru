#!/usr/bin/env -S dotnet --
#:package Microsoft.CodeAnalysis.CSharp
#:project $(SourceDirectory)timewarp-amuru-analyzers/timewarp-amuru-analyzers.csproj

#region Purpose
// Compile the documented C# against both local assemblies and the packaged analyzer.
#endregion

#region Design
// One SDK build runs the JSON serializer generator without executing any example.
// Each fence gets its own method for top-level statements. Guide types stay at file scope
// so later examples can reuse them. File-based app directives give way to local references.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace DocumentationExamples_
{
  using Microsoft.CodeAnalysis.CSharp;
  using Microsoft.CodeAnalysis.CSharp.Syntax;
  using TimeWarp.Amuru.Analyzers;

  [TestTag("Analyzers")]
  public class Documentation_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Documentation_Given_>();

    public static async Task MarkdownExamples_Should_CompileWithAnalyzer()
    {
      string root = Git.FindRoot().ShouldNotBeNull();
      string developer = Path.Combine(root, "documentation", "developer");
      DirectoryInfo directoryInfo = Directory.CreateTempSubdirectory("amuru-examples-");
      try
      {
        string project = Path.Combine(directoryInfo.FullName, "Examples.csproj");
        await File.WriteAllTextAsync(project, $"""
          <Project Sdk="Microsoft.NET.Sdk">
            <PropertyGroup>
              <TargetFramework>net11.0</TargetFramework>
              <ImplicitUsings>enable</ImplicitUsings>
              <Nullable>enable</Nullable>
              <WarningsAsErrors>AMURU0002;CS8032;AD0001</WarningsAsErrors>
            </PropertyGroup>
            <ItemGroup>
              <Using Include="TimeWarp.Amuru" />
              <Reference Include="{AppContext.BaseDirectory}{typeof(Shell).Assembly.GetName().Name}.dll" />
              <Reference Include="{AppContext.BaseDirectory}{typeof(Gh).Assembly.GetName().Name}.dll" />
              <Analyzer Include="{AppContext.BaseDirectory}{typeof(ShellBuilderAnalyzer).Assembly.GetName().Name}.dll" />
            </ItemGroup>
          </Project>
          """);

        string[] documents = [
          Path.Combine(root, "readme.md"),
          Path.Combine(root, "skills", "tw-amuru", "SKILL.md"),
          .. Directory.GetFiles(Path.Combine(developer, "guides"), "*.md", SearchOption.AllDirectories),
          .. Directory.GetFiles(Path.Combine(developer, "how-to-guides"), "*.md", SearchOption.AllDirectories)
        ];
        int count = 0;
        foreach (string document in documents)
        {
          string[] lines = await File.ReadAllLinesAsync(document);
          for (int index = 0; index < lines.Length; index++)
          {
            string fence = lines[index].Trim().ToLowerInvariant();
            if (fence is not ("```csharp" or "```cs" or "```c#")) continue;

            int start = index + 1;
            index = Array.FindIndex(lines, start, line => line.Trim() == "```");
            index.ShouldBeGreaterThanOrEqualTo(start, $"Unclosed fence in {document}:{start}");
            string source = string.Join("\n", lines[start..index].Select(line =>
              line.StartsWith("#!", StringComparison.Ordinal) || line.StartsWith("#:package ", StringComparison.Ordinal) ? "" : line));
            string example = Wrap(source, document, start + 1, ++count);
            await File.WriteAllTextAsync(Path.Combine(directoryInfo.FullName, $"Example{count}.cs"), example);
          }
        }

        count.ShouldBeGreaterThan(0);
        CommandOutput commandOutput = await DotNet.Build(project).WithVerbosity("quiet").CaptureAsync();
        commandOutput.ExitCode.ShouldBe(0, commandOutput.Combined);
      }
      finally
      {
        directoryInfo.Delete(recursive: true);
      }
    }

    private static string Wrap(string source, string document, int line, int number)
    {
      CompilationUnitSyntax compilationUnitSyntax = SyntaxFactory.ParseCompilationUnit(source);
      int start = compilationUnitSyntax.Usings.FullSpan.End;
      int end = compilationUnitSyntax.Members.FirstOrDefault(memberDeclarationSyntax => memberDeclarationSyntax is not GlobalStatementSyntax)?.FullSpan.Start ?? source.Length;
      return $$"""
        #line {{line}} "{{document}}"
        {{source[..start]}}
        static class Example{{number}}
        {
          static async Task RunAsync(string[] args)
          {
        #line {{line + source[..start].Count(c => c == '\n')}} "{{document}}"
        {{source[start..end]}}
          }
        }
        #line {{line + source[..end].Count(c => c == '\n')}} "{{document}}"
        {{source[end..]}}
        """;
    }
  }
}
