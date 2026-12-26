# Make CLAUDE.md import AGENTS.md and correct AGENTS.md

## Description

`CLAUDE.md` imports `@Agents.md`, but the file is `AGENTS.md`. Claude sessions have worked here without this repository's rules since the file was added.

## Checklist

- [x] **RR-docs-01:** `CLAUDE.md` imports a file that does not exist, so Claude never loads `AGENTS.md`. Change the line to `@AGENTS.md`, as `timewarp-architecture` and `timewarp-software` have it.
- [x] **RR-docs-12:** Correct the outdated statements in `AGENTS.md` and `BannedSymbols.txt` that the finding lists. Delete the version history and the sentence it marks.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T2 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T2 in `repo-review/recommendations.md`, and RR-docs-01, RR-docs-12 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.

## Resume note

2026-12-26

```text
BannedSymbols.txt is written by ganda repo audit --fix, so its text is ganda's to change and not this card's. Restore BannedSymbols.txt to origin/master and leave it alone. The wrong skill name in it is moved to a card in timewarp-ganda. First merge origin/master, then keep the CLAUDE.md and AGENTS.md changes that are already in the worktree, run the audit, tick RR-docs-12 with a line in work.md that says where the skill name went, remove the Blocked section, commit and push.
```
