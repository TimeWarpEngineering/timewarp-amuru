## Goal (implementer restatement)

- Delete this repository's copy of the release pipeline.
- The shared pipeline must also be in a released `TimeWarp.Nuru.DevCli` package that this repository uses.
- **RR-build-06:** Delete this repository's copy of the release pipeline and call the shared one. Keep only what differs here, such as the feed and the site to notify.

## Session

- CodeAlta 01a2d0dd-1297-7db9-8135-b3c2682b906a, implement-fix-2, 2027-01-01.

- CodeAlta 01a2d0d3-fb80-7605-9707-99dc8c2f3f87, implementer for task 204, 2027-01-01.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2027-01-01T10:45:34Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6), session not reported, max-turns uncapped (no --max-turns flag; bound 120), artifacts verdict.json — 2027-01-01T10:47:55Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2027-01-01T10:52:06Z

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
## Notes

Round 1 fixes covered M1 through M3. Checked the release guards and messages against DevCli 4.0.0-beta.36 and the artifact upload against workflow.yml. Removed the unused System.Text.Json import from the CLI. No test files changed or were named in the findings.

Task 173 decision T35 and the RR-build-06 disposition and build finding still apply. The pinned TimeWarp.Nuru.DevCli 4.0.0-beta.36 contains ReleasePipeline. Its default feed matches Amuru's NuGet.org URL and its callback runs after successful pushes.

The first self-install reported CS0246 because DevCli automatically includes only endpoints and services. The CLI now includes the optional release sources through the package's NuruDevCliContentDirectory in Directory.Build.targets.

## Results

Amuru now uses DevCli's shared release pipeline to promote CI packages to NuGet.org. The workflow forwards the OIDC API key and keeps the Amuru site rebuild callback. The release guide explains how to resolve gate failures and resume a release of packages with embedded symbols.

### Review disposition

Clean after two rounds with one general reviewer (effort 2, then 1). Final counts: 0 open, 3 fixed (1 suggestion, 2 nits), 0 wontfix. The records are `review/review-framework.md` and `review/round-2/merged.md`.

### How to validate

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed after including the release sources and again after removing the unused JSON import in the fix pass.
- `./bin/dev build` passed with zero warnings and errors. Both packages built at 3.0.0-beta.24.
- Smoke — `GITHUB_EVENT_NAME=release GITHUB_REF_NAME=v0.0.0-invalid ./bin/dev workflow --mode release`
- Expect — Exit 1 at the tag assertion before any artifact download, publication or site dispatch. Passed with the expected tag v3.0.0-beta.24.
- No test file under `tests/` references WorkflowCommand or ReleasePipeline.
- `ganda repo audit --fix` bumped the version to 3.0.0-beta.25 and flagged the obsolete workflow line cap. After removing the baseline entry and matching editor setting, the rerun and the round 1 fix pass each reported 47 passes, zero failures and five warnings.
