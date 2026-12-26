## Session

- Implementer: Codex session 01a2b0d3-9ac8-7473-9238-ffc0a0de9380 (2026-12-26)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-26T05:33:04Z

## Goal (implementer restatement)

Make CLAUDE.md import AGENTS.md and correct AGENTS.md
- **RR-docs-01:** `CLAUDE.md` imports a file that does not exist, so Claude never loads `AGENTS.md`. Change the line to `@AGENTS.md`, as `timewarp-architecture` and `timewarp-software` have it.
- **RR-docs-12:** Correct the outdated statements in `AGENTS.md` and `BannedSymbols.txt` that the finding lists. Delete the version history and the sentence it marks.
- RR-docs-12 covers the coding standards reference, shipped API history, NetAnalyzers sentence, runfile cache command, build and test commands, and the tw-amuru skill name.

## Notes

Task 173 decisions, T2, disposition and boundary findings agree. All three files match snapshot 5fd887f. The SDK and analyzer versions differ, and the shipped API includes Gh and Tail.

## Results

Claude now imports the tracked AGENTS.md with the correct case on Linux. The guide points to the dev CLI, runfile cache command and C# skill, and omits stale API history and the incorrect analyzer version claim. The ProcessStartInfo diagnostic points to tw-amuru.

### How to validate

- Smoke — Read `CLAUDE.md`, remove the leading `@` and check the path with `git ls-files --error-unmatch`. Check both skill names locally and run `./bin/dev --capabilities`.
- Expect — The import resolves to `AGENTS.md`, both skills exist, and the CLI lists build and test. All checks passed.
- `./bin/dev build` passed with zero warnings and errors.
- No production code or test files changed, so no targeted tests applied.
- `ganda repo audit --fix` failed build verification. The verbose retry confirmed RS0031 in dev-cli self-install. Ganda's `ExpectedBannedSymbolsRules` requires the exact old `amuru` diagnostic, so the fixer appends a second ProcessStartInfo rule alongside the corrected one. Removed that duplicate to restore the buildable tree. Resume after Ganda accepts the corrected rule and migrates the old wording without duplication. Then rerun the audit, finish RR-docs-12, commit and push.

## Blocked

2026-12-26: Update Ganda’s ExpectedBannedSymbolsRules to accept the tw-amuru skill reference without duplicating the ProcessStartInfo rule, then rerun the audit and commit and push task 176. Uncommitted claim worktree changes: M AGENTS.md M BannedSymbols.txt M CLAUDE.md
