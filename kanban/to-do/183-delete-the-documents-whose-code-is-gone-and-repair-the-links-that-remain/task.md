# Delete the documents whose code is gone and repair the links that remain

## Description

About 10,000 lines of documentation describe code that was removed or renamed.

## Depends on

- 176
- 181
- 182

## Checklist

- [ ] **RR-docs-04:** Delete `documentation/user/installation.md`, `documentation/developer/reference/shell-commands.md`, `analysis/`, `.agent/`, the root `overview.md` and the three architecture documents (`architectural-layers.md`, `progressive-enhancement-pattern.md`, `timewarp-ecosystem…`). Remove their incoming links, the `.agent` entry in `.editorconfig` and their lines in the audit baseline.
- [ ] **RR-docs-08:** Do not delete the decision records. Mark 0003, 0004, 0008, 0009 and 0010 superseded, each with the line on what the code does now from the table in `repo-review/decisions.md`. Record 0001 still matches the code and stays.
- [ ] **RR-docs-11:** Repair the broken links that remain: one in each of the two how-to guides, `documentation/developer/reference/git-commands.md:449-450`, the index of the decision records, and records 0006 and 0008. The template example at `adr-template.md:3` may stay.
- [ ] Also delete `analysis/migration-guide.md` and its readme link. `documentation/release-notes/2.0.0.md` holds the breaking changes.

## Constraints

- Do not delete anything in `assets/mascot/`. Steven uses all five images.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T10 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T10 in `repo-review/recommendations.md`, and RR-docs-04, RR-docs-08, RR-docs-11 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
