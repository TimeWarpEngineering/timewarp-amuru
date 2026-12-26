#!/usr/bin/env -S dotnet --
#:package Microsoft.CodeAnalysis.CSharp

#region Purpose
// Public signatures must not depend on packages available only transitively.
#endregion

#region Design
// Ramani’s PackageConformance.Check compares observed edges with a declared package model.
// This local Check finds public types from packages missing from the project file.
// Match assemblies to NuGet compile assets because assembly and package names can differ.
// Public property and event accessors are methods, including their index and value parameters.
#endregion

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Text.Json;
using System.Xml.Linq;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Repo_Services
{
  [TestTag("Repo")]
  public class PackageConformance
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<PackageConformance>();

    public static async Task Check()
    {
      string root = Git.FindRoot().ShouldNotBeNull();
      CheckProject(Path.Combine(root, "source", "timewarp-amuru"), typeof(Shell).Assembly);
      CheckProject(Path.Combine(root, "source", "timewarp-amuru-tools"), typeof(RepoCleanService).Assembly);
      await Task.CompletedTask;
    }

    private static void CheckProject(string directory, Assembly assembly)
    {
      var projectXDocument = XDocument.Load(Directory.GetFiles(directory, "*.csproj").Single());
      var declared = projectXDocument.Descendants("PackageReference")
        .Select(referenceXElement => (string?)referenceXElement.Attribute("Include"))
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

      using var assetsJsonDocument = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "obj", "project.assets.json")));
      JsonElement target = assetsJsonDocument.RootElement.GetProperty("targets").EnumerateObject().First().Value;
      string platform = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;
      var cSharpCompilation = CSharpCompilation.Create("Conformance", references: platform.Split(Path.PathSeparator)
        .Select(path => MetadataReference.CreateFromFile(path)));
      IAssemblySymbol assemblySymbol = cSharpCompilation.SourceModule.ReferencedAssemblySymbols
        .Single(candidateAssemblySymbol => candidateAssemblySymbol.Name == assembly.GetName().Name);
      var exposed = SignatureTypes(assemblySymbol.GlobalNamespace)
        .SelectMany(Expand).Select(typeSymbol => typeSymbol.ContainingAssembly?.Name)
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

      foreach (JsonProperty libraryJsonProperty in target.EnumerateObject())
      {
        if (libraryJsonProperty.Value.GetProperty("type").GetString() != "package"
          || !libraryJsonProperty.Value.TryGetProperty("compile", out JsonElement compile))
        {
          continue;
        }

        string package = libraryJsonProperty.Name.Split('/')[0];
        if (compile.EnumerateObject().Any(assetJsonProperty => exposed.Contains(Path.GetFileNameWithoutExtension(assetJsonProperty.Name))))
        {
          declared.ShouldContain(package, $"{assembly.GetName().Name} exposes types from {package}");
        }
      }
    }

    private static IEnumerable<ITypeSymbol> SignatureTypes(INamespaceOrTypeSymbol namespaceOrTypeSymbol)
    {
      foreach (ISymbol symbol in namespaceOrTypeSymbol.GetMembers())
      {
        if (symbol.DeclaredAccessibility is not (Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal))
        {
          continue;
        }

        IEnumerable<ITypeSymbol> types = symbol switch
        {
          INamespaceSymbol namespaceSymbol => SignatureTypes(namespaceSymbol),
          INamedTypeSymbol namedTypeSymbol => namedTypeSymbol.Interfaces.Cast<ITypeSymbol>()
            .Concat(namedTypeSymbol.TypeParameters.SelectMany(typeParameterSymbol => typeParameterSymbol.ConstraintTypes))
            .Concat(SignatureTypes(namedTypeSymbol)),
          IMethodSymbol methodSymbol => methodSymbol.Parameters.Select(parameterSymbol => parameterSymbol.Type)
            .Append(methodSymbol.ReturnType)
            .Concat(methodSymbol.TypeParameters.SelectMany(typeParameterSymbol => typeParameterSymbol.ConstraintTypes)),
          IFieldSymbol fieldSymbol => [fieldSymbol.Type],
          _ => []
        };

        if (symbol is INamedTypeSymbol { BaseType: { } baseNamedTypeSymbol })
        {
          yield return baseNamedTypeSymbol;
        }

        foreach (ITypeSymbol typeSymbol in types)
        {
          yield return typeSymbol;
        }
      }
    }

    private static IEnumerable<ITypeSymbol> Expand(ITypeSymbol typeSymbol)
    {
      IEnumerable<ITypeSymbol> children = typeSymbol switch
      {
        IArrayTypeSymbol arrayTypeSymbol => [arrayTypeSymbol.ElementType],
        IPointerTypeSymbol pointerTypeSymbol => [pointerTypeSymbol.PointedAtType],
        INamedTypeSymbol namedTypeSymbol => namedTypeSymbol.TypeArguments,
        _ => []
      };
      return children.SelectMany(Expand).Prepend(typeSymbol);
    }
  }
}
