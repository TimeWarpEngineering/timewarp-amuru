## Goal (implementer restatement)

Give NuGetPackageService one cache per instance and static version functions
- **RR-gitrepo-08:** Give `NuGetPackageService` one cache per instance and one public constructor. Delete `ProcessRegistrations` so that each instance owns its cache. `ganda` registers the service as a singleton, so one-shot commands keep sharing one read. Replace the handler constructor with a static factory, for example `NuGetPackageService.WithHandler(handler)`.
- **RR-gitrepo-15:** Move the version functions off `INuGetPackageService` and return an enum. Delete `ParseVersion`. Make the other two static, and return a closed `NuGetUpdateType` enum.
- **RR-gitrepo-06:** A missing registration page gives a partial version list that is cached as complete. Throw `InvalidDataException` when the index or a page lacks what it must have, and delete the 404 branch so `EnsureSuccessStatusCode` handles it. The failed read is then dropped from the cache and retried.
- This breaks ganda, whose test doubles implement `INuGetPackageService`. Describe the change for callers in `work.md`.

## Session

2026-12-26 — Codex implementer, task 190, uncapped. Task 189 merged in #198. Checked task 173 decisions, T18, disposition and gitrepo findings against the current source.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T09:00:38Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 97dc6090-a88b-4347-a50a-f2291f729ee5, max-turns 120, artifacts verdict.json, disposition.md — 2026-12-26T09:03:06Z

## Caller migration

- Keep ganda's singleton registration to share successful and in-flight reads during one command. For fresh feed polling, create a new parameterless service each time. The default HTTP client stays shared. For custom transport use `NuGetPackageService.WithHandler(handler)` and retain ownership of the handler.
- Ganda test doubles only need `SearchAsync` and `GetLatestVersionsAsync`. Remove the three version methods from doubles. Delete any dependency on `ParseVersion`. Call `NuGetPackageService.CompareVersions(a, b)` for NuGet ordering and `NuGetPackageService.GetUpdateType(current, latest)` for classification. Switch the scanner and table from lowercase strings to `NuGetUpdateType.None`, `Stable`, `Major`, `Minor` and `Patch`. Convert to display text only at the output boundary.
- An index 404 still returns null. A page 404 raises `HttpRequestException`. Missing or malformed required fields, including an unreadable leaf version, raise `InvalidDataException`. A later call retries from the index.

## Results

Each NuGetPackageService instance now caches its own registration reads. A missing or malformed page fails the entire read so the next lookup can retry without serving partial results. The service has one public constructor and a WithHandler factory. Version comparison and update classification are static, GetUpdateType returns NuGetUpdateType, and ParseVersion is removed.

### How to validate

- Smoke — Run the commands below in sequence. The local dev CLI has no test files parameter.
- Expect — Two instances each fetch the package. Concurrent callers on one instance share a read. A missing second page fails, then a retry returns both versions. Numeric prerelease labels order beta.10 after beta.9 and all five update classifications pass.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/repo-services/nuget-package-service.registration-cache.cs` passed 12/12 after correcting IDE0007 on factory locals.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/repo-services/nuget-package-service.cs` passed 26/26 including live nuget.org queries.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

### Review disposition

- Round 1, effort 2, roster `general`. Outcome: `accepted-exceptions`, 0 open.
- Counts: bug 0, suggestion 0, nit 1 (`wontfix`).
- M1 (nit, `wontfix`, constructed trigger): the caller migration does not say that `InvalidDataException` is not an `IOException`, so ganda's existing feed catch filters will not catch it. For the ganda upgrade, add it to the filters in `timewarp-ganda-repo/repo-check-version-service.cs:83` and `timewarp-ganda/services/wave-release-gate.cs:170`. Also move `ganda-nuget/endpoints/nuget-report-command.cs:254` to the enum, which the migration notes do not name.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Review

- Round 1: Done
