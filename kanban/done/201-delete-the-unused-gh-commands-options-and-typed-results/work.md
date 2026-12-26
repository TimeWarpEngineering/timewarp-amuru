## Goal (implementer restatement)

Delete the unused gh commands, options and typed results
- **RR-ghfzf-10:** Delete `Pr().Checks`, `Release().List`, the typed results `ViewPullRequestAsync` and `GetStatusAsync` with their public types, and the options without a caller that the finding lists, with their tests and analyzer rows. `WithArgument` still reaches every flag.
- **RR-x-01:** State the rule in the Design regions of the four entry files (`DotNet`, `Gh`, `Fzf`, `Git`): a public member has a caller in the org, and everything else goes through the general entry.
- `ListRunsAsync`: keep it only if the shared release pipeline of timewarp-nuru calls it. Otherwise delete it and its types too.
- Closes RR-ghfzf-05 and RR-ghfzf-06, which are in the deleted methods.
- Search the org checkouts for callers again before deleting.

## Spec corrections

- “Closes RR-ghfzf-05 and RR-ghfzf-06, which are in the deleted methods.” RR-ghfzf-06 also applies to the retained ListRunsAsync. Preserve the caller’s JSON fields and jq expression across typed execution.

## Session

- Implementation: 01a2b131-64b5-71f2-b451-aabfa9d9d20b (2026-12-26)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T07:16:26Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session c11aa9fc-a61b-405d-8b6b-5897638b227f, max-turns 200, artifacts verdict.json — 2026-12-26T07:18:45Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T07:22:59Z
- Verify: merged origin/master (7e03f8237) after the source-file-line-cap refusal "source-file-line-cap" — 2026-12-26T07:28:40Z

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
- Round 3: Done
## Notes

- Fix pass 2 (2026-12-26) addressed M1 through M3. Rechecked org master and main C# checkouts. Heroicons calls WithBody on PR creation, Ganda calls WithLabel and WithBody on issues, and Nuru calls WithPattern on a route builder. None uses the nine removed options. Corrected the release create Purpose line.
- The first build flagged IDE0007 and TWA0023 on the copy variable. Fixed both. The new assertion reproduced the old mutation against a cached reference and passed after `ganda runfile cache --clear`.

- Rechecked RR-ghfzf-10 and RR-x-01 against task 173's decisions, disposition, boundaries and synthesis. Searched the TimeWarpEngineering C# checkouts for the named methods, options and types. Ganda defines its own private ViewPullRequestAsync and the build-tasks WithTarget call is for MSBuild.
- Nuru's shared release pipeline calls CiRunLookup.ListRunsAsync from release-pipeline.gates.cs. Its source/timewarp-nuru-devcli/content/any/services/ci-run-lookup.cs calls Gh.Run().List() and ListRunsAsync, so GhWorkflowRun and GhRunListResult stay.

## Results

Removed the unused gh pr checks and release list builders, their analyzer rows, the typed PR and authentication results, and unused options including nine more found in review. Use Gh.Command for those commands, WithArgument for extra flags and CaptureAsync for raw output. Nuru still uses the typed workflow run list. ListRunsAsync now preserves the caller’s JSON fields and jq expression for reuse. The four Tools entry points now document the requirement for an org caller.

### Review disposition

- Outcome: `clean` after 3 rounds. Roster: general. Effort 3 in round 1, effort 2 in round 2.
- Round 3 covered the merge of origin/master (7e03f823, task 200). It merged without conflicts and left the gh source, tests and Tools API baseline unchanged. No new findings.
- Final counts: bug 0, suggestion 2 fixed (M1, M2), nit 1 fixed (M3). 0 open, 0 wontfix.
- Files: `review/review-framework.md` and `review/round-3/merged.md`.

### How to validate

- Smoke by running the commands below from the worktree root. The dev CLI has no test files parameter.
- Expect the public API checks to pass, extra arguments to reach gh, span names to contain only command words, typed runs to deserialize without changing ToArguments() and the analyzer to leave pr checks and release list alone.
- `./bin/dev build` passed with zero warnings and errors on fix pass 2.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.arguments.cs` passed 16 tests on fix pass 2.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.telemetry.cs` passed 14 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.typed-results.cs` passed 2 tests on fix pass 2.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 20 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs` passed 8 tests.
- `ganda repo audit --fix` passed 45 checks with no failures or warnings on fix pass 2.
