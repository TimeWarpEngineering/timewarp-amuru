## Goal (implementer restatement)

- Delete this repository's copy of the release pipeline.
- The shared pipeline must also be in a released `TimeWarp.Nuru.DevCli` package that this repository uses.
- **RR-build-06:** Delete this repository's copy of the release pipeline and call the shared one. Keep only what differs here, such as the feed and the site to notify.

## Session

- CodeAlta 01a2d0d3-fb80-7605-9707-99dc8c2f3f87, implementer for task 204, 2027-01-01.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2027-01-01T10:45:34Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6), session not reported, max-turns uncapped (no --max-turns flag; bound 120), artifacts verdict.json — 2027-01-01T10:47:55Z

## Review

- Round 1: Blocked — open M1, M2, M3

## Notes

Task 173 decision T35 and the RR-build-06 disposition and build finding still apply. The pinned TimeWarp.Nuru.DevCli 4.0.0-beta.36 contains ReleasePipeline. Its default feed matches Amuru's NuGet.org URL and its callback runs after successful pushes.

The first self-install reported CS0246 because DevCli automatically includes only endpoints and services. The CLI now includes the optional release sources through the package's NuruDevCliContentDirectory in Directory.Build.targets.

## Results

Amuru now uses DevCli's shared release pipeline to promote CI packages to NuGet.org. The workflow forwards the OIDC API key and keeps the Amuru site rebuild callback. The release guide describes the shared attestation requirement, package verification and symbol retries.

### How to validate

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed after including the release sources.
- `./bin/dev build` passed with zero warnings and errors. Both packages built at 3.0.0-beta.24.
- Smoke — `GITHUB_EVENT_NAME=release GITHUB_REF_NAME=v0.0.0-invalid ./bin/dev workflow --mode release`
- Expect — Exit 1 at the tag assertion before any artifact download, publication or site dispatch. Passed with the expected tag v3.0.0-beta.24.
- No test file under `tests/` references WorkflowCommand or ReleasePipeline.
- `ganda repo audit --fix` bumped the version to 3.0.0-beta.25 and flagged the obsolete workflow line cap. After removing the baseline entry and matching editor setting, the rerun passed with 47 checks, zero failures and five warnings.
