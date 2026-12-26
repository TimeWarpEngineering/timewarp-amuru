# Delete the unused Native commands

## Description

No repository of ours calls the native file commands, folder search, dry-run preview or aliases. Four of their bugs can lose or change data. Steven decided to delete them.

## Depends on

- 183

## Checklist

- [x] **RR-nativefs-10:** Delete the native file commands, the folder and glob search, the dry-run preview and the aliases, with their tests and public API lines. If `SelectString` and `ReplaceInFiles` take one file and drop `Include` and `Exclude`, then `file-system-walk.cs`, `glob-matcher.cs`, `find-criteria.cs`, `direct.find-item.cs` and most of `text-files.cs` go too.

## Constraints

- Keep `Tail`, `PathResolver`, and the one-path `Direct.SelectString` and `Direct.ReplaceInFiles`. Ganda uses them.
- This closes RR-nativefs-01 to RR-nativefs-09, RR-nativefs-11 to RR-nativefs-15, RR-nativetext-02, RR-nativetext-09, RR-nativetext-11 and RR-x-03, and replaces that part of task 127.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T28 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T28 in `repo-review/recommendations.md`, and RR-nativefs-10 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.

## Resume note

2026-12-26

```text
origin/master is merged into the task branch and pushed, so the blocker is resolved. Remove the Blocked section, run the audit again, fix what the merge brought up, commit and push. Make no other edits.
```
