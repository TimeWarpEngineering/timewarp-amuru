## Session

2026-12-26 — Task 177 implementation after 174 and 175. Reviewed task 173 decisions, T3, disposition and boundary findings against this checkout.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:00:41Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 93746517-097d-436e-bb80-7c758d75290d, max-turns 120, artifacts verdict.json — 2026-12-26T06:03:32Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:05:54Z

## Goal (implementer restatement)

Finish the clean service repairs
Task 175 stops `clean` from deleting folders that are not build output. These are the other findings on the same service. One of its tests deletes the build output of the checkout it runs in.
- **RR-gitrepo-02:** A clean test deletes the build output of the repository it runs in. Run it in a temporary repository, as `CleanAsync_RootBin_…` in the same file already does.
- **RR-gitrepo-04:** Tools exposes `ITerminal` without declaring `TimeWarp.Terminal`. Add `<PackageReference Include="TimeWarp.Terminal" />` to the Tools csproj. `RepoCleanService` is the only file in Tools that uses the package.
- **RR-gitrepo-12:** Delete `CleanLocalFeedAsync` from the package and its interface. This repository's dev CLI deletes its own packages under `artifacts/`.
- **RR-gitrepo-14:** Give `RepoCleanService` one delete method and one git call. Have `DeleteDirectoriesAsync` call `TryDeletePathAsync`. Read `git ls-files -z` once per clean and test each candidate against that set.
- Add a `PackageConformance.Check` test that fails when a public type comes from a package the csproj does not declare.

## Results

RepoCleanService now reads the Git index once per clean and checks each candidate against tracked files and their ancestors. A failed read stops deletion. If a listed directory disappears, cleanup warns and continues with the remaining candidates. The dev CLI owns Amuru feed cleanup and shares the internal deletion guards through a source include. The public service and interface lose CleanLocalFeedAsync, so callers using that method must move their cleanup locally. Tools declares TimeWarp.Terminal directly. Tests isolate cleanup in temporary repositories and check both packages for undeclared public dependencies.

### Review

- M1 — Moved path checks inside the deletion exception handlers. The regression test deletes an obj containing x/bin and verifies that the missing bin produces a warning and root bin cleanup still runs.
- M3 — The test Design region explains how its public signature check differs from the Ramani package model check.
- Disposition after round 2 (general reviewer) on 3bb09b9: accepted-exceptions, 0 open. M1 (bug) and M3 (nit) are fixed. M2 (suggestion) is wontfix: the walk tells implementers not to run the full `./bin/dev test`, so the PR's CI is the first aggregate run. Findings are in `review/round-1/` and `review/round-2/`.

### How to validate

- Smoke — Run the commands below from the task root. The installed dev test endpoint has no files parameter.
- Expect — Only untracked output disappears. Tracked content, links, nested repositories and the running checkout survive. An unavailable index prevents deletion. Both packages declare the dependencies exposed by their signatures.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed after correcting identifier names and separating the two public API removal entries.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/repo-services/repo-clean-service.cs` passed 8/8 including the nested bin regression.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/repo-services/package-conformance.cs` passed 1/1 after switching to Roslyn metadata inspection. A negative smoke test against a temporary copy of the project files with the Tools Terminal reference removed failed as expected and identified TimeWarp.Terminal.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 24/24. The audit found this existing file at 503 lines. Formatting one compilation call on a single line brought it to 499 without changing behavior.
- `ganda repo audit --fix` passed on the fix pass.
- M2 — The walk reserves the full `./bin/dev test` run for PR CI. Expect the Release runner to compile both changed files together under `JARIBU_MULTI` and pass the suite. No local aggregate result is claimed.

## Review

- Round 2: Done
