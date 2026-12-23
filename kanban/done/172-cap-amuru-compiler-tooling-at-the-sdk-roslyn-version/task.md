# Cap Amuru compiler tooling at the SDK Roslyn version

## Description

Amuru task 171 reproduced two CS9057 diagnostics after the CodeStyle 5.13.0 update. Its CSharp pin also compiles the Amuru analyzer that the SDK loads. Leave the refresh and its planned 3.0.0-beta.18 release to task 171. Keep the compiler-hosted packages within the Roslyn version of the SDK used by Amuru.

## Checklist

- [x] Configure exact `Microsoft.CodeAnalysis.CSharp=sdk-roslyn` and `Microsoft.CodeAnalysis.CSharp.CodeStyle=sdk-roslyn` ceilings in the NuGet update configuration.
- [x] Run a fresh scoped NuGet dry run. Record that both packages select 5.12.0 and defer 5.13.0 under SDK 11.0.101, with independently versioned NetAnalyzers and other compatible updates still eligible.
- [x] Verify the normal build and relevant analyzer tests. Run the audit and preserve its baseline fixes, including any resulting version adjustment. Document commands and results.

## Session

- Created: 01a298f1-c3b6-74d3-bd0e-a36f0d16333c (2026-12-23)

## Notes

Keep the ceiling task focused. Apply minimal fixes required for CI and record the evidence in work.md. No discretionary version bump or release.
