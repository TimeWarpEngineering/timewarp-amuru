## Goal (implementer restatement)

Delete the documents whose code is gone and repair the links that remain
- **RR-docs-04:** Delete `documentation/user/installation.md`, `documentation/developer/reference/shell-commands.md`, `analysis/`, `.agent/`, the root `overview.md` and the three architecture documents (`architectural-layers.md`, `progressive-enhancement-pattern.md`, `timewarp-ecosystem…`). Remove their incoming links, the `.agent` entry in `.editorconfig` and their lines in the audit baseline.
- **RR-docs-08:** Do not delete the decision records. Mark 0003, 0004, 0008, 0009 and 0010 superseded, each with the line on what the code does now from the table in `repo-review/decisions.md`. Record 0001 still matches the code and stays.
- **RR-docs-11:** Repair the broken links that remain: one in each of the two how-to guides, `documentation/developer/reference/git-commands.md:449-450`, the index of the decision records, and records 0006 and 0008. The template example at `adr-template.md:3` may stay.
- Also delete `analysis/migration-guide.md` and its readme link. `documentation/release-notes/2.0.0.md` holds the breaking changes.
- Do not delete anything in `assets/mascot/`. Steven uses all five images.

## Session

- 2026-12-26, implementer. Checked task 173 decisions, T10, disposition and documentation findings against the claimed tree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:33:41Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 7e25574b-5bab-4647-a411-b2b27375dd5c, max-turns 200, artifacts verdict.json — 2026-12-26T06:35:00Z

## Review

- Round 1: Done

## Notes

Both runfile guides already use the correct lowercase paths at lines 142 and 150. The 2.0.0 release notes include breaking changes and an upgrade guide.

## Results

Removed 36 obsolete documents and their audit entries. The readme now directs readers to the 2.0.0 release notes for migration guidance. Restored navigation between the Git reference, guides and decision records. All ten records remain available, with current behavior documented in the five newly superseded records.

### Review

- Round 1, effort 3, roster `general`, reviewed commit 51d418ea. No findings (0 bug, 0 suggestion, 0 nit).
- Disposition: clean. The restated goal matches the task.
- Trail: `review/review-framework.md` and `review/round-1/`.

### How to validate

- Smoke — Follow the Git reference links and both runfile guide cross-links. Open all ten decisions from the index and follow the ADR 0002 links in 0006 and 0008.
- Expect — Each target opens with the correct case. Records 0003, 0004, 0008, 0009 and 0010 explain current behavior. Record 0001 and all five mascot images remain unchanged.
- Python path check of Markdown links in readme.md and documentation/ resolved 61 local targets including GitHub master paths. Only the allowed ADR template example and its commented copy were missing.
- `./bin/dev build` passed with zero warnings and errors. No production or test files changed, so no test files applied.
- `ganda repo audit --fix` passed with 44 checks, zero failures and one warning about the separate live task 198.
