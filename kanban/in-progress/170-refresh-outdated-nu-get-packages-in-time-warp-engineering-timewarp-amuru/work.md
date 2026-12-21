# Work — task 170

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru (filter: TimeWarp*).
- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only).
- TimeWarp.Ramani 1.0.0-beta.32 -> 1.0.0-beta.34 (library).
- TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (library).
- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only).
- Bump the dev-only pins in this same task, so one release carries them.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix only ids with no code fix and leftover sites; never name an id whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.
- Set <Version> in source/Directory.Build.props from 3.0.0-beta.16 to 3.0.0-beta.17 (suffix -beta.N, never +beta.N).
