## Goal (implementer restatement)

Bump pins in TimeWarpEngineering/timewarp-amuru.
An upstream repo released these packages in this wave, and the central pin is behind that version:
- TimeWarp.Ramani 1.0.0-beta.38 -> 1.0.0-beta.39 (library: source/timewarp-amuru/timewarp-amuru.csproj has no PrivateAssets=all)
Move each pin to the released version.

Version: set <Version> in source/Directory.Build.props from 3.0.0-beta.21 to 3.0.0-beta.22 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

- 2026-12-29 — Implemented the dependency and package version updates for wave 20261229T104721Z-cc758c.
- The initial audit failed during dev CLI self-install with CS1061. Nuru.DevCli beta.33 removed ListCiRunSummary from its JSON context. Its CiRunLookup helper uses the same workflow, commit and success filters and orders candidates through CiRunPromotion.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-29T11:42:00Z

## Results

Updated TimeWarp.Ramani to 1.0.0-beta.39 and set both Amuru packages to 3.0.0-beta.22. The audit updated Jaribu to beta.29, Nuru and Nuru.DevCli to beta.33, editor settings and banned process APIs. The release workflow now uses Nuru.DevCli’s typed CI run lookup so it builds with the new package and retains its handling of missing or failed GitHub CLI commands.

### How to validate

- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed. Expect the workflow endpoint to compile and the CLI to install in bin.
- `./bin/dev build` passed with zero warnings and errors. Expect both 3.0.0-beta.22 packages. Inspected both .nuspec files and confirmed Amuru depends on Ramani 1.0.0-beta.39 and Tools depends on Amuru 3.0.0-beta.22.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.typed-results.cs` passed 2/2. Expect parsed workflow runs on success and an empty list on failure.
- `ganda repo audit --fix --verbose` passed after the CLI fix with 47 checks passed, zero failures and five advisories covering build settings, gitignore scope, pull request OIDC, workflow settings and written paths.
