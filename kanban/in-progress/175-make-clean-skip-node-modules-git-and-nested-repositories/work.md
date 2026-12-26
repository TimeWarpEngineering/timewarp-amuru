## Session

- Implementation: 01a2b0dd-a262-77e3-8907-0542093fcdb8 (2026-12-26)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:43:43Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session cd2c37f8-8d4c-45f8-8b85-1272ef05191e, max-turns 80, artifacts verdict.json — 2026-12-26T05:45:34Z

## Goal (implementer restatement)

- Make clean skip node_modules, .git and nested repositories
- Add a failing test in a temporary repository with `node_modules/x/bin`, a branch `bin/x`, and a nested repository with a tracked `bin` file
- Skip those folders in `FindDirectories`
- Test that normal `bin` and `obj` folders are still deleted
- Update the Design region
- `FindDirectories` does not enter `.git`, `node_modules`, or a folder below the root that contains `.git`. A worktree or submodule has a `.git` file instead of a folder, so check for both.
- Real build output is still deleted, and the existing guards for links and tracked files stay.
- Add the new rule to the safety rules in the file's Design region.

## Results

Repository clean skips npm dependencies, Git metadata and nested repositories, including linked worktrees. It also preserves output folders that contain protected directories so recursive deletion cannot remove them. Ordinary build output still gets deleted.

### How to validate

- Smoke — Run the clean service tests below. The regression uses temporary Git repositories and a linked worktree.
- Expect — The package tool, branch `bin/x`, nested tracked file, linked worktree output and embedded dependencies survive. The regular project loses exactly one `bin` and one `obj`.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/repo-services/repo-clean-service.cs` passed all six tests. The regression failed before the fix.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed commit `98037ef`. Outcome: `accepted-exceptions`.
- Counts: 0 open, 0 fixed, 2 wontfix (both nits, constructed triggers).
- M1 (nit, wontfix): an output folder kept because it contains a protected folder is kept without a message.
- M2 (nit, wontfix): an unreadable folder inside `bin` or `obj` stops the search of the remaining sibling folders.
- Basis for constructed: a search of the TimeWarpEngineering worktrees on this machine found no `node_modules` or `.git` inside a `bin` or `obj` folder.
- Files: `review/review-framework.md`, `review/round-1/`.

## Review

- Round 1: Done
