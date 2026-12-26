# Give NuGetPackageService one cache per instance and static version functions

## Description

The cache is static, so tests and callers share it. Ganda and two dev CLIs work around that. A missing page also gives a partial version list that is cached as complete.

## Depends on

- 189

## Checklist

- [x] **RR-gitrepo-08:** Give `NuGetPackageService` one cache per instance and one public constructor. Delete `ProcessRegistrations` so that each instance owns its cache. `ganda` registers the service as a singleton, so one-shot commands keep sharing one read. Replace the handler constructor with a static factory, for example `NuGetPackageService.WithHandler(handler)`.
- [x] **RR-gitrepo-15:** Move the version functions off `INuGetPackageService` and return an enum. Delete `ParseVersion`. Make the other two static, and return a closed `NuGetUpdateType` enum.
- [x] **RR-gitrepo-06:** A missing registration page gives a partial version list that is cached as complete. Throw `InvalidDataException` when the index or a page lacks what it must have, and delete the 404 branch so `EnsureSuccessStatusCode` handles it. The failed read is then dropped from the cache and retried.

## Constraints

- This breaks ganda, whose test doubles implement `INuGetPackageService`. Describe the change for callers in `work.md`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T18 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T18 in `repo-review/recommendations.md`, and RR-gitrepo-08, RR-gitrepo-15, RR-gitrepo-06 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
