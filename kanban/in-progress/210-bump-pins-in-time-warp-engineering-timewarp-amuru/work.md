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
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 5f6c2d32-cac6-4592-8d11-b081bbbdac8b, max-turns 80, artifacts verdict.json — 2026-12-29T11:43:54Z
- Fix pass 2 — PR #204 run 52513441195 failed with nine CS0117 errors in four tests. Jaribu beta.29 replaces TestHelpers.TestSkipped with TestRunner.Skip.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-29T11:50:34Z

## Results

Updated TimeWarp.Ramani to 1.0.0-beta.39 and set both Amuru packages to 3.0.0-beta.22. The audit updated Jaribu to beta.29, Nuru and Nuru.DevCli to beta.33, editor settings and banned process APIs. The release workflow now uses Nuru.DevCli’s typed CI run lookup so it builds with the new package and retains its handling of missing or failed GitHub CLI commands. Four test files now use Jaribu’s TestRunner.Skip to report unmet prerequisites with their original reasons.

### How to validate

- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed. Expect the workflow endpoint to compile and the CLI to install in bin.
- `./bin/dev build` passed with zero warnings and errors. Expect both 3.0.0-beta.22 packages. Inspected both .nuspec files and confirmed Amuru depends on Ramani 1.0.0-beta.39 and Tools depends on Amuru 3.0.0-beta.22.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.typed-results.cs` passed 2/2. Expect parsed workflow runs on success and an empty list on failure.
- `ganda repo audit --fix --verbose` passed after the CLI fix with 47 checks passed, zero failures and five advisories covering build settings, gitignore scope, pull request OIDC, workflow settings and written paths.

#### CI fix for PR #204

- Smoke — `./bin/dev build` passed with zero warnings and errors. Expect both beta.22 packages.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-result.concurrency.cs` passed 5/5.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-result.large-output.cs` passed 5/5.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-timeout.modes.cs` passed 16/16.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/commands.tail.save.full-store.cs` passed 1/1.
- `ganda repo audit --fix` passed 47 checks with zero failures and the same five warnings as the initial audit.
- Expect CI to compile the aggregate runner without CS0117 and Jaribu to report skips when the platform lacks the required capabilities.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed commit bdb1b00659589908592ffe309f583cb134e2e07e.
- Findings: 0 bug, 0 suggestion, 1 nit (M1, wontfix). Open: 0. Disposition: accepted-exceptions.
- M1: the record above names no test that runs the Ramani machines, although Ramani is the pin this task ships and beta.38 broke five completion-machine tests in task 208. Wontfix because the reviewer ran the one targeted command `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-completion-machine.send-async.cs` against beta.39 and 19 of 19 tests passed.
- The full test suite is not in the local record. PR CI runs it, including the JSON-RPC session machine tests.
- The restatement matches the task, with no misread.
- Round 2, effort 1, roster `general`, reviewed the CI fix up to commit 8c21352321016a79e2f21c62a09691f6a71daa37. No new findings.
- Final counts after 2 rounds: 0 bug, 0 suggestion, 1 nit (M1, still wontfix). Open: 0. Disposition: accepted-exceptions.
- Round 2 checked that the nine changed calls are the nine CS0117 errors in run 52513441195, that no `TestSkipped` call remains in the tests, and that Jaribu beta.29 reports `TestRunner.Skip` as skipped without failing the run. CI had not run on the fix commit when round 2 finished.
- Follow-up: this change does the work of backlog task 206 in this repository. Groom that card after merge.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.

## Review

- Round 1: Done
- Round 2: Done
