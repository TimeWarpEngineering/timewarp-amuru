## Goal (implementer restatement)

Name DotNet.Builder() in the analyzer messages when no typed builder exists.

- RR-build-07: Name `DotNet.Builder()` in the analyzer messages when no typed builder exists.
- In both messages, say "use `DotNet.Builder()` until a typed builder exists".
- Treat a first argument that ends in `.dll` as the known gap `exec`.

## Session

2026-12-26. Checked task 173 decisions, T11, disposition and RR-build-07. The analyzer is unchanged since 5fd887f. The finding covers AMURU0001 for an unsupported subcommand and AMURU0002 for gaps, including direct DLL execution.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:21:41Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session cc72dad7-8ad1-469e-b5c6-1057e220c198, max-turns 80, artifacts verdict.json — 2026-12-26T05:23:23Z

## Results

The analyzer now recommends `DotNet.Builder()` for unsupported dotnet subcommands and verbs. Direct DLL launches get the same warning as `dotnet exec`, while unknown tools retain the local tool suggestion. The README and analyzer tests cover the guidance.

### How to validate

- Smoke by analyzing `dotnet package update`, `dotnet exec app.dll`, `dotnet bin/app.DLL` and `dotnet fixie` through Shell.Builder.
- Expect AMURU0001 for package update and AMURU0002 for the rest. All four name `DotNet.Builder()`. Both DLL forms give identical guidance. Only fixie suggests `DotNet.Tool().Run(...)`.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed all 24 tests after grouping related cases to meet TWA0038.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed commit 873d410.
- Findings: 1 nit `wontfix`, 0 open. Disposition: `accepted-exceptions`.
- M1 (nit, `wontfix`): when the arguments after a known verb cannot be read, as in `WithArguments("add", projectPath, "package", name)`, AMURU0001 now says to use `DotNet.Builder()` until a typed builder exists, although `DotNet.AddPackage()` does. Constructed trigger: a search of the `master` checkouts found no such call.
- The goal restatement matches the task.
- Files: `review/review-framework.md`, `review/round-1/`.

## Review

- Round 1: Done

## Parked

2026-12-26 at merge: gh pr merge failed: GraphQL: Base branch was modified. Review and try the merge again. (mergePullRequest)

No failing command output.
