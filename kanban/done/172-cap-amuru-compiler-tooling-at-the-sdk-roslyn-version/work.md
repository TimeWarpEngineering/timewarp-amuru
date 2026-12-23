## Goal (implementer restatement)

Cap Amuru compiler tooling at the SDK Roslyn version
- Configure exact `Microsoft.CodeAnalysis.CSharp=sdk-roslyn` and `Microsoft.CodeAnalysis.CSharp.CodeStyle=sdk-roslyn` ceilings in the NuGet update configuration.
- Run a fresh scoped NuGet dry run. Record that both packages select 5.12.0 and defer 5.13.0 under SDK 11.0.101, with independently versioned NetAnalyzers and other compatible updates still eligible.
- Verify the normal build and relevant analyzer tests. Run the audit and preserve its baseline fixes, including any resulting version adjustment. Document commands and results.
Keep the ceiling task focused. Apply minimal fixes required for CI and record the evidence in work.md. No discretionary version bump or release.

## Session

- 2026-12-23 — Implement task 172 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-23T05:07:45Z
- Review oracle: round 1, reviewer profile, claude, model claude-opus-5-6, axis general, max-turns 80, Done — 2026-12-23
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 0aa14c91-c90a-4213-8a8b-22a52b3c9458, max-turns 80, artifacts verdict.json — 2026-12-23T05:08:52Z

## Results

Cap Microsoft.CodeAnalysis.CSharp and Microsoft.CodeAnalysis.CSharp.CodeStyle at the Roslyn version loaded by Amuru’s SDK. This avoids CS9057 while allowing NetAnalyzers and other packages to follow their own releases. Task 171 retains the package refresh and release.

### How to validate

- Smoke — `dotnet --version` returned 11.0.101. Run `ganda nuget outdated --package '*CodeAnalysis*' --update --dry-run --no-cache`.
- Expect — Both CSharp and CSharp.CodeStyle selected 5.12.0 and deferred incompatible 5.13.0. NetAnalyzers was current at 11.0.101. Roslynator.CodeAnalysis.Analyzers remained eligible for 5.0.1 → 5.1.0. No pins changed.
- `./bin/dev build` passed with zero warnings and zero errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 24/24.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs` passed 7/7.
- `ganda repo audit --fix` passed all 44 checks with zero warnings or failures. After the build and tests, the audit adjusted the shared version in `source/Directory.Build.props` from 3.0.0-beta.17 to 3.0.0-beta.18. No release was cut.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed at b783bd53170275e4feacbea6e4fedd71badbacea.
- Findings: 0 bug, 0 suggestion, 0 nit. Open: 0.
- Disposition: `clean`. The review read the diff and the record above; it did not re-run the gates.
- Files: `review/review-framework.md`, `review/round-1/merged.md`.

## Review

- Round 1: Done
