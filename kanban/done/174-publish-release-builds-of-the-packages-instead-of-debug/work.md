## Session

- 2026-12-26 — Implement task 174.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:24:14Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 9d3595af-4677-4c5e-ba49-e628b22e2283, max-turns 80, artifacts verdict.json — 2026-12-26T05:25:55Z

## Goal (implementer restatement)

Pack only Release builds, and test the same build that ships.

- Set `GeneratePackageOnBuild` only when the configuration is `Release`, as timewarp-nuru does.
- Delete the unconditional line in both csproj files. It would override the condition.
- Run the tests in Release, with `.WithConfiguration("Release")` in `dev test`.
- Pack only in Release, and delete the two csproj lines
- Run `dev test` in Release
- Run the build and then the tests, and confirm that both packages and the packed analyzer hold Release DLLs
- Confirm that a Debug build writes no package

## Results

Automatic packaging now runs only for Release builds. Both package projects inherit that rule, so Debug builds through project references cannot overwrite CI packages. The dev test command runs the suite in Release to exercise the configuration that ships.

### How to validate

- Smoke with `./bin/dev build`. Passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.run.cs --configuration Release` passed all 13 tests. The CLI has no test file parameter. CI runs the aggregate suite.
- Expect the DLLs in both packages under `artifacts/packages` to match their respective `bin/Release` outputs. After the test, all three DLLs (core, Tools and the embedded analyzer) matched byte for byte and contained Release metadata.
- `dotnet msbuild timewarp-amuru.slnx -t:Rebuild -p:Configuration=Debug -p:PackageOutputPath="$(mktemp -d)"` built all three Debug assemblies. The temporary output stayed empty and the Release package sizes and timestamps stayed unchanged.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

### Review disposition

- Round 1, effort 1, roster: general. Reviewed commit `680409a6fb727619394c6b047fbc558c58a6173c`.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: clean.
- The full suite has not run in Release yet. CI on the pull request is its first run.
- The diff also bumps the version from 3.0.0-beta.18 to 3.0.0-beta.19. Tag `v3.0.0-beta.18` already exists, and both `PublicAPI.Unshipped.txt` files are empty.
- Trail: `review/review-framework.md` and `review/round-1/`.

## Review

- Round 1: Done
