; Shipped analyzer releases
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

## Release 3.0.0

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
AMURU0001 | Usage | Error | ShellBuilderAnalyzer, dotnet or gh verb with a typed DotNet or Gh builder
AMURU0002 | Usage | Warning | ShellBuilderAnalyzer, dotnet verb with no typed builder yet
AMURU0003 | Usage | Info | ShellBuilderAnalyzer, git call with a typed Git helper
