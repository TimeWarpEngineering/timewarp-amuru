## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru.
- Filter: TimeWarp.Ramani*
- Outdated:
- TimeWarp.Ramani 1.0.0-beta.39 -> 1.0.0-beta.40 (library: source/timewarp-amuru/timewarp-amuru.csproj has no PrivateAssets=all)
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.
- Version: set <Version> in source/Directory.Build.props from 3.0.0-beta.22 to 3.0.0-beta.23 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

- Implementer for task 211 in the claimed worktree, wave 20261230T180851Z-555488.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-30T18:13:17Z

## Results

Updated TimeWarp.Ramani to 1.0.0-beta.40 and set both Amuru packages to 3.0.0-beta.23 for the release wave. The repository audit aligned Jaribu to 1.0.0-beta.31 and Nuru and Nuru.DevCli to 4.0.0-beta.35.

### How to validate

- Smoke — Run `./bin/dev build` and inspect the .nuspec files in both generated packages under `artifacts/packages`.
- Expect — Amuru 3.0.0-beta.23 declares Ramani 1.0.0-beta.40 and Tools 3.0.0-beta.23 declares Amuru 3.0.0-beta.23. Verified both dependencies.
- `./bin/dev build` passed before and after audit alignment with zero warnings and zero errors. No new diagnostics required fixes.
- No production source or test files changed. No individual test files applied. CI runs the aggregate suite.
- `ganda repo audit --fix` passed with 47 checks passed, zero failures and five warnings (build-settings, gitignore-scope, pull-request-id-token, workflow-settings, written-paths).
