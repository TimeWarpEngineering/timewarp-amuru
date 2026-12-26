## Session

- Implementer: Codex session 01a2b0d3-9ac8-7473-9238-ffc0a0de9380 (2026-12-26)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-26T05:33:04Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:51:23Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 39722773-1c0d-41f4-8b0d-65d2dc13db4e, max-turns 80, artifacts verdict.json — 2026-12-26T05:52:58Z

## Goal (implementer restatement)

Make CLAUDE.md import AGENTS.md and correct AGENTS.md
- **RR-docs-01:** `CLAUDE.md` imports a file that does not exist, so Claude never loads `AGENTS.md`. Change the line to `@AGENTS.md`, as `timewarp-architecture` and `timewarp-software` have it.
- **RR-docs-12:** Correct the outdated statements in `AGENTS.md` and `BannedSymbols.txt` that the finding lists. Delete the version history and the sentence it marks.
- RR-docs-12 covers the coding standards reference, shipped API history, NetAnalyzers sentence, runfile cache command, build and test commands, and the tw-amuru skill name.

## Review

- Round 1: Done

## Notes

Task 173 decisions, T2, disposition and boundary findings agree. All three files match snapshot 5fd887f. The SDK and analyzer versions differ, and the shipped API includes Gh and Tail.

The first audit added a duplicate ProcessStartInfo rule and failed with RS0031. Per the resume note, the skill name correction moved to timewarp-ganda task 940. After syncing with origin/master, BannedSymbols.txt matches the audit-managed baseline.

## Results

Claude now imports the tracked AGENTS.md with the correct case on Linux. The guide uses the dev CLI for builds and tests, points to the tw-csharp skill and the Ganda runfile cache command, and drops stale API history and the incorrect analyzer version claim.

### How to validate

- Smoke — Strip the leading `@` from `CLAUDE.md` and check the path with `git ls-files --error-unmatch`. Check the local tw-csharp skill and run `./bin/dev --capabilities`.
- Expect — The path resolves to `AGENTS.md`, the skill exists, and the CLI lists build and test.
- `./bin/dev build` passed with zero warnings and errors.
- No production code or tests changed, so no targeted test files applied.
- Smoke checks passed for the tracked path, skill and CLI commands.
- `ganda repo audit --fix` passed all 44 checks with zero warnings.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed commit 9bedad3.
- Findings: 0 bug, 0 suggestion, 0 nit. Open: 0.
- Disposition: clean.
- Review files: `review/review-framework.md` and `review/round-1/`.
