# Work: 168 Refresh outdated NuGet packages

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru (filter: TimeWarp.Nuru*).
- Bump TimeWarp.Nuru 4.0.0-beta.22 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Bump TimeWarp.Nuru.DevCli 4.0.0-beta.22 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply code fixes the bumped analyzer ships with `ganda repo fix <ID>` and commit that diff.
- Hand-fix only the ids with no code fix and the sites it leaves; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.

## Results

Bumps the dev-only TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins in `Directory.Packages.props` from 4.0.0-beta.22 to 4.0.0-beta.26. Only the dev CLI (`tools/dev-cli`) references them. The dev CLI restores, compiles, and AOT-publishes against beta.26 under `TreatWarningsAsErrors` with no new diagnostics, so no `ganda repo fix` or hand fix was needed. `source/Directory.Build.props` `<Version>` is unchanged (no release in this wave).

### How to validate

Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install`, then `./bin/dev --capabilities`.
Expect: the install prints `Successfully installed dev CLI`, and `--capabilities` prints the dev endpoint JSON.

Gates:

- `./bin/dev build`: succeeded, 0 warnings, 0 errors (does not compile the dev CLI).
- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: succeeded; runfile `project.assets.json` resolves `TimeWarp.Nuru/4.0.0-beta.26`; no warnings or errors.
- New diagnostic ids after the bump: none, so no `ganda repo fix <ID>` run.
- Test files: none added or edited, and no production code changed (dev-only pins), so no test file covers the change; CI runs the full suite.
- `ganda repo audit --fix`: pass, 45 passed, 0 failed, 0 warnings; it changed no files.
