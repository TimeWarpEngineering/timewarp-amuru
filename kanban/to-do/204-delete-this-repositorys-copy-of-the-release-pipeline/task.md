# Delete this repository's copy of the release pipeline

## Description

`TimeWarp.Nuru.DevCli` owns the release pipeline now. About 600 lines here repeat it.

## Depends on

- TimeWarpEngineering/timewarp-nuru#647

## Blocker

The shared pipeline must also be in a released `TimeWarp.Nuru.DevCli` package that this repository uses.

## Checklist

- [ ] **RR-build-06:** Delete this repository's copy of the release pipeline and call the shared one. Keep only what differs here, such as the feed and the site to notify.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T35 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T35 in `repo-review/recommendations.md`, and RR-build-06 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
