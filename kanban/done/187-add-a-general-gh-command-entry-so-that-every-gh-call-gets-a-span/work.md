## Session

2026-12-26 · Task 187 implementation
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:33:45Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 22d6f06c-19d0-46a4-a370-baf8e1c9a2d5, max-turns 120, artifacts verdict.json — 2026-12-26T06:35:44Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:38:08Z
- Verify: merged origin/master (46b620da1) after the source-file-line-cap refusal "source-file-line-cap" — 2026-12-26T06:43:06Z

## Goal (implementer restatement)

- Add a general Gh.Command entry so that every gh call gets a span
- **RR-ghfzf-12:** Add a general `Gh` entry so every gh call gets a span. Add `Gh.Command("run", "view")`, which returns a `GhCommandBuilder` with the same execution methods. The span takes its name from those fixed words, and everything else goes through `WithArgument` and stays untagged. This matches `DotNet.Builder()` and is much smaller than one class per command.
- **RR-ghfzf-07:** A repository URL that contains a token is written to the span. Tag only the last two path segments, or refuse a URL in `WithRepo`. Refusing is simpler and also answers part of RR-ghfzf-01.
- **RR-ghfzf-14:** Delete the gh leftovers the finding lists.
- Before removing `gh.elapsed_ms`, check that no saved SigNoz query reads it. If that cannot be checked, keep it and say so.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
- Round 3: Done
## Notes

Read task 173 decisions, T14, disposition and boundary findings against the claimed source. Saved SigNoz queries were unavailable, so `gh.elapsed_ms` stays. CA1822 rejects constant-only instance methods. The round 1 fix replaces shared instances and per-command fields with one Verb field per group (M1). The root README now shows the general entry and explains when gh.repo is omitted (M2). Like DotNet.Builder, Gh.Command has no fixed analyzer verb. The telemetry fixture checks direct children because the walk can supply one trace for multiple tests.

## Results

`Gh.Command("run", "view")` gives commands without typed builders the same execution spans as typed calls. Fixed words name the span. Arguments stay private, and repository URLs reach gh unchanged while only owner/repo reaches telemetry. Each typed group uses one fixed verb to form its commands.

### How to validate

- Smoke with `./bin/dev build` — passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.telemetry.cs` — 14 passed. Expect a single gh run view child span and no credential or argument values.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/typed-builder-table.cs` — 7 passed. Expect all typed verbs to match the analyzer table.
- `ganda repo audit --fix` — 44 passed, 0 failed, one warning about the separate live task 198.

### Round 1 fix validation

- `./bin/dev build` — passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.arguments.cs` — 18 passed. Expect unchanged command words, selectors and flag order across the five groups.
- `ganda repo audit --fix` — the new table row exceeded the README line limit. After moving the example into the paragraph, all 45 checks passed with zero warnings.

### Review

- Round 1 (effort 2, roster `general`, reviewed 495f93ad): 0 bugs, 2 suggestions open (M1, M2), 0 fixed, 0 wontfix. Sent to a fix pass. Findings are in `review/round-1/`.
- Round 2 (effort 2, roster `general`, reviewed cab59388): 0 open, 2 suggestions fixed (M1, M2), 0 wontfix, no new findings. Disposition: `clean`. Findings are in `review/round-2/`, the budget is in `review/review-framework.md`.
- Round 3 (roster `general`, reviewed 12f6cc5f): the delta is the merge of master, which had no conflicts and left this task's patch outside the kanban folder unchanged. 0 open, 2 suggestions fixed (M1, M2), 0 wontfix, no new findings. Disposition: `clean`. Findings are in `review/round-3/`.
