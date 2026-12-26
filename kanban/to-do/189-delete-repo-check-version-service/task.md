# Delete RepoCheckVersionService

## Description

Its only user, `ganda repo check-version`, has moved to the check in `TimeWarp.Nuru.DevCli`.

## Depends on

- 188
- TimeWarpEngineering/timewarp-ganda#938

## Checklist

- [ ] **RR-gitrepo-11:** Delete `RepoCheckVersionService`, its interface and its test file. Ganda has moved to the check in `TimeWarp.Nuru.DevCli` by then.

## Constraints

- Closes RR-gitrepo-07 and the rest of RR-gitrepo-09.
- Search the org checkouts for a caller again before deleting.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T17 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T17 in `repo-review/recommendations.md`, and RR-gitrepo-11 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
